const $=id=>document.getElementById(id);
const paths={
 crown:'<path d="m3 7 4 4 5-7 5 7 4-4-2 12H5zM5 16h14M6 21h12"/><circle cx="3" cy="6" r="1"/><circle cx="12" cy="3" r="1"/><circle cx="21" cy="6" r="1"/>',
 newspaper:'<path d="M4 4h15v15H4zM19 8h2v11a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2"/><path d="M7 7h5v5H7zM14 8h3M14 11h3M7 15h10M7 17h10"/>' ,
 support:'<path d="M2 3h3l2.2 12h12l2-9H6M8 18h11"/><circle cx="9" cy="21" r="1.3"/><circle cx="18" cy="21" r="1.3"/>',
 home:'<path d="M3 10 12 3l9 7M5 9v12h14V9M9 21v-8h6v8"/>',
 mods:'<path d="m12 2 9 5v10l-9 5-9-5V7zM3 7l9 5 9-5M12 12v10M7 5l10 5"/>',
 discord:'<path d="M7 6c3-2 7-2 10 0l3 11-5 2-1-3h-4l-1 3-5-2z"/><circle cx="9" cy="12" r="1"/><circle cx="15" cy="12" r="1"/>',
 settings:'<path d="m10 2 4 0 1 3 3 1 3-1 2 4-3 2v3l2 2-2 4-3-1-3 1-1 2H9l-1-3-3-1-2 1-2-4 3-2v-3L2 8l2-4 3 1 3-1z"/><circle cx="12" cy="12" r="3"/>',
 globe:'<circle cx="12" cy="12" r="9"/><ellipse cx="12" cy="12" rx="4" ry="9"/><path d="M3 12h18M5 7h14M5 17h14"/>',
 folder:'<path d="M2 6h8l2 3h10v11H2zM2 6V4h8l2 2h8v3"/>',
 refresh:'<path d="M20 7v5h-5M4 17v-5h5M5 9a8 8 0 0 1 14-3l1 6M19 15a8 8 0 0 1-14 3l-1-6"/>',
 trash:'<path d="M3 6h18M9 6V3h6v3M6 6l1 15h10l1-15M10 10v7M14 10v7"/>',
 spark:'<path d="m12 2 3 7 7 3-7 3-3 7-3-7-7-3 7-3z"/>'
};
function icon(k){if(k==='crown')return '<img class="art-icon" src="/crown-imperial.svg" alt="">';if(k==='newspaper')return '<img class="art-icon" src="/news-scroll.svg" alt="">';return '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.55" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">'+paths[k]+'</svg>';}
function crest(id){
 const wing='<path d="M143 60Q112 48 91 38L30 11Q42 32 69 43L16 28Q37 49 78 54L27 49Q48 67 91 68L49 70Q69 82 105 79L78 87Q102 95 135 75Z" fill="url(#metal'+id+')" stroke="#b88750" stroke-width="1.3"/><path d="M40 26Q84 51 133 61M41 42Q86 61 131 66M53 58Q88 72 130 70M77 74Q100 80 128 74" fill="none" stroke="#644123" stroke-width="2"/><path d="M32 13Q65 38 111 50M19 30Q57 52 103 57M31 51Q68 66 105 67" fill="none" stroke="#f1cc87" stroke-width="1.2"/>';
 return '<svg viewBox="0 0 340 108" aria-hidden="true"><defs><linearGradient id="metal'+id+'" x2=".3" y2="1"><stop stop-color="#ffe5a1"/><stop offset=".32" stop-color="#c59653"/><stop offset=".63" stop-color="#684324"/><stop offset=".86" stop-color="#d9a966"/><stop offset="1" stop-color="#8e5835"/></linearGradient><radialGradient id="ruby'+id+'"><stop stop-color="#b93b46"/><stop offset="1" stop-color="#48151d"/></radialGradient></defs><g>'+wing+'</g><g transform="translate(340 0) scale(-1 1)">'+wing+'</g><path d="M170 4 207 21 203 65Q200 86 170 104 140 86 137 65L133 21Z" fill="#30211c" stroke="#dcaf6d" stroke-width="2.5"/><path d="M170 12 198 26 194 64Q192 80 170 94 148 80 146 64L142 26Z" fill="url(#ruby'+id+')" stroke="#ab7846" stroke-width="1.5"/><path d="m170 15 5 7-5 6-5-6z" fill="#f4c281"/><text x="170" y="64" text-anchor="middle" font-family="Georgia,serif" font-weight="bold" font-size="35" letter-spacing="-4" fill="url(#metal'+id+')" stroke="#f8d89b" stroke-width=".45">MU</text><path d="m170 73 6 6-6 8-6-8z" fill="#e2ae69"/></svg>';
}
const words={
 pt:{view:'Ver',support:'Apoie',supportTitle:'Central de apoio',supportDesc:'Precisa de ajuda? A equipe poderá atender você pelo Discord da comunidade.',home:'Início',mods:'Mods',discord:'Discord',settings:'Configurações',subtitle:'Launcher de V Rising',news:'Central do jogador',welcome:'Bem-vindo ao Mu Rising',intro:'Acesse seus mods, acompanhe novidades e prepare sua jornada.',local:'Instalação do jogo',ready:'Executável encontrado',missing:'Localize a pasta Mods para começar',news2:'Novidades',sample:'As notícias da comunidade aparecerão aqui.',play:'JOGAR',install:'INSTALAR',installing:'Instalando arquivos',installTitle:'Instalar BepInEx',installInfo:'Selecione a pasta do V Rising ou do servidor dedicado. O launcher instalará o BepInExPack V Rising nessa pasta. Arquivos existentes do pacote serão copiados para uma pasta de backup antes de serem substituídos.',continue:'Continuar',progress:'Instalação',idle:'Nenhuma instalação em andamento',modsTitle:'Gerenciar mods',modsDesc:'Selecione a pasta BepInEx/plugins para listar seus plugins.',locate:'Localizar pasta dos mods',selected:'Pasta selecionada',empty:'Nenhum mod .dll encontrado.',enable:'Ativar',disable:'Desativar',enabled:'Ativado',disabled:'Desativado',tools:'Ferramentas',uninstall:'Desinstalar todos os mods',uninstallDesc:'Remove todos os plugins e o BepInEx, guardando uma cópia de segurança.',check:'Verificar atualizações',checkDesc:'Consultar a disponibilidade de uma nova versão do launcher.',confirmTitle:'Desinstalar mods e BepInEx?',confirmText:'O BepInEx e seus plugins serão removidos da pasta do jogo e movidos para uma cópia de segurança. Feche o jogo antes de continuar.',cancel:'Cancelar',confirm:'Desinstalar',done:'Mods desinstalados. Cópia de segurança em ',update:'Atualizações',noFeed:'A fonte de atualizações ainda não foi configurada.',current:'Você já usa a versão atual.',available:'Nova versão disponível: ',discordPending:'O link da comunidade ainda será configurado.',community:'Comunidade Mu Rising',communityDesc:'Acesse o Discord da comunidade pelo link oficial.',open:'Abrir Discord',ok:'OK',need:'Localize a pasta Mods em Mods para encontrar o jogo.',error:'Não foi possível concluir a ação.'},
 en:{view:'View',support:'Support',supportTitle:'Support center',supportDesc:'Need help? The team will be available through the community Discord.',home:'Home',mods:'Mods',discord:'Discord',settings:'Settings',subtitle:'V Rising launcher',news:'Player hub',welcome:'Welcome to Mu Rising',intro:'Manage your mods, follow news and prepare for your journey.',local:'Game installation',ready:'Executable found',missing:'Locate the Mods folder to get started',news2:'News',sample:'Community news will appear here.',play:'PLAY',install:'INSTALL',installing:'Installing files',installTitle:'Install BepInEx',installInfo:'Select the V Rising game or dedicated server folder. The launcher will install BepInExPack V Rising there. Existing package files will be backed up before replacement.',continue:'Continue',progress:'Installation',idle:'No installation in progress',modsTitle:'Manage mods',modsDesc:'Select the BepInEx/plugins folder to list your plugins.',locate:'Locate mods folder',selected:'Selected folder',empty:'No .dll mods found.',enable:'Enable',disable:'Disable',enabled:'Enabled',disabled:'Disabled',tools:'Tools',uninstall:'Uninstall all mods',uninstallDesc:'Removes all plugins and BepInEx, keeping a backup.',check:'Check for updates',checkDesc:'Check whether a new launcher version is available.',confirmTitle:'Uninstall mods and BepInEx?',confirmText:'BepInEx and its plugins will be moved out of the game folder into a backup. Close the game before continuing.',cancel:'Cancel',confirm:'Uninstall',done:'Mods uninstalled. Backup at ',update:'Updates',noFeed:'The update source has not been configured yet.',current:'You are using the current version.',available:'New version available: ',discordPending:'The community link has not been configured yet.',community:'Mu Rising community',communityDesc:'Visit the community Discord using the official link.',open:'Open Discord',ok:'OK',need:'Locate the Mods folder in the Mods panel to find the game.',error:'The action could not be completed.'}
};
let installing=false;
let state={config:{language:'pt',modsDir:''},mods:[],installed:false},page='home',pending=null,toastTimer;
const t=()=>words[state.config.language]||words.pt;
function esc(v){return String(v??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));}
async function api(route,data){const r=await fetch('/api/'+route,data===undefined?{}:{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify(data)});const j=await r.json();if(!r.ok)throw Error(j.error||t().error);return j;}
async function refresh(){state=await api('state');}
function toast(s){$('toast').textContent=s;$('toast').style.display='block';clearTimeout(toastTimer);toastTimer=setTimeout(()=>$('toast').style.display='none',4500);}
function modal(title,message,action){
 $('modalTitle').textContent=title;$('modalText').textContent=message;pending=action||null;
 $('cancel').textContent=t().cancel;$('cancel').style.display=action?'':'none';$('confirm').textContent=action?(title===t().installTitle?t().continue:t().confirm):t().ok;
 $('confirm').className='action'+(action&&title===t().confirmTitle?' danger':'');$('modal').showModal();
}
$('cancel').onclick=()=>$('modal').close();
$('confirm').onclick=async()=>{const action=pending;pending=null;$('modal').close();if(action)try{await action();}catch(e){toast(e.message);}};
function card(k,title,desc,button,id){return '<div class="card"><div class="card-head"><span class="card-icon">'+icon(k)+'</span><div><h3>'+esc(title)+'</h3><p>'+esc(desc)+'</p></div></div>'+(button?'<button class="action" id="'+id+'">'+esc(button)+'</button>':'')+'</div>';}
function logo(){return '<div class="logo"><img class="server-logo" src="/mu-logo.png" alt="Mu Rising"></div><div class="divider">◆</div>';}
function render(){
 const w=t();document.body.classList.toggle('mods-page',page==='mods');document.body.classList.toggle('settings-page',page==='settings');document.documentElement.lang=state.config.language==='en'?'en':'pt-BR';$('language').value=state.config.language;
 $('nav').innerHTML=['home','mods','discord','settings','support'].map(k=>'<button class="navbtn '+(page===k?'active':'')+'" data-page="'+k+'" '+(page===k?'aria-current="page"':'')+'>'+icon(k)+'<span>'+w[k]+'</span></button>').join('');
 $('nav').querySelectorAll('button').forEach(b=>b.onclick=()=>{if(b.dataset.page==='support'){window.open('https://discord.com/channels/1535852880278331463/1535852881662709926','_blank','noopener,noreferrer');return;}if(b.dataset.page==='discord'){window.open('https://dsc.gg/mu-rising','_blank','noopener,noreferrer');return;}page=b.dataset.page;render();});
 const p=$('panel');
 if(page==='home'){
  p.innerHTML=logo()+'<h2 class="section-label">'+w.news+'</h2>'+card('crown',w.welcome,w.intro)+card('newspaper',w.news2,w.sample,w.view,'viewNews')+'<div class="status"><i class="'+(state.installed?'ready':'')+'"></i><span>'+ (state.installed?w.ready:w.missing)+'</span></div>';
  $('viewNews').onclick=()=>window.open('https://discord.com/channels/1535852880278331463/1545227066436223046','_blank','noopener,noreferrer');
 }else if(page==='mods'){
  renderMods(p,w);
 }else if(page==='settings'){
  p.innerHTML='<div class="mods-heading"><div><h2 class="page-title">'+w.settings+'</h2><p class="description">'+w.tools+'</p></div></div>'+
   '<div class="settings-list">'+[['trash',w.uninstall,w.uninstallDesc,'uninstall'],['refresh',w.check,w.checkDesc,'check']].map(([k,title,desc,id])=>
    '<div class="settings-row"><span class="card-icon">'+icon(k)+'</span><div class="setting-info"><h3>'+esc(title)+'</h3><p>'+esc(desc)+'</p></div><button class="action" id="'+id+'">'+esc(title)+'</button></div>').join('')+'</div>';
  $('uninstall').onclick=()=>{
   modal(w.confirmTitle,w.confirmText,async()=>{const r=await api('uninstall',{});await refresh();render();toast(w.done+r.backup);});
  };
  $('check').onclick=async()=>{try{const r=await api('check',{});if(r.status==='available')showUpdate(r);else modal(w.update,r.status==='unconfigured'?w.noFeed:w.current);}catch(e){toast(e.message);}};
 }else{
  p.innerHTML=logo()+'<div class="page-kicker">'+(page==='support'?w.support:w.discord)+'</div><h2 class="page-title">'+(page==='support'?w.supportTitle:w.community)+'</h2>'+card(page==='support'?'support':'discord',page==='support'?w.supportTitle:w.discord,page==='support'?w.supportDesc:w.communityDesc,w.open,'openDiscord');
  $('openDiscord').onclick=()=>{if(!state.discord){modal(w.discord,w.discordPending);return;}window.open(state.discord,'_blank','noopener,noreferrer');};
 }
 renderLaunch();
}

let category='all';
const categories=['all','camera','network','hud','community','other'];
function categoryName(k){
 const pt={all:'Todos',camera:'Câmera',network:'Network',hud:'HUD',community:'Comunidade',other:'Utilitários'};
 const en={all:'All',camera:'Camera',network:'Network',hud:'HUD',community:'Community',other:'Utilities'};
 return (state.config.language==='en'?en:pt)[k];
}
function modCategory(name){
 const saved=localStorage.getItem('mod-category:'+name);
 if(categories.slice(1).includes(saved))return saved;
 const n=name.toLowerCase();
 if(n==='retrocamera.dll')return 'camera';
 if(n==='murisingautocontinue.dll')return 'other';
 return /community|comunidade/.test(n)?'community':/camera|camtool|zoom/.test(n)?'camera':/network|netcode|packet/.test(n)?'network':/hud|interface|ui/.test(n)?'hud':'other';
}
function renderMods(p,w){
 const en=state.config.language==='en';
 const labels=en?{empty:'No mods in this category yet.',uninstall:'Uninstall',category:'Category',confirm:'Remove this mod?',backup:'The plugin will be moved to a backup folder.',locate:'Locate plugins folder'}:{empty:'Nenhum mod nesta categoria por enquanto.',uninstall:'Desinstalar',category:'Categoria',confirm:'Desinstalar este mod?',backup:'O plugin será movido para uma pasta de backup.',locate:'Localizar pasta de plugins'};
 const catalog=[{name:'RetroCamera.dll',category:'camera'},{name:'murisingautocontinue.dll',category:'other'}];
 const available=catalog.filter(m=>(category==='all'||category===m.category)&&!state.mods.some(x=>x.name.toLowerCase()===m.name.toLowerCase()));
 const entries=state.mods.map((m,i)=>({...m,i,category:modCategory(m.name)})).filter(m=>category==='all'||m.category===category);
 p.innerHTML='<div class="mods-heading"><div><h2 class="page-title">'+w.modsTitle+'</h2><p class="description">'+w.modsDesc+'</p></div><button class="action" id="folder">'+labels.locate+'</button></div>'+
 '<div class="category-tabs">'+categories.map(k=>'<button class="category-tab '+(k===category?'selected-tab':'')+'" data-category="'+k+'">'+categoryName(k)+'</button>').join('')+'</div>'+
 (category==='network'?loaderCard(en):'')+available.map(m=>'<div class="loader-row"><div class="plugin-info"><h3>'+esc(m.name)+'</h3><span class="plugin-state">'+categoryName(m.category)+'</span></div><button class="action" data-community-install="'+esc(m.name)+'">'+(en?'Install':'Instalar')+'</button></div>').join('')+'<div class="mod-list">'+(entries.length?entries.map(m=>'<div class="plugin-row"><div class="plugin-info"><h3>'+esc(m.name)+'</h3>'+(m.native?'<span class="native-badge">'+(en?'Mu Rising native':'Nativo Mu Rising')+'</span>':'')+'<span class="plugin-state '+(m.enabled?'on':'')+'">'+(m.enabled?w.enabled:w.disabled)+'</span></div>'+
 '<label class="plugin-category">'+labels.category+' <select data-classify="'+m.i+'">'+categories.slice(1).map(k=>'<option value="'+k+'" '+(m.category===k?'selected':'')+'>'+categoryName(k)+'</option>').join('')+'</select></label>'+
 '<div class="plugin-actions"><button class="action" data-mod="'+m.i+'">'+(m.enabled?w.disable:w.enable)+'</button><button class="action remove" data-remove="'+m.i+'">'+labels.uninstall+'</button></div></div>').join(''):(available.length||category==='network'?'':'<div class="empty-mods">'+labels.empty+'</div>'))+'</div>';
 if(category==='network'){
  $('loaderAction').onclick=()=>{
   if(state.loaderInstalled){
    modal(en?'Uninstall BepInEx?':'Desinstalar BepInEx?',en?'BepInEx and all its plugins will be moved to a backup. Close the game first.':'O BepInEx e todos os seus plugins serão movidos para backup. Feche o jogo antes de continuar.',async()=>{
     await api('uninstall',{});await refresh();render();
    });
   }else{
    (async()=>{const button=$('loaderAction');button.disabled=true;try{await api('install',{});await refresh();render();}catch(e){toast(e.message);}finally{button.disabled=false;}})();
   }
  };
 }
 p.querySelectorAll('[data-community-install]').forEach(b=>b.onclick=async()=>{try{await api('community-install',{name:b.dataset.communityInstall});await refresh();render();}catch(e){toast(e.message);}});
 $('folder').onclick=async()=>{try{await api('folder',{});await refresh();render();}catch(e){toast(e.message);}};
 p.querySelectorAll('[data-category]').forEach(b=>b.onclick=()=>{category=b.dataset.category;renderMods(p,w);});
 p.querySelectorAll('[data-classify]').forEach(b=>b.onchange=()=>{localStorage.setItem('mod-category:'+state.mods[+b.dataset.classify].name,b.value);renderMods(p,w);});
 p.querySelectorAll('[data-mod]').forEach(b=>b.onclick=async()=>{try{await api('mod',{name:state.mods[+b.dataset.mod].name});await refresh();render();}catch(e){toast(e.message);}});
 p.querySelectorAll('[data-remove]').forEach(b=>b.onclick=()=>{const name=state.mods[+b.dataset.remove].name;modal(labels.confirm,name+' — '+labels.backup,async()=>{await api('remove-mod',{name});await refresh();render();});});
}

function loaderCard(en){
 const installed=!!state.loaderInstalled;
 return '<div class="loader-row"><div class="plugin-info"><h3>BepInEx</h3><span class="plugin-state '+(installed?'on':'')+'">'+(installed?(en?'Installed':'Instalado'):(en?'Not installed':'Não instalado'))+'</span></div><button class="action '+(installed?'remove':'')+'" id="loaderAction">'+(installed?(en?'Uninstall':'Desinstalar'):(en?'Install':'Instalar'))+'</button></div>';
}
function iconText(k,label){return label;}
$('globe').innerHTML=icon('globe');
$('language').onchange=async e=>{try{await api('language',{language:e.target.value});await refresh();render();}catch(err){toast(err.message);}};

function renderLaunch(){
 const w=t(),j=state.job||{},running=j.state==='running';
 $('playText').textContent=state.installed?w.play:w.install;
 $('playIcon').textContent=state.installed?'▶':'↓';
 $('play').disabled=installing||running;
 $('progressLabel').textContent=w.progress+' · '+(running?w.installing:w.idle);
 const percent=running?(j.percent||0):(j.state==='complete'?100:0);
 $('progressValue').textContent=percent+'%';$('bar').style.width=percent+'%';
}
$('play').onclick=async()=>{
 if(state.installed){try{await api('play',{});toast(t().ready);}catch(e){toast(e.message);}return;}
 installing=true;renderLaunch();
 try{await api('install',{});await refresh();render();}
 catch(e){toast(e.message);}
 finally{installing=false;renderLaunch();}
};
setInterval(async()=>{try{const s=await api('state');state.job=s.job;state.installed=s.installed;renderLaunch();}catch{}},800);


function updateWords(){
 return state.config.language==='en'?
 {kicker:'Mu Rising updater',title:'Update available',from:'Current version',to:'New version',later:'Later',accept:'Update now',working:'Updating…',ready:'Restarting launcher…',error:'Update failed'}:
 {kicker:'Atualizador Mu Rising',title:'Atualização disponível',from:'Versão atual',to:'Nova versão',later:'Mais tarde',accept:'Atualizar agora',working:'Atualizando…',ready:'Reiniciando launcher…',error:'Falha na atualização'};
}
function showUpdate(info){
 const w=updateWords(),d=$('updateModal');
 if(d.open)return;
 $('updateKicker').textContent=w.kicker;$('updateTitle').textContent=w.title;
 $('updateDetails').textContent=w.to+' · '+info.version;
 $('updateNotes').textContent=info.notes||'';$('updateNotes').hidden=!info.notes;
 $('laterUpdate').textContent=w.later;$('acceptUpdate').textContent=w.accept;
 $('laterUpdate').disabled=false;$('acceptUpdate').disabled=false;
 $('updateProgress').hidden=true;$('updateBar').style.width='0%';$('updatePercent').textContent='0%';
 $('laterUpdate').onclick=()=>d.close();
 $('acceptUpdate').onclick=async()=>{
  $('laterUpdate').disabled=true;$('acceptUpdate').disabled=true;$('acceptUpdate').textContent=w.working;$('updateProgress').hidden=false;
  const poll=setInterval(async()=>{try{const j=await api('update-status');$('updateBar').style.width=j.percent+'%';$('updatePercent').textContent=j.percent+'%';}catch{}},400);
  try{await api('update',{});$('acceptUpdate').textContent=w.ready;}
  catch(e){toast(w.error+': '+e.message);$('laterUpdate').disabled=false;$('acceptUpdate').disabled=false;$('acceptUpdate').textContent=w.accept;}
  finally{clearInterval(poll);}
 };
 d.showModal();
}
async function checkOnStartup(){
 try{const r=await api('check',{});if(r.status==='available')showUpdate(r);}catch{}
}

refresh().then(()=>{render();if(state.nativeError)toast(state.nativeError);checkOnStartup();}).catch(e=>toast(e.message));
