Shader "Fronteiras/GallerySurface" {
 Properties { _Color ("Cor", Color) = (1,1,1,1) _MainTex ("Imagem", 2D) = "white" {} _GalleryLength ("Comprimento", Float) = 46 _ShadowLength ("Sombra", Float) = 8 _GalleryOrigin ("Origem Z", Float) = 0 }
 SubShader { Tags { "RenderType"="Opaque" "Queue"="Geometry" } Cull Back ZWrite On
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex; float4 _MainTex_ST; fixed4 _Color; float _GalleryLength, _ShadowLength, _GalleryOrigin;
 struct appdata { float4 vertex:POSITION; float2 uv:TEXCOORD0; };
 struct v2f { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float z:TEXCOORD1; };
 v2f vert(appdata v) { v2f o; o.pos=UnityObjectToClipPos(v.vertex); o.uv=TRANSFORM_TEX(v.uv,_MainTex); o.z=mul(unity_ObjectToWorld,v.vertex).z-_GalleryOrigin; return o; }
 fixed4 frag(v2f i):SV_Target { float d=min(i.z,_GalleryLength-i.z); float light=smoothstep(1.5,max(1.6,_ShadowLength),d); fixed4 c=tex2D(_MainTex,i.uv)*_Color; return fixed4(lerp(fixed3(.115,.115,.12),c.rgb,c.a)*light,1); }
 ENDCG
 }
 }
 Fallback Off
}
