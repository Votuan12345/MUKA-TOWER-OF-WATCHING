Shader "Gadsme/PlacementShader"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
    }

    // First subshader - Optimized for opaque content
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" "IgnoreProjector"="True" }
        LOD 100

        Pass
        {
            ZWrite On

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;

            v2f vert (appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                col.a = 1.0; // Force opaque
                return col;
            }
            ENDCG
        }
    }

    // Second subshader - For transparent content (overlay)
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "IgnoreProjector"="True" }
        LOD 100

        Pass
        {
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;

            v2f vert (appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                return tex2D(_MainTex, i.uv);
            }
            ENDCG
        }
    }

    // URP/HDRP fallback subshaders
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" "IgnoreProjector"="True" }
        LOD 100

        Pass
        {
            ZWrite On

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma target 2.0

            // Handle different include paths across Unity versions
            #if defined(UNITY_2020_1_OR_NEWER)
                #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
                #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
            #elif defined(UNITY_2019_1_OR_NEWER)
                #if defined(LIGHTWEIGHT_RENDER_PIPELINE)
                    #include "Packages/com.unity.render-pipelines.lightweight/ShaderLibrary/Core.hlsl"
                    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
                #else
                    #include "UnityCG.cginc"
                #endif
            #else
                #include "UnityCG.cginc"
            #endif

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float2 uv : TEXCOORD0;
                float4 positionCS : SV_POSITION;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            #if defined(UNITY_2019_1_OR_NEWER) && defined(LIGHTWEIGHT_RENDER_PIPELINE) || defined(UNITY_2020_1_OR_NEWER)
                TEXTURE2D(_MainTex);
                SAMPLER(sampler_MainTex);
            #else
                sampler2D _MainTex;
            #endif

            float4 _MainTex_ST;

            Varyings vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                #if defined(UNITY_2019_1_OR_NEWER) && defined(LIGHTWEIGHT_RENDER_PIPELINE) || defined(UNITY_2020_1_OR_NEWER)
                    output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                #else
                    output.positionCS = UnityObjectToClipPos(input.positionOS);
                #endif

                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                half4 col;
                #if defined(UNITY_2019_1_OR_NEWER) && defined(LIGHTWEIGHT_RENDER_PIPELINE) || defined(UNITY_2020_1_OR_NEWER)
                    col = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                #else
                    col = tex2D(_MainTex, input.uv);
                #endif

                col.a = 1.0; // Force opaque
                return col;
            }
            ENDHLSL
        }
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "IgnoreProjector"="True" }
        LOD 100

        Pass
        {
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma target 2.0

            // Handle different include paths across Unity versions
            #if defined(UNITY_2020_1_OR_NEWER)
                #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
                #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
            #elif defined(UNITY_2019_1_OR_NEWER)
                #if defined(LIGHTWEIGHT_RENDER_PIPELINE)
                    #include "Packages/com.unity.render-pipelines.lightweight/ShaderLibrary/Core.hlsl"
                    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
                #else
                    #include "UnityCG.cginc"
                #endif
            #else
                #include "UnityCG.cginc"
            #endif

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float2 uv : TEXCOORD0;
                float4 positionCS : SV_POSITION;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            #if defined(UNITY_2019_1_OR_NEWER) && defined(LIGHTWEIGHT_RENDER_PIPELINE) || defined(UNITY_2020_1_OR_NEWER)
                TEXTURE2D(_MainTex);
                SAMPLER(sampler_MainTex);
            #else
                sampler2D _MainTex;
            #endif

            float4 _MainTex_ST;

            Varyings vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                #if defined(UNITY_2019_1_OR_NEWER) && defined(LIGHTWEIGHT_RENDER_PIPELINE) || defined(UNITY_2020_1_OR_NEWER)
                    output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                #else
                    output.positionCS = UnityObjectToClipPos(input.positionOS);
                #endif

                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                #if defined(UNITY_2019_1_OR_NEWER) && defined(LIGHTWEIGHT_RENDER_PIPELINE) || defined(UNITY_2020_1_OR_NEWER)
                    return SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                #else
                    return tex2D(_MainTex, input.uv);
                #endif
            }
            ENDHLSL
        }
    }
}