Shader "Adri888/GridShader"
{
    Properties
    {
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
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 positionWS : TEXCOORD0;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _LineColor;
                float4 _CellSize;
                float4 _CellGap;
                float4 _GridOffset;
            CBUFFER_END

            Varyings Vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs positionInputs =
                    GetVertexPositionInputs(input.positionOS.xyz);

                output.positionHCS = positionInputs.positionCS;
                output.positionWS = positionInputs.positionWS.xy;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 cell = max(_CellSize.xy, float2(0.0001, 0.0001));
                float2 gap = max(_CellGap.xy, float2(0.0, 0.0));
                float2 period = cell + gap;

                float2 p = input.positionWS - _GridOffset.xy;
                float2 inCell = p - floor(p / period) * period;

                // Dibuja en el gap de cada celda.
                float lineX = step(cell.x, inCell.x);
                float lineY = step(cell.y, inCell.y);
                float lineMask = max(lineX, lineY);

                return half4(_LineColor.rgb, _LineColor.a * lineMask);
            }
            ENDHLSL
        }
    }
}