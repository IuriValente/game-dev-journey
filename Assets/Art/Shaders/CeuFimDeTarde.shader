// Ceu de fim de tarde com sol e nuvens "em blocos" (combina com o estilo voxel).
Shader "Aviao/CeuFimDeTarde"
{
    Properties
    {
        _Zenite ("Cor do alto", Color) = (0.20, 0.38, 0.68, 1)
        _Horizonte ("Cor do horizonte", Color) = (0.95, 0.72, 0.52, 1)
        _Solo ("Cor abaixo do horizonte", Color) = (0.55, 0.45, 0.38, 1)
        _CorSol ("Cor do sol", Color) = (1.0, 0.78, 0.45, 1)
        _DirSol ("Direcao do sol", Vector) = (0.5, 0.3, -0.8, 0)
        _CorNuvem ("Cor das nuvens", Color) = (1.0, 0.88, 0.76, 1)
        _Cobertura ("Quantidade de nuvens", Range(0,1)) = 0.45
        _Bloco ("Blocos por nuvem (menos = blocos maiores)", Float) = 14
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

            float4 _Zenite, _Horizonte, _Solo, _CorSol, _DirSol, _CorNuvem;
            float _Cobertura, _Bloco;

            struct v2f { float4 pos : SV_POSITION; float3 dir : TEXCOORD0; };

            v2f vert(float4 v : POSITION)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v);
                o.dir = v.xyz;
                return o;
            }

            float hash(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }

            float noise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(hash(i), hash(i + float2(1, 0)), f.x),
                            lerp(hash(i + float2(0, 1)), hash(i + float2(1, 1)), f.x), f.y);
            }

            float fbm(float2 p)
            {
                return noise(p) * 0.55 + noise(p * 2.1) * 0.3 + noise(p * 4.3) * 0.15;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 d = normalize(i.dir);
                float alto = saturate(d.y);
                float3 cor = lerp(_Horizonte.rgb, _Zenite.rgb, pow(alto, 0.45));

                float3 sol = normalize(_DirSol.xyz);
                float s = saturate(dot(d, sol));
                cor += _CorSol.rgb * (pow(s, 8.0) * 0.25 + pow(s, 64.0) * 0.45);
                cor += _CorSol.rgb * smoothstep(0.9993, 0.9996, s) * 8.0;

                if (d.y > 0.01)
                {
                    float2 uv = d.xz / (d.y + 0.12) * 2.2;
                    float2 bloco = floor(uv * _Bloco) / _Bloco;
                    float n = fbm(bloco * 1.3 + 7.0);
                    float nuvem = smoothstep(1.0 - _Cobertura, 1.0 - _Cobertura + 0.12, n);
                    float3 corNuvem = lerp(_CorNuvem.rgb, _Zenite.rgb * 1.1, smoothstep(0.62, 0.85, n) * 0.45);
                    corNuvem += _CorSol.rgb * pow(s, 6.0) * 0.35;
                    cor = lerp(cor, corNuvem, nuvem * smoothstep(0.02, 0.18, d.y) * 0.9);
                }

                cor = lerp(cor, _Solo.rgb, smoothstep(0.0, -0.08, d.y));
                return fixed4(cor, 1);
            }
            ENDCG
        }
    }
}
