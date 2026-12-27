Shader "SL2/LowLightLCD" {
 Properties { _MainTex ("Live feed", 2D) = "white" {} }
 SubShader {
  Tags { "RenderType"="Opaque" }
  Pass {
   Cull Off
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   struct v2f {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
   sampler2D _MainTex;
   v2f vert(appdata_base v){
     v2f o;o.pos=mul(UNITY_MATRIX_MVP,v.vertex);o.uv=v.texcoord.xy;return o;
   }
   fixed4 frag(v2f i):SV_Target {
      float3 pix=tex2D(_MainTex,i.uv).rgb;
      float lum=dot(pix,float3(.25,.65,.1));
      float2 p=i.uv-.5;
      float shade=1.-.88*dot(p,p);
      float lines=.942+.058*sin(i.uv.y*490.);
      float grain=frac(sin(dot(floor(i.uv*float2(320.,208.)),float2(12.9898,78.233))+floor(_Time.y*12.))*43758.54)-.5;
      float value=saturate(sqrt(lum)*1.14+.018+grain*.037)*lines*shade;
      return fixed4(value*float3(.21,.91,.72)+value*value*float3(.18,0.,.07),1.);
   }
   ENDCG
  }
 }
 Fallback "Unlit/Texture"
}