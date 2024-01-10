Shader "Custom/SeeThrough"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _MainTex ("Albedo (RGB)", 2D) = "white" {}
        //_Glossiness ("Smoothness", Range(0,1)) = 0.5
        //_Metallic ("Metallic", Range(0,1)) = 0.0
        _Radius ("Radius", Range(0, 50)) = 10
        _BlurRadius ("BlurRadius", Range (0, 50)) = 10
        _Position ("Position", Vector) = (0, 0, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" }

        Blend SrcAlpha OneMinusSrcAlpha // Enable transparency

        LOD 200

        CGPROGRAM
        // Physically based Standard lighting model, and enable shadows on all light types
        #pragma surface surf Lambert vertex:vert

        // Use shader model 3.0 target, to get nicer looking lighting
        #pragma target 3.0

        sampler2D _MainTex;

        struct Input
        {
            float2 uv_MainTex;
            float3 worldPos;
        };

        //half _Glossiness;
        //half _Metallic;
        fixed4 _Color;
        float _Radius;
        float4 _Position;
        float _BlurRadius;

        // Add instancing support for this shader. You need to check 'Enable Instancing' on materials that use the shader.
        // See https://docs.unity3d.com/Manual/GPUInstancing.html for more information about instancing.
        // #pragma instancing_options assumeuniformscaling
        UNITY_INSTANCING_BUFFER_START(Props)
            // put more per-instance properties here
        UNITY_INSTANCING_BUFFER_END(Props)

        void vert (inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
        }

        void surf (Input IN, inout SurfaceOutput o)
        {
            // Albedo comes from a texture tinted by color
            fixed4 c = tex2D (_MainTex, IN.uv_MainTex) * _Color;

            float dist = distance(IN.worldPos, _Position.xyz);

            clip (dist - _Radius);
/*
            float dist = distance(IN.worldPos, _Position.xyz);
            if (dist < _Radius) {
                c.a = 0; // Change color to clear within radius
            }
            if(dist < _BlurRadius && dist > _Radius && c.a > 0.5) {
                float alpha = smoothstep(_Radius, _BlurRadius, dist);
                c = lerp(c, tex2D(_MainTex, IN.uv_MainTex), alpha);
                c.a = alpha;
            }
*/
            o.Albedo = c.rgb;
            // Metallic and smoothness come from slider variables
            //o.Metallic = _Metallic;
            //o.Smoothness = _Glossiness;
            o.Alpha = c.a;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
