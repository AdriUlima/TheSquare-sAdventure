Shader "Adri888/Grid2D"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _LineColor ("Line Color", Color) = (0.7, 0.7, 0.7, 1)
        _CellSize ("Cell Size", Vector) = (1, 1, 0, 0)
        _CellGap ("Cell Gap", Vector) = (0.1, 0.1, 0, 0)
        _GridOffset ("Grid Offset", Vector) = (1, 1, 0, 0)
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
        }

        Pass
        {
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 positionWS : TEXCOORD0;
                float2 uv : TEXCOORD1;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _LineColor;
                float4 _CellSize;
                float4 _CellGap;
                float4 _GridOffset;
                float4 _MainTex_ST;
            CBUFFER_END

            Varyings Vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs positionInputs =
                    GetVertexPositionInputs(input.positionOS.xyz);

                output.positionHCS = positionInputs.positionCS;
                output.positionWS = positionInputs.positionWS.xy;
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 period = _CellSize.xy + _CellGap.xy;
                float2 p = input.positionWS - _GridOffset.xy;

                // Posición dentro de la celda repetida.
                float2 inPeriod = frac(p / period) * period;

                // El gap está después del tile, hasta el final del periodo.
                float inGapX = step(_CellSize.x, inPeriod.x);
                float inGapY = step(_CellSize.y, inPeriod.y);
                float isGap = max(inGapX, inGapY);

                // Tile: alpha 0. Gap: color configurado en el material.
                return half4(_LineColor.rgb, _LineColor.a * isGap);
            }
            ENDHLSL
        }
    }
}