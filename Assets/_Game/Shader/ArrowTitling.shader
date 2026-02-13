Shader "Custom/ArrowTiling" {
    Properties {
        _MainTex ("Arrow Texture", 2D) = "white" {}
        _Color ("Arrow Tint Color", Color) = (1,1,1,1)
        _BackgroundColor ("Background Color", Color) = (0.2,0.2,0.2,0.5)
        _Tiling ("Tiling (XY)", Vector) = (3,1,0,0)
        _Offset ("Offset (XY)", Vector) = (0,0,0,0)
        _TextureScale ("Texture Scale", Range(0.1, 2.0)) = 1.0
        _TextureOffset ("Texture Offset (XY)", Vector) = (0,0,0,0)
        _Smoothness ("Edge Smoothness", Range(0.001, 0.1)) = 0.02
    }
    
    SubShader {
        Tags { 
            "RenderType"="Transparent" 
            "Queue"="Transparent" 
            "IgnoreProjector"="True" 
        }
        
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            
            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };
            
            struct v2f {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };
            
            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _Color;
            float4 _BackgroundColor;
            float4 _Tiling;
            float4 _Offset;
            float _TextureScale;
            float4 _TextureOffset;
            float _Smoothness;
            
            v2f vert (appdata v) {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }
            
            fixed4 frag (v2f i) : SV_Target {
                // Apply tiling và offset cho grid
                float2 tiledUV = i.uv * _Tiling.xy + _Offset.xy;
                
                // Wrap UV để tiling
                float2 cellUV = frac(tiledUV);
                
                // Apply texture scale và offset cho mỗi ô
                // Center the texture
                float2 textureUV = (cellUV - 0.5) / _TextureScale + 0.5;
                textureUV += _TextureOffset.xy;
                
                // Sample texture
                fixed4 texColor = tex2D(_MainTex, textureUV);
                
                // Apply color tint
                texColor.rgb *= _Color.rgb;
                
                // Smooth edges nếu cần
                float alpha = texColor.a;
                if (_Smoothness > 0.001) {
                    alpha = smoothstep(0.0, _Smoothness, alpha);
                }
                
                // Mix với background color dựa trên alpha
                fixed4 finalColor;
                finalColor.rgb = lerp(_BackgroundColor.rgb, texColor.rgb, alpha);
                finalColor.a = lerp(_BackgroundColor.a, _Color.a, alpha);
                
                return finalColor;
            }
            ENDCG
        }
    }
    
    Fallback "Sprites/Default"
}