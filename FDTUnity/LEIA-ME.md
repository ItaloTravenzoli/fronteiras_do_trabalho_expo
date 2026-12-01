# Fronteiras do Trabalho — protótipo Unity 3D

Versão alvo: Unity 6000.6.11f1 (macOS). Projeto-fonte editável, sem dependências de assets comerciais. O editor Unity não está disponível no ambiente de geração; importação, compilação e execução ainda precisam ser verificadas localmente.

## Abrir e testar
1. Extraia o ZIP em uma pasta local.
2. No Unity Hub, escolha Add > Add project from disk (Adicionar projeto do disco) e selecione a pasta `FronteirasDoTrabalho`, que contém `Assets`, `Packages` e `ProjectSettings`.
3. Abra com 6000.6.11f1. Aguarde a importação. Se a galeria não abrir automaticamente, use `Fronteiras > Abrir galeria` ou abra `Assets/Scenes/Galeria.unity`.
4. Selecione `Fronteiras - Configuracao da galeria` e clique em `Gerar / atualizar galeria e salvar`. O menu `Fronteiras > Gerar ou atualizar geometria` faz o mesmo. A cena também gera a geometria em tempo de execução se ainda não existir.
5. Clique Play, na aba Game clique Entrar. WASD/setas e mouse; clique ou E para abrir a obra para a qual está olhando; Esc para liberar o cursor. Escolha explicitamente Modo toque para celulares/tablets: arraste a esquerda para caminhar e a direita para olhar; toque na obra ou use o botão de interação. O padrão é WASD, mesmo em navegadores que anunciam toque.

## Editar conteúdo
Importe imagens arrastando-as para Assets. Áudio e vídeos são arquivos externos no servidor. Selecione o objeto de configuração e expanda a lista Obras (16 elementos: 1–6, 8, 9.1, 9.2, 10, 12 e 11.1–11.5). Informe título, autor, descrição, imagem, dimensões opcionais, tipo de interação e URL (links 1 e 2, áudio 3, vídeos 4, 5, 6, 9.1, 9.2 e 10). Em seguida gere novamente e salve. A geometria e os materiais gerados são substituídos; edite os dados de configuração, não a geometria gerada. As imagens preservam proporção e cabem nos módulos. As 16 imagens fornecidas estão vinculadas à cena, com os PNG originais preservados e importação limitada a 2048 px no maior lado para reduzir memória. A obra 7 foi excluída da exposição, sem quadro ou legenda; as demais mantêm seus IDs. Os arquivos de mídia e os dois links externos ainda não foram fornecidos. Consulte Inventario.csv para o mapeamento.

## Arquitetura inicial
- 30 m úteis, 8 m de sombra em cada extremidade, largura 8 m, altura 3,4 m (46 m totais).
- 10 módulos iguais à esquerda, separados por 1 m, exceto 5–6 (mesma artista) e 9.1–9.2 (mesma artista), com 0,4 m. À direita, seis módulos iguais; 2 m entre 12 e 11.1 e 0,4 m entre as peças 11.1–11.5. Margens de 0,6 m. Intervalos medidos entre módulos; imagens menores podem aumentar os vãos visuais.
- Loop bidirecional por reposicionamento nas sombras, preservando posição lateral e orientação; câmera a 1,65 m, caminhada a 1,8 m/s.
- Iluminação contínua simulada por shader (Built-in Render Pipeline), duas faixas lineares no teto, paredes brancas, piso e teto cinza-escuros. Legendas gráficas em PNG e interface IMGUI, sem TextMeshPro. Navegação pelo pacote Input System 1.20.1 (InputActionMap e EnhancedTouch).

## Iluminação contínua e paredes brancas
- Retorno ao shader da versão anterior aos spots: iluminação uniforme na área expositiva e escurecimento gradual nas duas extremidades. As duas faixas do teto são elementos visuais, não luzes físicas.
- Paredes com material branco; piso e teto conservam as cores cinza-escuras da versão anterior. Legendas gráficas fornecidas pelo usuário. As imagens continuam sem alteração de cor na área expositiva.
- Não há Spot Lights, iluminação dinâmica nem necessidade de gerar lightmaps. A ferramenta de bake foi removida.
- Para atualizar uma cena já gerada, use Fronteiras > Gerar ou atualizar geometria e salve. Recomenda-se extrair este ZIP em uma pasta nova para evitar misturar assets de versões anteriores.

## Publicar na Web
No Unity Hub, instale Web Build Support para a versão do editor. No Unity, abra File > Build Profiles, selecione Web, adicione/ative o perfil, confirme a cena Galeria na lista e escolha Build And Run. Confira Player Settings > Other Settings > Active Input Handling: Both, inclusive nas configurações de override do perfil Web, se houver. A movimentação usa exclusivamente o Input System; Both mantém os eventos dos menus IMGUI. Para publicar, hospede a pasta de build em um servidor HTTP(S) com os tipos MIME e cabeçalhos de compressão adequados; não abra index.html diretamente como arquivo local.

No build Web, clique na obra (ou pressione E olhando para ela; no celular toque na obra). Um player HTML5 em sobreposição abre para áudio e vídeo; para obras 1 e 2, aparece um link explícito que abre uma nova aba sem bloqueio de pop-up. A movimentação fica suspensa e a posição é preservada. Feche o painel para retornar; no desktop, clique em Retomar visita para recapturar o mouse. A reprodução é iniciada nos controles do player, sem autoplay. Para a versão nativa e a prévia no Editor, a mídia abre no navegador externo após configurar `Servidor Midia` com a URL base HTTP(S) do servidor, ou informar URLs absolutas no Inspector. Não há player HTML5 no Editor. O projeto não inclui build Web compilado.

## Mídias no servidor
Copie o conteúdo da pasta `ServidorWeb` para a raiz do build Web, ao lado de `index.html`. Preserve a organização:

```
index.html
Build/
TemplateData/  (se presente no template)
midias.json
audio/03.mp3
videos/04.mp4
videos/05.mp4
videos/06.mp4
videos/09.1.mp4
videos/09.2.mp4
videos/10.mp4
```

Preencha `midias.json` com as URLs HTTP(S) das obras 1 e 2. As demais URLs já são relativas e podem ser substituídas por endereços HTTP(S) completos. O player consulta esse JSON ao abrir cada obra, sem recompilação. Se não existir ou não puder ser lido, usa a URL do Inspector; valores vazios também recorrem ao Inspector. As imagens continuam no projeto e não são alteradas pelo JSON. No Editor a prévia usa exclusivamente os dados do Inspector. Remova os arquivos de instrução das pastas de mídia se desejar. Nenhum MP3 ou MP4 foi incluído, pois ainda não foi enviado.

Recomenda-se MP4 com H.264/AAC e Fast Start, MP3 com MIME audio/mpeg, MP4 com video/mp4, HTTPS e suporte a HTTP Range (206) para permitir busca no vídeo. Sirva o JSON como application/json, sem cache prolongado. Prefira hospedar as mídias no mesmo domínio do build e teste no Safari, Chrome e dispositivos móveis. Se hospedar em outro domínio, confira as políticas de acesso e reprodução. Não use file:// para executar o build. Os players integrados são HTML5 e não dependem do YouTube. A ponte JavaScript está em Assets/Plugins/WebGL/MediaOverlay.jslib.

## Decisões de catalogação desta versão
- A nova remessa contém numeração explícita de 11.1 a 11.5 (Cristiano Moreira), 9.1 (Dafne) e 9.2 (Penélope Bloom). A sequência segue esses IDs, mantendo a obra individual 12 (Anna Flávia Augusto) primeiro na parede direita, seguida do conjunto 11.
- A obra 6 tinha autoria duplicada no nome do arquivo; exibimos Ana Claudia Marra apenas uma vez. A grafia dos demais títulos e nomes foi preservada, com normalização Unicode e remoção de espaços excedentes.
- Nenhum número de catálogo é exibido nas legendas ou interface do visitante. Os IDs permanecem no Inspector e no inventário.
- Os módulos da direita têm largura igual, mas as imagens mantêm sua proporção original, portanto seus tamanhos visuais e vãos entre bordas podem variar.

## Navegação — Input System
- `Packages/manifest.json` fixa `com.unity.inputsystem` em 1.20.1 (versão publicada para Unity 6000.6). O Package Manager baixa o pacote na primeira abertura.
- `GalleryVisitor.cs` cria o mapa Navigation (Move, Look, Interact, Pause), com WASD, setas, mouse, E, clique e Esc. O modo toque usa EnhancedTouch e só é ativado mediante escolha explícita. A sensibilidade ajustável no Inspector é multiplicada por 0,10 grau/pixel para o mouse.
- **Active Input Handling = Both**: necessário para os menus IMGUI existentes receberem eventos; nenhum movimento, olhar ou leitura de toque usa UnityEngine.Input. Se a Unity solicitar reinício, reinicie o Editor. Verifique também os overrides do Build Profile Web. A versão de origem não continha ProjectSettings.asset completo; este ZIP inclui uma configuração inicial mínima. O Editor completa os parâmetros padrão ao abrir.
- Para atualizar um projeto já configurado, prefira copiar os scripts, shader e manifest (mescle o manifest se houver dependências extras), preserve os ProjectSettings locais e selecione Both manualmente. Regenere a geometria.
- Na compilação Web, preserve os parâmetros que resolveram o erro anterior (Full With Stacktrace, Managed Stripping Level Minimal, se necessários). O perfil Web efetivo deve usar Both.
- Este ZIP não inclui a compilação Web nem os arquivos de mídia ainda não fornecidos. A migração foi verificada estaticamente, não executada no Unity.

## Legendas gráficas
- 15 PNGs originais vinculados aos respectivos quadros; a obra 12 (Anna Flávia Augusto) ainda não possui imagem de legenda. Não há texto substituto na parede.
- No Inspector do GalleryLayout: larguraLegenda = 0,50 m, alturaLegenda = 0,38 m, distanciaLegenda = 0,05 m entre bordas. Cada legenda é um Quad centrado no eixo X local da obra e situado no mesmo plano da imagem principal, com escala (0.5, 0.38, 1).
- A posição Y local é -h/2 - distanciaLegenda - alturaLegenda/2, sendo h a altura real do suporte principal após ajuste de proporção.
- A correspondência foi conferida pelo texto das imagens: 07.png = Mydzé (ID 8); 08.png = Dafne (ID 9.1); 09.png = Penélope Bloom (ID 9.2). Os demais correspondem aos IDs, desconsiderando zeros iniciais. A obra 7 continua excluída.
- As grafias/créditos das legendas originais foram preservados, sem modificar os metadados anteriores dos players.
- Para adicionar a legenda 12: importe o PNG em Assets/Legendas, selecione a configuração da galeria, expanda Obras, localize ID 12, atribua Imagem Legenda e selecione Fronteiras > Gerar ou atualizar geometria.
- Para atualizar uma cópia existente do projeto preservando configurações locais: copie Assets/Legendas (incluindo .meta), GalleryArtwork.cs, GalleryLayout.cs e atribua as imagens no Inspector conforme MapaLegendas.csv, depois regenere.
- O ZIP contém cena com referências serializadas, gerada no Editor ou em execução pelo GalleryLayout. A compilação Unity não foi realizada neste ambiente.
