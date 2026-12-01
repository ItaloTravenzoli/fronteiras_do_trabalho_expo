using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Fronteiras;

namespace FronteirasEditor {
    [InitializeOnLoad] public static class GalleryEditor {
        const string ScenePath="Assets/Scenes/Galeria.unity";
        const string MatPath="Assets/Generated/Materials";
        static GalleryEditor(){ EditorApplication.delayCall+=FirstOpen; }
        static void FirstOpen(){
            if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling)return;
            if(SessionState.GetBool("Fronteiras.FirstOpen",false))return;
            SessionState.SetBool("Fronteiras.FirstOpen",true);
            var active=SceneManager.GetActiveScene();
            if(string.IsNullOrEmpty(active.path)&&!active.isDirty) OpenScene();
            else if(active.path==ScenePath){var l=Object.FindFirstObjectByType<GalleryLayout>();if(l!=null&&l.geometria==null)Rebuild(l);}
        }
        [MenuItem("Fronteiras/Abrir galeria")]
        public static void OpenScene(){
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            var scene=EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Single);
            var l=Object.FindFirstObjectByType<GalleryLayout>();
            if(l!=null){if(l.geometria==null)Rebuild(l);Selection.activeGameObject=l.gameObject;}
        }
        [MenuItem("Fronteiras/Gerar ou atualizar geometria")]
        static void RebuildMenu(){var l=Object.FindFirstObjectByType<GalleryLayout>();if(l==null){Debug.LogWarning("Abra a cena Galeria primeiro.");return;} Rebuild(l);}
        public static void Rebuild(GalleryLayout l){
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            var error=l.ValidateLayout(); if(error!=null){EditorUtility.DisplayDialog("Dimensões inválidas",error,"OK");return;}
            if(!AssetDatabase.IsValidFolder("Assets/Generated"))AssetDatabase.CreateFolder("Assets","Generated");
            if(!AssetDatabase.IsValidFolder(MatPath))AssetDatabase.CreateFolder("Assets/Generated","Materials");
            Shader shader=Resources.Load<Shader>("GallerySurface");
            if(shader==null){Debug.LogError("Shader GallerySurface não encontrado.");return;}
            Material Factory(string name,Color color,Texture tex){
                string path=MatPath+"/"+name+".mat";
                var m=AssetDatabase.LoadAssetAtPath<Material>(path);
                if(m==null){m=new Material(shader);AssetDatabase.CreateAsset(m,path);}else m.shader=shader;
                l.ConfigureMaterial(m,color,tex);EditorUtility.SetDirty(m);return m;
            }
            if(l.Build(Factory)){
                EditorUtility.SetDirty(l);EditorSceneManager.MarkSceneDirty(l.gameObject.scene);EditorSceneManager.SaveScene(l.gameObject.scene);AssetDatabase.SaveAssets();
                Debug.Log("Galeria gerada: 10 módulos à esquerda e 6 à direita. Cena salva.",l);
            }
        }
    }
    [CustomEditor(typeof(GalleryLayout))] public class GalleryLayoutInspector : Editor {
        public override void OnInspectorGUI(){
            DrawDefaultInspector();var l=(GalleryLayout)target;
            EditorGUILayout.Space();EditorGUILayout.LabelField("Comprimento total",l.Total.ToString("0.00")+" m");EditorGUILayout.LabelField("Módulo esquerdo",l.ModuloEsquerdo.ToString("0.00")+" m");EditorGUILayout.LabelField("Módulo direito",l.ModuloDireito.ToString("0.00")+" m");
            string error=l.ValidateLayout();if(error!=null)EditorGUILayout.HelpBox(error,MessageType.Error);
            EditorGUILayout.HelpBox("Edite o conteúdo e as dimensões acima. Gerar novamente substitui a geometria anterior e os materiais gerados; alterações manuais nesses objetos serão perdidas.",MessageType.Info);
            using(new EditorGUI.DisabledScope(error!=null||EditorApplication.isPlayingOrWillChangePlaymode))if(GUILayout.Button("Gerar / atualizar galeria e salvar"))GalleryEditor.Rebuild(l);
        }
    }
}
