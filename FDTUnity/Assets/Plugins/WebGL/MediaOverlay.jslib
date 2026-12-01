mergeInto(LibraryManager.library, {
  FronteirasOpenMedia: function(idPtr, kindPtr, urlPtr, titlePtr, authorPtr, targetPtr) {
    var id = UTF8ToString(idPtr), kind = UTF8ToString(kindPtr), fallback = UTF8ToString(urlPtr);
    var title = UTF8ToString(titlePtr), author = UTF8ToString(authorPtr), target = UTF8ToString(targetPtr);
    var closed = false, media = null, aborter = typeof AbortController !== 'undefined' ? new AbortController() : null;
    var timer = null;
    function notify() { SendMessage(target, 'OnMediaClosed', ''); }
    if (document.getElementById('fronteiras-media')) { notify(); return; }
    if (document.exitPointerLock && document.pointerLockElement) document.exitPointerLock();
    if (document.fullscreenElement && document.exitFullscreen) {
      var exit = document.exitFullscreen(); if (exit && exit.catch) exit.catch(function(){});
    }
    var previousFocus = document.activeElement;
    var overlay = document.createElement('div'); overlay.id = 'fronteiras-media';
    overlay.setAttribute('role','dialog'); overlay.setAttribute('aria-modal','true'); overlay.setAttribute('aria-labelledby','fronteiras-media-title');
    overlay.style.cssText='position:fixed;inset:0;z-index:2147483647;background:rgba(10,10,10,.97);display:flex;align-items:center;justify-content:center;padding:16px;box-sizing:border-box;font:16px system-ui,sans-serif;color:#f4f4f4;';
    var box = document.createElement('section');
    box.style.cssText='width:100%;max-width:1000px;max-height:95vh;overflow:auto;display:flex;flex-direction:column;gap:12px;';
    var heading = document.createElement('h2');heading.id='fronteiras-media-title';heading.textContent=title;heading.style.cssText='font-size:clamp(18px,3vw,28px);margin:0;';
    var by = document.createElement('p');by.textContent=author;by.style.cssText='margin:0;color:#c7c7c7;';
    var close = document.createElement('button');close.type='button';close.textContent='Fechar e voltar à galeria';
    close.style.cssText='align-self:flex-end;padding:12px 18px;background:#eee;color:#151515;border:0;border-radius:4px;cursor:pointer;font:inherit;';
    var content = document.createElement('div');content.style.cssText='display:flex;flex-direction:column;gap:12px;';
    var status = document.createElement('p');status.setAttribute('role','status');status.textContent='Consultando o endereço da obra…';status.style.cssText='margin:4px 0;color:#ccc;';
    function dismiss() {
      if (closed) return;closed=true;
      if(timer!==null)clearTimeout(timer);
      if(aborter)aborter.abort();
      if(media){media.pause();media.removeAttribute('src');media.load();}
      document.removeEventListener('keydown',keys,true);
      overlay.remove();
      if(previousFocus && previousFocus.focus) previousFocus.focus();
      notify();
    }
    function keys(e) {
      if(e.key==='Escape'){e.preventDefault();e.stopPropagation();dismiss();}
      else if(e.key==='Tab'){
        var list=Array.prototype.slice.call(overlay.querySelectorAll('button,a[href],audio[controls],video[controls]'));
        if(!list.length)return;
        var first=list[0],last=list[list.length-1],active=document.activeElement;
        if(e.shiftKey&&(active===first||!overlay.contains(active))){e.preventDefault();last.focus();}
        else if(!e.shiftKey&&(active===last||!overlay.contains(active))){e.preventDefault();first.focus();}
      }
    }
    close.addEventListener('click',dismiss);document.addEventListener('keydown',keys,true);
    box.appendChild(close);box.appendChild(heading);box.appendChild(by);box.appendChild(content);box.appendChild(status);overlay.appendChild(box);document.body.appendChild(overlay);close.focus();
    function render(raw) {
      if(closed)return;
      if(typeof raw!=='string'||!raw.trim()){status.textContent='O endereço desta obra ainda não foi configurado.';return;}
      var u;
      try {u=kind==='ExternalLink'?new URL(raw):new URL(raw,document.baseURI);}
      catch(e){status.textContent='O endereço desta obra é inválido.';return;}
      if(u.protocol!=='https:'&&u.protocol!=='http:'){status.textContent='Use um endereço HTTP ou HTTPS.';return;}
      if(location.protocol==='https:'&&u.protocol==='http:'&&kind!=='ExternalLink'){status.textContent='A mídia precisa usar HTTPS quando a exposição utiliza HTTPS.';return;}
      if(kind==='ExternalLink'){
        var link=document.createElement('a');link.href=u.href;link.target='_blank';link.rel='noopener noreferrer';link.textContent='Acessar obra em nova aba';
        link.style.cssText='display:inline-block;align-self:flex-start;padding:14px 20px;background:#eee;color:#151515;border-radius:4px;text-decoration:none;';
        content.appendChild(link);status.textContent='A galeria permanecerá aberta nesta aba.';return;
      }
      if(kind!=='Audio'&&kind!=='Video'){status.textContent='Tipo de mídia não reconhecido.';return;}
      media=document.createElement(kind==='Audio'?'audio':'video');media.controls=true;media.preload='metadata';media.autoplay=false;
      media.setAttribute('aria-label',title);media.setAttribute('playsinline','');media.tabIndex=0;
      media.style.cssText=kind==='Audio'?'width:100%;margin:18px 0;':'display:block;width:100%;max-height:65vh;min-height:100px;background:#000;object-fit:contain;';
      media.addEventListener('error',function(){if(!closed)status.textContent='Não foi possível carregar a mídia. Verifique o arquivo no servidor e o formato compatível com o navegador.';});
      media.addEventListener('loadedmetadata',function(){if(!closed)status.textContent='Use os controles do player para reproduzir ou pausar.';});
      media.src=u.href;content.appendChild(media);status.textContent='Carregando a mídia…';
    }
    // Atualização de URLs sem recompilar. Se o JSON não estiver presente, usa o Inspector.
    var rendered=false;
    function finish(raw){if(rendered||closed)return;rendered=true;if(timer!==null)clearTimeout(timer);render(raw);}
    timer=setTimeout(function(){if(aborter)aborter.abort();finish(fallback);},5000);
    try {
      var opts={cache:'no-store'};if(aborter)opts.signal=aborter.signal;
      fetch(new URL('midias.json',document.baseURI).href,opts).then(function(r){if(!r.ok)throw new Error('HTTP '+r.status);return r.json();}).then(function(config){
        var map=config&&config.obras;
        finish(map&&Object.prototype.hasOwnProperty.call(map,id)&&typeof map[id]==='string'&&map[id].trim()?map[id]:fallback);
      }).catch(function(){finish(fallback);});
    } catch(e){finish(fallback);}
  }
});
