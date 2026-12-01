using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using FingerTouch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace Fronteiras {
    [DisallowMultipleComponent] public class GalleryVisitor : MonoBehaviour {
        public GalleryLayout layout;
        public Camera olhos;
        public CharacterController controlador;
        [Min(1)] public float alcance=5.5f;
        bool iniciado, painel, midiaAberta, touchMode;
        float yaw,pitch,vertical;
        // Input Actions do pacote novo. O IMGUI continua apenas para desenhar os menus.
        InputActionMap navigation;
        InputAction moveAction, lookAction, interactAction, pauseAction;
        float captureDeadline;
        int beginFrame;
        bool touchEnabled;
        const float MouseDegreesPerPixel = .10f;
        int moveFinger=-1,lookFinger=-1;
        Vector2 moveOrigin,moveTouch;
        GalleryArtwork alvo, selecionada;
        Vector2 tapOrigin;
        int tapFinger=-1;
        bool tapMoved;
        GalleryArtwork tapAlvo;
        Vector2 scroll;
        GUIStyle heading,body,small;
        float uiScale;
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void FronteirasOpenMedia(string id,string kind,string url,string title,string author,string target);
#endif
        void Awake(){
            navigation=new InputActionMap("Navigation");
            moveAction=navigation.AddAction("Move",InputActionType.Value,expectedControlLayout:"Vector2");
            moveAction.AddCompositeBinding("2DVector").With("Up","<Keyboard>/w").With("Down","<Keyboard>/s").With("Left","<Keyboard>/a").With("Right","<Keyboard>/d");
            moveAction.AddCompositeBinding("2DVector").With("Up","<Keyboard>/upArrow").With("Down","<Keyboard>/downArrow").With("Left","<Keyboard>/leftArrow").With("Right","<Keyboard>/rightArrow");
            lookAction=navigation.AddAction("Look",InputActionType.Value,"<Mouse>/delta",expectedControlLayout:"Vector2");
            interactAction=navigation.AddAction("Interact",InputActionType.Button,"<Keyboard>/e");
            interactAction.AddBinding("<Mouse>/leftButton");
            pauseAction=navigation.AddAction("Pause",InputActionType.Button,"<Keyboard>/escape");
        }
        void OnEnable(){
            navigation.Enable();
            EnhancedTouchSupport.Enable();touchEnabled=true;
        }
        void Start(){ Application.targetFrameRate=60; QualitySettings.vSyncCount=0; yaw=transform.eulerAngles.y; touchMode=false; ReleaseCursor(); }
        void OnDisable(){
            navigation?.Disable();
            if(touchEnabled){EnhancedTouchSupport.Disable();touchEnabled=false;}
            ReleaseCursor();
        }
        void OnDestroy(){navigation?.Dispose();}
        void ResetGestures(){moveFinger=lookFinger=tapFinger=-1;tapAlvo=null;tapMoved=false;}
        void ReleaseCursor(){ Cursor.lockState=CursorLockMode.None; Cursor.visible=true; }
        void Capture(){ if(!touchMode){ Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false; } }
        void Begin(bool useTouch){
            touchMode=useTouch;ResetGestures();iniciado=true;
            beginFrame=Time.frameCount;captureDeadline=Time.unscaledTime+1.5f;
            if(touchMode)ReleaseCursor();else Capture();
        }
        void Update(){
            // O suporte a toque anunciado pelo navegador NÃO muda o modo escolhido.
            if(!iniciado||painel||midiaAberta||Time.frameCount<=beginFrame)return;
            if(pauseAction.WasPressedThisFrame()){iniciado=false;ResetGestures();ReleaseCursor();return;}
            if(!touchMode && Cursor.lockState!=CursorLockMode.Locked){
                if(Time.unscaledTime>=captureDeadline){iniciado=false;ReleaseCursor();}
                return;
            }
            Vector2 mov=Vector2.zero;
            if(touchMode) mov=TouchInput();
            else {
                Vector2 delta=lookAction.ReadValue<Vector2>();
                yaw+=delta.x*MouseDegreesPerPixel*layout.sensibilidade;
                pitch-=delta.y*MouseDegreesPerPixel*layout.sensibilidade;
                mov=moveAction.ReadValue<Vector2>();
            }
            pitch=Mathf.Clamp(pitch,-85,85);transform.rotation=Quaternion.Euler(0,yaw,0);olhos.transform.localRotation=Quaternion.Euler(pitch,0,0);
            if(controlador.isGrounded)vertical=-1;else vertical=Mathf.Max(-9,vertical-9.81f*Time.deltaTime);
            Vector3 direction=transform.right*mov.x+transform.forward*mov.y;
            controlador.Move((Vector3.ClampMagnitude(direction,1)*layout.velocidade+Vector3.up*vertical)*Time.deltaTime);
            Wrap();
            alvo=null;
            if(Physics.Raycast(olhos.transform.position,olhos.transform.forward,out RaycastHit hit,alcance,~0,QueryTriggerInteraction.Ignore)) alvo=hit.collider.GetComponentInParent<GalleryArtwork>();
            if(tapAlvo!=null){alvo=tapAlvo;tapAlvo=null;OpenArtwork();return;}
            if(alvo!=null&&!touchMode&&interactAction.WasPressedThisFrame())OpenArtwork();
        }
        // O deslocamento é periódico e preserva X, Y, rotação e movimento.
        void Wrap(){
            float z=transform.localPosition.z; float lo=layout.spawnA.localPosition.z,hi=layout.spawnB.localPosition.z; float span=hi-lo;
            if(z>=lo&&z<hi)return;
            var p=transform.localPosition;p.z=lo+Mathf.Repeat(z-lo,span);
            controlador.enabled=false;transform.localPosition=p;controlador.enabled=true;
        }
        Vector2 TouchInput(){
            float s=Mathf.Max(.65f,Mathf.Min(Screen.width/900f,Screen.height/540f));
            foreach(FingerTouch t in FingerTouch.activeTouches){
                Vector2 pos=t.screenPosition;
                if(t.phase==TouchPhase.Began){
                    // Evita que o botão de interação e o botão de pausa virem gestos.
                    if(pos.y<80*s && pos.x>Screen.width*.48f || pos.y>Screen.height-65*s)continue;
                    if(tapFinger<0){tapFinger=t.touchId;tapOrigin=pos;tapMoved=false;}else tapMoved=true;
                    if(pos.x<Screen.width*.48f && moveFinger<0){moveFinger=t.touchId;moveOrigin=pos;moveTouch=pos;}
                    else if(pos.x>=Screen.width*.48f&&lookFinger<0)lookFinger=t.touchId;
                }
                if(t.touchId==tapFinger){
                    if((pos-tapOrigin).magnitude>18*s)tapMoved=true;
                    if(t.phase==TouchPhase.Ended){
                        if(!tapMoved && Physics.Raycast(olhos.ScreenPointToRay(new Vector3(pos.x,pos.y,0)),out RaycastHit hit,alcance,~0,QueryTriggerInteraction.Ignore)) tapAlvo=hit.collider.GetComponentInParent<GalleryArtwork>();
                        tapFinger=-1;
                    }else if(t.phase==TouchPhase.Canceled)tapFinger=-1;
                }
                if(t.touchId==moveFinger){moveTouch=pos;if(t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled)moveFinger=-1;}
                if(t.touchId==lookFinger){if(t.phase==TouchPhase.Moved){yaw+=t.delta.x*.13f*layout.sensibilidade/s;pitch-=t.delta.y*.13f*layout.sensibilidade/s;}if(t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled)lookFinger=-1;}
            }
            return moveFinger<0?Vector2.zero:Vector2.ClampMagnitude((moveTouch-moveOrigin)/(65*s),1);
        }
        void OpenArtwork(){
            if(alvo==null)return;
            selecionada=alvo;scroll=Vector2.zero;ResetGestures();ReleaseCursor();
#if UNITY_WEBGL && !UNITY_EDITOR
            var d=selecionada.dados;
            if(d.tipo!=MediaKind.Imagem){
                painel=false;midiaAberta=true;
                WebGLInput.captureAllKeyboardInput=false;
                FronteirasOpenMedia(d.id,d.tipo.ToString(),d.url??"",d.titulo??"",d.autor??"",gameObject.name);
                return;
            }
#endif
            painel=true;
        }
        void CloseArtwork(){painel=false;selecionada=null;iniciado=touchMode;ResetGestures();ReleaseCursor();}
        [UnityEngine.Scripting.Preserve] public void OnMediaClosed(string unused){
            midiaAberta=false;painel=false;selecionada=null;iniciado=touchMode;ResetGestures();
#if UNITY_WEBGL && !UNITY_EDITOR
            WebGLInput.captureAllKeyboardInput=true;
#endif
            // A nova captura do mouse exige um gesto do visitante no navegador.
            ReleaseCursor();
        }
        string PreviewUrl(ArtworkData d){
            if(string.IsNullOrWhiteSpace(d.url))return null;
            if(Uri.TryCreate(d.url,UriKind.Absolute,out Uri u)&&(u.Scheme=="http"||u.Scheme=="https"))return u.AbsoluteUri;
            if(d.tipo==MediaKind.ExternalLink)return null;
            if(string.IsNullOrWhiteSpace(layout.servidorMidia))return null;
            if(Uri.TryCreate(layout.servidorMidia.TrimEnd('/')+"/",UriKind.Absolute,out Uri b)&&Uri.TryCreate(b,d.url,out Uri r)&&(r.Scheme=="http"||r.Scheme=="https"))return r.AbsoluteUri;
            return null;
        }
        void Styles(){ if(heading!=null)return;
            heading=new GUIStyle(GUI.skin.label){fontSize=25,fontStyle=FontStyle.Bold,wordWrap=true};heading.normal.textColor=Color.white;
            body=new GUIStyle(GUI.skin.label){fontSize=16,wordWrap=true};body.normal.textColor=new Color(.94f,.94f,.94f);
            small=new GUIStyle(body){fontSize=13};
        }
        static void Fill(Rect rect,Color c){Color old=GUI.color;GUI.color=c;GUI.DrawTexture(rect,Texture2D.whiteTexture);GUI.color=old;}
        void OnGUI(){
            Styles();uiScale=Mathf.Max(.45f,Mathf.Min(Screen.width/900f,Screen.height/540f));
            Matrix4x4 old=GUI.matrix;GUI.matrix=Matrix4x4.Scale(new Vector3(uiScale,uiScale,1));float w=Screen.width/uiScale,h=Screen.height/uiScale;
            float dist=Mathf.Min(transform.localPosition.z,layout.Total-transform.localPosition.z);
            float black=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(1.55f,5.5f,dist));
            if(black>0)Fill(new Rect(0,0,w,h),new Color(0,0,0,black));
            if(!midiaAberta){
                if(painel&&selecionada!=null)ArtworkPanel(w,h);
                else if(!iniciado)StartPanel(w,h);
                else {
                    if(touchMode){
                        if(GUI.Button(new Rect(w-112,15,96,44),"Pausar")){iniciado=false;ResetGestures();ReleaseCursor();}
                        GUI.Label(new Rect(16,h-48,Mathf.Min(400,w*.48f),36),"Arraste à esquerda para andar; à direita para olhar.",small);
                        if(moveFinger>=0){Vector2 p=moveOrigin/uiScale;Vector2 q=moveTouch/uiScale; Fill(new Rect(p.x-42,h-p.y-42,84,84),new Color(1,1,1,.12f));Fill(new Rect(q.x-16,h-q.y-16,32,32),new Color(1,1,1,.35f));}
                    } else GUI.Label(new Rect(16,12,380,32),"WASD / setas · Mouse · Clique / E: obra · Esc: pausa",small);
                    if(alvo!=null){
                        string action=alvo.dados.tipo==MediaKind.Audio?"Ouvir obra":alvo.dados.tipo==MediaKind.Video?"Assistir à obra":alvo.dados.tipo==MediaKind.ExternalLink?"Acessar obra":"Ver obra";
                        string msg=touchMode?action:"Clique / E: "+action;float bw=Mathf.Min(340,w*.55f);Rect r=new Rect(w-bw-15,h-68,bw,52);
                        if(GUI.Button(r,msg))OpenArtwork();
                    }
                }
            }
            GUI.matrix=old;
        }
        void StartPanel(float w,float h){
            Fill(new Rect(0,0,w,h),new Color(0,0,0,.72f));float pw=Mathf.Min(560,w-32),ph=Mathf.Min(340,h-24),x=(w-pw)/2,y=(h-ph)/2;
            GUILayout.BeginArea(new Rect(x,y,pw,ph));GUILayout.Label("Fronteiras do Trabalho",heading);GUILayout.Space(10);
            GUILayout.Label("Caminhe com WASD ou as setas. Use o mouse para olhar. Aponte para uma obra e clique ou pressione E para abrir. Esc libera o cursor. Em celulares e tablets, escolha o modo toque.",body);
            GUILayout.Space(15);
            if(GUILayout.Button("Entrar / retomar — teclado e mouse (WASD)",GUILayout.Height(48)))Begin(false);
            GUILayout.Space(8);
            if(GUILayout.Button("Modo toque — celular / tablet",GUILayout.Height(44)))Begin(true);
            GUILayout.EndArea();
        }
        void ArtworkPanel(float w,float h){
            Fill(new Rect(0,0,w,h),new Color(0,0,0,.83f));float pw=Mathf.Min(680,w-30),ph=Mathf.Min(500,h-24);
            GUILayout.BeginArea(new Rect((w-pw)/2,(h-ph)/2,pw,ph),GUI.skin.box);
            var d=selecionada.dados;GUILayout.Label(d.titulo,heading);GUILayout.Label(d.autor??"",body);
            scroll=GUILayout.BeginScrollView(scroll,GUILayout.ExpandHeight(true));GUILayout.Label(d.descricao??"",body);
            if(d.tipo!=MediaKind.Imagem){
                string url=PreviewUrl(d);
                if(url==null)GUILayout.Label("Recurso ainda não configurado para prévia. Informe a URL no Inspector ou a base HTTP(S) do servidor de mídia.",body);
                else if(GUILayout.Button("Abrir recurso no navegador",GUILayout.Height(44)))Application.OpenURL(url);
                GUILayout.Label("Prévia no Editor: navegador externo. No build Web, o player é integrado à galeria.",small);
            }
            GUILayout.EndScrollView();if(GUILayout.Button("Voltar à galeria",GUILayout.Height(48)))CloseArtwork();GUILayout.EndArea();
        }
    }
}
