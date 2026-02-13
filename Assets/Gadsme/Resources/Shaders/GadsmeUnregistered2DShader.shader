Shader "Gadsme/Unregistered2DShader"
{
    Properties
    {
        _CornerRadius ("Corner Radius", Float) = 0.0
        _Resolution ("Resolution", Vector) = (300,250,0,0)
        [HideInInspector] _MainTex ("Texture", 2D) = "white" {} // Required for UI
    }

    SubShader
    {
        Tags {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True" // For UI compatibility
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            Name "Default"

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0 // Lower target for better compatibility

            #include "UnityCG.cginc"
            #include "UnityUI.cginc" // UI specific functions

            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            struct appdata
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
                float4 vertex : SV_POSITION;
                float4 color : COLOR;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            float _CornerRadius;
            float2 _Resolution;
            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _ClipRect;
            float4 _TextureSampleAdd; // Used for font texture

            v2f vert (appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.worldPosition = v.vertex;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color;
                return o;
            }

            float _antialiasedCutoff(float distance) {
                float distanceChange = fwidth(distance) * 0.5;
                return smoothstep(distanceChange, -distanceChange, distance);
            }

            float _rectangle(float2 samplePosition, float2 halfSize) {
                float2 distanceToEdge = abs(samplePosition) - halfSize;
                float outsideDistance = length(max(distanceToEdge, 0));
                float insideDistance = min(max(distanceToEdge.x, distanceToEdge.y), 0);
                return outsideDistance + insideDistance;
            }

            float _roundedRectangle(float2 samplePosition, float absoluteRound, float2 halfSize) {
                return _rectangle(samplePosition, halfSize - absoluteRound) - absoluteRound;
            }

            float roundedRect(float2 samplePosition, float2 size, float radius) {
                float2 samplePositionTranslated = (samplePosition - .5) * size;
                float distToRect = _roundedRectangle(samplePositionTranslated, radius, size * .5);
                return _antialiasedCutoff(distToRect);
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // Sample the texture (required for UI compatibility)
                half4 texColor = (tex2D(_MainTex, i.uv) + _TextureSampleAdd) * i.color;

                float pos = lerp(i.uv.x, i.uv.y * _Resolution.y / _Resolution.x, -6);
                fixed value = floor(frac(pos) + 0.5);

                float radius = max(0.001, _CornerRadius / _Resolution.x); // Prevent zero radius issues
                float2 rect = float2(1.0, _Resolution.y / _Resolution.x);
                float visible = roundedRect(i.uv, rect, radius);

                half4 pixel = lerp(float4(1, 1, 1, 0), float4(1, 1, 1, 0.3), value);
                pixel.a *= visible;

                // Apply clipping mask for UI
                #ifdef UNITY_UI_CLIP_RECT
                pixel.a *= UnityGet2DClipping(i.worldPosition.xy, _ClipRect);
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip(pixel.a - 0.001);
                #endif

                // Combine texture and pattern
                pixel.rgb = texColor.rgb;
                pixel.a *= texColor.a;

                return pixel;
            }
            ENDCG
        }
    }

    // Fallback for really old versions
    FallBack "UI/Default"
}