using System;
using UnityEngine;

namespace Fronteiras {
    [DisallowMultipleComponent]
    public class GalleryLayout : MonoBehaviour {
        [Header("Arquitetura (metros)")]
        [Min(15)] public float comprimentoUtil=30;
        [Min(3)] public float largura=8f;
        [Min(2.5f)] public float altura=3.4f;
        [Min(4)] public float sombra=8;
        [Min(0)] public float margem=.6f;
        [Min(0)] public float intervaloRegular=1;
        [Min(0)] public float intervaloAutores=2;
        [Min(0)] public float intervaloMesmoAutor=.4f;
        [Min(.8f)] public float centroObra=1.5f;
        [Min(.3f)] public float alturaObra=1.35f;
        [Header("Navegação")]
        [Min(.2f)] public float velocidade=1.8f;
        [Range(1,2)] public float alturaOlhos=1.65f;
        [Range(.05f,5)] public float sensibilidade=1.7f;
        [Header("Mídia no servidor")]
        [Tooltip("URL base HTTP(S) para testar no Editor ou em builds nativos. Na Web, os caminhos são relativos ao index.html.")] public string servidorMidia = "";
        [Header("Conteúdo: 1–6, 8, 9.1–9.2, 10, 12, 11.1–11.5")]
        public ArtworkData[] obras = Defaults();
        [HideInInspector] public Transform geometria;
        [HideInInspector] public Transform spawnA,spawnB;
        [HideInInspector] public GalleryVisitor visitante;
        public float Total => comprimentoUtil+2*sombra;
        public float ModuloEsquerdo => (comprimentoUtil-2*margem-7*intervaloRegular-2*intervaloMesmoAutor)/10;
        public float ModuloDireito => (comprimentoUtil-2*margem-intervaloAutores-4*intervaloMesmoAutor)/6;
        public static ArtworkData[] Defaults() {
            string[] ids={"1","2","3","4","5","6","8","9.1","9.2","10","12","11.1","11.2","11.3","11.4","11.5"};
            var a=new ArtworkData[ids.Length];
            for(int i=0;i<a.Length;i++) {
                string id=ids[i];
                a[i]=new ArtworkData {id=id,titulo="Obra a definir",autor="",descricao="",tipo=id=="1"||id=="2"?MediaKind.ExternalLink:id=="3"?MediaKind.Audio:(id=="4"||id=="5"||id=="6"||id=="9.1"||id=="9.2"||id=="10"?MediaKind.Video:MediaKind.Imagem),url=DefaultUrl(id)};
            }
            return a;
        }
        static string DefaultUrl(string id) {
            if(id=="3")return "audio/03.mp3";
            if(id=="4"||id=="5"||id=="6"||id=="9.1"||id=="9.2"||id=="10")return "videos/"+(id=="10"?id:"0"+id)+".mp4";
            return "";
        }
        public void EnsureData() {
            var d=Defaults();
            if(obras==null || obras.Length!=d.Length) {
                var old=obras; obras=d;
                if(old!=null) for(int i=0;i<d.Length;i++) {
                    var match=Array.Find(old,x=>x!=null && x.id==d[i].id);
                    if(match!=null) obras[i]=match;
                }
            }
            for(int i=0;i<d.Length;i++) if(obras[i]==null || string.IsNullOrEmpty(obras[i].id)) obras[i]=d[i];
        }
        public string ValidateLayout() {
            if(ModuloEsquerdo<.6f || ModuloDireito<.6f) return "Comprimento insuficiente para os intervalos configurados (módulo mínimo: 0,60 m).";
            if(centroObra+alturaObra/2>altura-.2f || centroObra-alturaObra/2<.45f) return "A altura das obras não cabe na parede ou não deixa espaço para as legendas.";
            if(alturaOlhos>altura-.3f || sombra<4 || largura<3) return "Dimensões incompatíveis com o visitante ou as zonas de sombra.";
            return null;
        }
        void Awake() {
            EnsureData();
            if(geometria==null || visitante==null) Build(null);
        }
        Material MaterialFor(string nome,Color cor,Texture tex,Func<string,Color,Texture,Material> factory) {
            if(factory!=null) return factory(nome,cor,tex);
            Shader shader=Resources.Load<Shader>("GallerySurface");
            if(shader==null) shader=Shader.Find("Fronteiras/GallerySurface");
            var m=new Material(shader); m.name=nome; ConfigureMaterial(m,cor,tex); return m;
        }
        public void ConfigureMaterial(Material m,Color cor,Texture tex) {
            m.SetColor("_Color",cor); m.SetTexture("_MainTex",tex==null?Texture2D.whiteTexture:tex);
            m.SetFloat("_GalleryLength",Total); m.SetFloat("_ShadowLength",sombra); m.SetFloat("_GalleryOrigin",transform.position.z);
        }
        static GameObject Primitive(PrimitiveType tipo,string nome,Transform pai,Vector3 pos,Vector3 escala,Material mat) {
            var go=GameObject.CreatePrimitive(tipo); go.name=nome; go.transform.SetParent(pai,false); go.transform.localPosition=pos; go.transform.localScale=escala;
            go.GetComponent<Renderer>().sharedMaterial=mat; return go;
        }
        static void Remove(GameObject go) { if(go==null)return; if(Application.isPlaying) {go.SetActive(false);Destroy(go);} else DestroyImmediate(go); }
        static Transform Node(string nome,Transform pai,Vector3 pos) { var g=new GameObject(nome).transform;g.SetParent(pai,false);g.localPosition=pos;return g; }
        public bool Build(Func<string,Color,Texture,Material> factory) {
            EnsureData(); string err=ValidateLayout(); if(err!=null) { Debug.LogError(err,this);return false; }
            if(geometria!=null) Remove(geometria.gameObject);
            geometria=Node("Galeria - geometria gerada",transform,Vector3.zero);
            var arq=Node("Arquitetura",geometria,Vector3.zero);
            var wall=MaterialFor("Parede",Color.white,null,factory);
            var floor=MaterialFor("Piso",new Color(.29f,.29f,.30f),null,factory);
            var ceiling=MaterialFor("Teto",new Color(.22f,.23f,.24f),null,factory);
            var strip=MaterialFor("Faixa_luminosa",new Color(.94f,.92f,.85f),null,factory);
            Primitive(PrimitiveType.Cube,"Piso",arq,new Vector3(0,-.1f,Total/2),new Vector3(largura+.3f,.2f,Total),floor);
            Primitive(PrimitiveType.Cube,"Teto",arq,new Vector3(0,altura+.1f,Total/2),new Vector3(largura+.3f,.2f,Total),ceiling);
            Primitive(PrimitiveType.Cube,"Parede esquerda",arq,new Vector3(-largura/2-.1f,altura/2,Total/2),new Vector3(.2f,altura,Total),wall);
            Primitive(PrimitiveType.Cube,"Parede direita",arq,new Vector3(largura/2+.1f,altura/2,Total/2),new Vector3(.2f,altura,Total),wall);
            Primitive(PrimitiveType.Cube,"Extremidade A",arq,new Vector3(0,altura/2,-.1f),new Vector3(largura,altura,.2f),ceiling);
            Primitive(PrimitiveType.Cube,"Extremidade B",arq,new Vector3(0,altura/2,Total+.1f),new Vector3(largura,altura,.2f),ceiling);
            // Faixas visuais de luz: sem luzes dinâmicas dispendiosas.
            for(int s=-1;s<=1;s+=2) Primitive(PrimitiveType.Cube,"Faixa de luz",arq,new Vector3(s*largura*.34f,altura-.035f,Total/2),new Vector3(.055f,.045f,Total-2*sombra+1),strip);
            var left=Node("Parede esquerda - 10 quadros",geometria,Vector3.zero);
            var right=Node("Parede direita - obra 12 e conjunto 11",geometria,Vector3.zero);
            var frame=MaterialFor("Suporte",new Color(.115f,.115f,.12f),null,factory);
            float z=sombra+margem;
            for(int i=0;i<10;i++){ Place(obras[i],left,-1,z+ModuloEsquerdo/2,ModuloEsquerdo,frame,factory); z+=ModuloEsquerdo+((i==4||i==7)?intervaloMesmoAutor:intervaloRegular); }
            z=sombra+margem;
            for(int i=10;i<16;i++){Place(obras[i],right,1,z+ModuloDireito/2,ModuloDireito,frame,factory); z+=ModuloDireito+(i==10?intervaloAutores:intervaloMesmoAutor);}
            // Duas posições equivalentes dentro da região completamente escura.
            spawnA=Node("Spawn A",geometria,new Vector3(0,0,1.15f));
            spawnB=Node("Spawn B",geometria,new Vector3(0,0,Total-1.15f));
            spawnB.localRotation=Quaternion.Euler(0,180,0);
            var p=Node("Visitante FPS",geometria,new Vector3(0,0,2));
            var cc=p.gameObject.AddComponent<CharacterController>();cc.height=alturaOlhos+.15f;cc.radius=.26f;cc.center=Vector3.up*cc.height/2;cc.stepOffset=.15f;cc.minMoveDistance=0;
            var eye=Node("Camera FPS",p,Vector3.up*alturaOlhos); var cam=eye.gameObject.AddComponent<Camera>(); cam.nearClipPlane=.04f;cam.farClipPlane=Total+10;cam.fieldOfView=65;cam.renderingPath=RenderingPath.Forward;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Color.black;eye.gameObject.tag="MainCamera";eye.gameObject.AddComponent<AudioListener>();
            visitante=p.gameObject.AddComponent<GalleryVisitor>(); visitante.layout=this;visitante.olhos=cam;visitante.controlador=cc;
            return true;
        }
        void Place(ArtworkData data,Transform pai,int side,float z,float module,Material frame,Func<string,Color,Texture,Material> factory) {
            var root=Node("Obra "+data.id,pai,new Vector3(side*(largura/2-.045f),centroObra,z));
            root.localRotation=Quaternion.Euler(0,side*90,0);
            var obra=root.gameObject.AddComponent<GalleryArtwork>();obra.dados=data;obra.larguraModulo=module;
            float w=data.larguraImagem>0?Mathf.Min(data.larguraImagem,module):module;
            float h=data.alturaImagem>0?Mathf.Min(data.alturaImagem,alturaObra):alturaObra;
            if(data.imagem!=null) { float ratio=(float)data.imagem.width/data.imagem.height; if(w/h>ratio) w=h*ratio;else h=w/ratio; }
            Primitive(PrimitiveType.Cube,"Suporte / área da obra",root,Vector3.zero,new Vector3(w,h,.055f),frame);
            Color tint=data.imagem!=null?Color.white:data.tipo==MediaKind.Audio?new Color(.55f,.39f,.18f):data.tipo==MediaKind.Video?new Color(.23f,.36f,.51f):new Color(.37f,.37f,.38f);
            var mat=MaterialFor("Obra_"+data.id.Replace('.','_'),tint,data.imagem,factory);
            Primitive(PrimitiveType.Quad,"Imagem / capa",root,new Vector3(0,0,-.031f),new Vector3(w*.985f,h*.985f,1),mat);
            if(data.imagem==null) Label(root,(data.tipo==MediaKind.Audio?"ÁUDIO":data.tipo==MediaKind.Video?"VÍDEO":"OBRA"),new Vector3(0,0,-.039f),.095f,Color.white,TextAnchor.MiddleCenter);
            string title=string.IsNullOrWhiteSpace(data.titulo)?"Obra a definir":data.titulo;
            // Títulos completos, sem numeração. Quebra de linha e ajuste à largura do módulo.
            int maxChars=Mathf.Max(22,Mathf.FloorToInt(module/.055f));
            string legenda=Wrap(title,maxChars)+(string.IsNullOrWhiteSpace(data.autor)?"":"\n"+Wrap(data.autor,maxChars));
            if(data.tipo!=MediaKind.Imagem) legenda+="\n"+(data.tipo==MediaKind.Audio?"[Ouvir obra]":data.tipo==MediaKind.Video?"[Assistir à obra]":"[Acessar obra]");
            var label=Label(root,legenda,new Vector3(0,-h/2-.12f,-.04f),.041f,new Color(.10f,.10f,.10f),TextAnchor.UpperCenter);
            Vector3 bounds=label.GetComponent<MeshRenderer>().localBounds.size;
            float scale=Mathf.Min(1,Mathf.Min((module-.08f)/Mathf.Max(.001f,bounds.x),.54f/Mathf.Max(.001f,bounds.y)));
            label.transform.localScale=Vector3.one*scale;
        }
        static string Wrap(string s,int max){
            if(string.IsNullOrWhiteSpace(s))return "";
            var lines=new System.Collections.Generic.List<string>(); string line="";
            foreach(string word in s.Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries)){
                if(line.Length>0 && line.Length+1+word.Length>max){lines.Add(line);line="";}
                line+=(line.Length==0?"":" ")+word;
            }
            if(line.Length>0)lines.Add(line);return string.Join("\n",lines);
        }
        static GameObject Label(Transform pai,string texto,Vector3 pos,float size,Color cor,TextAnchor anchor){ var t=Node("Legenda",pai,pos); var tm=t.gameObject.AddComponent<TextMesh>(); tm.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); if(tm.font!=null)t.GetComponent<MeshRenderer>().sharedMaterial=tm.font.material;tm.text=texto;tm.fontSize=64;tm.characterSize=size*10;tm.anchor=anchor;tm.alignment=TextAlignment.Center;tm.color=cor;return t.gameObject; }
    }
}
