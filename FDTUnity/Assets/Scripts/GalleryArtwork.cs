using System;
using UnityEngine;

namespace Fronteiras {
    public enum MediaKind { Imagem = 0, Audio = 1, Video = 2, ExternalLink = 3 }
    [Serializable] public class ArtworkData {
        public string id;
        public string titulo;
        public string autor;
        [TextArea(2,6)] public string descricao;
        public MediaKind tipo;
        public Texture2D imagem;
        [Tooltip("Imagem da legenda expositiva; deixe vazia se ainda não disponível.")] public Texture2D imagemLegenda;
        [Tooltip("URL HTTP(S) ou caminho relativo ao index.html para áudio/vídeo. Links externos exigem URL HTTP(S).") ] public string url;
        [Min(0)] public float larguraImagem;
        [Min(0)] public float alturaImagem;
    }
    public class GalleryArtwork : MonoBehaviour {
        public ArtworkData dados;
        public float larguraModulo;
    }
}
