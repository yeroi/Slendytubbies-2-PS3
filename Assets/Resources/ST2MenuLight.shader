Shader "SL2/MenuLight" {
 Properties { _MainTex("Scene",2D)="white"{} }
 SubShader {
 Pass {
 Cull Off ZWrite Off ZTest Always
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 float4 _TV;
 fixed4 frag(v2f_img i):SV_Target {
    float2 uv=i.uv;
    float3 c=tex2D(_MainTex,uv).rgb;
    float2 p=(uv-_TV.xy)*float2(_TV.z,1);
    float glow=saturate(1.-dot(p,p)*14.);
    float beam=saturate(1.-abs(p.y)*7.)*saturate(1.-abs(p.x)*2.8);
    float3 base=c*float3(.74,1.,.95)+float3(.023,.055,.05);
    float lum=dot(c,float3(.3,.55,.15));
    float grey=saturate(1.-(max(c.r,max(c.g,c.b))-min(c.r,min(c.g,c.b)))*3.);
    float shine=glow*glow*(.17+.18*grey+lum*.4)+beam*beam*.14;
    base+=float3(.15,.83,1)*shine+float3(.01,.056,.006)*saturate(1.-dot(p,p)*3.2);
    float2 q=uv-.5;
    base*=1.-dot(q,q)*.68;
    return fixed4(base,1);
 }
 ENDCG
 }
 }
}