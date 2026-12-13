Shader "Custom/SkyboxPitch"
{
    Properties
    {
        _Tint ("Tint", Color) = (.5, .5, .5, .5)
        [Gamma] _Exposure ("Exposure", Range(0, 8)) = 1
        _Pitch ("Pitch", Range(-180, 180)) = 0
        [NoScaleOffset] _Tex ("Cubemap", Cube) = "grey" {}
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            samplerCUBE _Tex;
            half4 _Tex_HDR;
            half4 _Tint;
            half _Exposure;
            float _Pitch;

            struct appdata
            {
                float4 vertex : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float3 dir : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            v2f vert (appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.vertex = UnityObjectToClipPos(v.vertex);

                // rotate the view direction around the X axis
                float a = radians(_Pitch);
                float s = sin(a), c = cos(a);
                float3 p = v.vertex.xyz;
                o.dir = float3(p.x, c * p.y - s * p.z, s * p.y + c * p.z);
                return o;
            }

            half4 frag (v2f i) : SV_Target
            {
                half4 tex = texCUBE(_Tex, i.dir);
                half3 col = DecodeHDR(tex, _Tex_HDR);
                col *= _Tint.rgb * unity_ColorSpaceDouble.rgb * _Exposure;
                return half4(col, 1);
            }
            ENDCG
        }
    }
    Fallback Off
}
