Shader "Custom/SeeThrough"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Radius ("Radius", Range(0, 50)) = 10
        _BlurRadius ("BlurRadius", Range (0, 50)) = 10
        _Position ("Position", Vector) = (0, 0, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        LOD 100
        Blend SrcAlpha OneMinusSrcAlpha // Enable transparency

        // Stencil setup
        Stencil {
            Ref 1
            Comp notequal
            Pass keep
        }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            // make fog work
            //#pragma multi_compile_fog

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                //UNITY_FOG_COORDS(1)
                float4 vertex : SV_POSITION;
                float3 worldPos : TEXCOORD1;
            };

            sampler2D _MainTex;
            sampler2D _ShadowMap;
            float4 _MainTex_ST;
            float _Radius;
            float4 _Position;
            float _BlurRadius;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                //UNITY_TRANSFER_FOG(o,o.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // sample the texture
                fixed4 col = tex2D(_MainTex, i.uv);

                float dist = distance(i.worldPos, _Position.xyz);
                if (dist < _Radius) {
                    col = fixed4(0, 0, 0, 0); // Change color to red within radius
                }
                if(dist < _BlurRadius && dist > _Radius && col.a > 0.5) {
                    float alpha = smoothstep(_Radius, _BlurRadius, dist);
                    col = lerp(col, tex2D(_MainTex, i.uv), alpha);
                    col.a = alpha;
                }
                // apply fog
                //UNITY_APPLY_FOG(i.fogCoord, col);
                return col;
            }
            ENDCG
        }
    }
}
