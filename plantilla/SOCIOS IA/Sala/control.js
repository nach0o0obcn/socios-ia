// Se ejecuta dentro del móvil. Solo se envían las fuentes que el usuario revisa.
const catalog={
  github:{title:'GitHub',caption:'Repositorio público',who:'ana',icon:'M8 6 2 12l6 6m8-12 6 6-6 6M14 4l-4 16',
    description:'Consulta la descripción, la rama principal, el último envío y el número de incidencias y solicitudes abiertas.'},
  drive:{title:'Google Drive',caption:'Archivos recientes',who:'klaus',icon:'M9 3h6l7 13-3 5H5l-3-5L9 3Zm0 0 10 18M15 3 5 21m-3-5h20',
    description:'Autoriza el acceso de lectura a los metadatos de Drive. La vista previa muestra los nombres y fechas de los diez últimos archivos modificados.'},
  web:{title:'Web o API',caption:'Página pública o JSON',who:'lena',icon:'M2 12a10 10 0 1 0 20 0 10 10 0 1 0-20 0M2 12h20M12 2c-6 4-6 16 0 20 6-4 6-16 0-20',
    description:'Lee un extracto de una página pública o API de texto. Usa una dirección HTTPS final, sin claves, parámetros ni redirecciones.'}
};
const boxControl=$('control'), sheet=$('controlBody');
let prefs, pageControl='links', activeKey='', fromPrompt=false, refreshTimer, planTimer, planSeq=0, panelSeq=0;
async function controlRequest(op,body={}){
  const r=await api('control',{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify({op,...body})});
  const data=await r.json();
  if(!r.ok)throw Error(data.error||'No se pudo completar la operación.');
  return data;
}
function note(msg='',ok=false){
  $('notice').textContent=msg;
  $('notice').className=ok?'ok':'';
}
function closePanel(){
  panelSeq++; clearTimeout(refreshTimer);boxControl.hidden=true;sheet.replaceChildren();note();
  document.querySelectorAll('.screen > .view').forEach(v=>v.inert=false);
  schedulePlan();
}
function schedulePlan(){
  clearTimeout(planTimer);const seq=++planSeq;
  if(!current)return;
  const st=state[current.id],source=st.source;
  st.plan=null;
  $('linkSource').textContent=source?catalog[source.key].title+' ×':'＋ Fuente';
  $('routeError').textContent='';
  const text=input.value.trim();
  if(!text && !pending.length){
    st.plan=null;$('brain').textContent='IA automática';return;
  }
  $('brain').textContent='Eligiendo IA…';
  planTimer=setTimeout(async()=>{
    try {
      const plan=await controlRequest('plan',{c:current.id,texto:text,adjuntos:pending.map(()=>1),source:source?.ticket||''});
      if(seq!==planSeq)return;
      st.plan=plan;$('brain').textContent='Auto · '+plan.label;$('brain').title=plan.why;
    } catch { if(seq===planSeq)$('brain').textContent='Revisar IA'; }
  },320);
}
function connectIcon(key){
  return `<span class="ci ${key}"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round"><path d="${catalog[key].icon}"/></svg></span>`;
}
async function panel(view='links',key='',request=false,refresh=false){
  clearTimeout(refreshTimer);
  const seq=++panelSeq;
  pageControl=view;activeKey=key;fromPrompt=request;
  boxControl.hidden=false;note();
  document.querySelectorAll('.screen > .view').forEach(v=>v.inert=true);
  $('tabLinks').setAttribute('aria-pressed',view==='links');
  $('tabIA').setAttribute('aria-pressed',view==='ia');
  sheet.innerHTML='<p>Comprobando las conexiones…</p>';
  try {
    const response=await controlRequest(refresh?'refresh':'status');
    if(seq!==panelSeq)return;
    prefs=response;drawPanel();
  } catch(e) {if(seq===panelSeq)sheet.textContent=e.message;}
}
function drawPanel(){
  sheet.scrollTop=0;note();
  if(pageControl==='ia')drawEngines();
  else if(activeKey)drawLink(activeKey);
  else {
    sheet.innerHTML=`<h2>${current?'Añadir una fuente':'Tus aplicaciones'}</h2>
      <p>${current?'Elige qué quieres consultar para '+esc(current.nombre)+'. Podrás revisar los datos antes de enviarlos.':'Conecta un servicio y elige qué conversación puede consultarlo.'}</p>
      <div class="catalog">${Object.entries(catalog).map(([k,item])=>{
        const link=prefs.links[k];
        return `<button data-key="${k}">${connectIcon(k)}<span><b>${item.title}</b><small>${esc(link?byId(link.chat)?.nombre||link.chat:item.caption)}</small></span><i class="${link?'live':''}">${link?'Activado':'Conectar'}</i></button>`;
      }).join('')}</div>
      <div class="security"><b>Solo lectura</b><p>Los permisos son independientes para cada chat. Puedes cambiar el destinatario o desconectar una fuente en cualquier momento.</p></div>`;
    sheet.querySelectorAll('[data-key]').forEach(el=>el.onclick=()=>{activeKey=el.dataset.key;drawPanel();});
  }
}
function drawEngines(){
  const status=(name,ready,desc)=>`<div class="provider"><b>${name}</b><small class="${ready?'live':''}">${ready?'Disponible':'Sin sesión'}</small><p>${desc}</p></div>`;
  sheet.innerHTML=`<h2>Selección automática</h2>
    <p>Socios elige según la tarea. Antes de enviar verás el modelo propuesto en el chat.</p>
    <label>Prioridad<select id="priority"><option value="equilibrado">Equilibrado</option><option value="ahorro">Ahorro</option><option value="calidad">Calidad</option></select></label>
    <p id="priorityHint"></p>
    <div class="providers">
      ${status('Claude',prefs.claude,'Haiku para tareas breves, Sonnet para la oficina y Opus para análisis complejos en Calidad.')}
      ${status('Codex',prefs.codexReady,'Preguntas de programación en un chat individual. Solo recibe el mensaje actual.')}
      <label class="opt"><input type="checkbox" id="allowCode" ${prefs.codex?'checked':''}>Permitir el envío automático a Codex con mi cuenta de ChatGPT</label>
      ${status('Ollama',!!prefs.localModel,prefs.localModel?esc(prefs.localModel):'Sin modelo en el puerto local 11434.').replace('Sin sesión','No detectado')}
      <label class="opt"><input type="checkbox" id="allowLocal" ${prefs.local?'checked':''}>Permitir consultas de texto con Ollama</label>
    </div>
    <button class="main" id="saveAI">Guardar preferencias</button>
    <p>El uso consume la cuota de tu cuenta. No se repiten solicitudes en otro proveedor si ocurre un error.</p>`;
  const priority=$('priority');priority.value=prefs.priority;
  priority.onchange=()=>$('priorityHint').textContent=({equilibrado:'Combina rapidez y profundidad.',ahorro:'Prioriza modelos ligeros para consultas sencillas.',calidad:'Permite Opus para análisis complejos. Puede consumir más cuota.'})[priority.value];
  priority.onchange();
  action('saveAI',async()=>{
    prefs=await controlRequest('preferences',{priority:priority.value,codex:$('allowCode').checked,local:$('allowLocal').checked});
    note('Preferencias guardadas para esta oficina.',true);schedulePlan();
  });
}
function action(id,fn){
  const button=$(id);
  if(!button)return;
  button.onclick=async()=>{
    button.disabled=true;const original=button.textContent;
    button.textContent='Un momento…';note();
    try {await fn();}catch(e){if(button.isConnected)note(e.message);}
    finally{button.disabled=false;button.textContent=original;}
  };
}
function drawLink(key){
  const item=catalog[key],link=prefs.links[key],selected=current?.id||link?.chat||item.who;
  const blocked=current && link && current.id!==link.chat;
  const setup=key==='drive'?`<p>Necesitas un cliente OAuth de escritorio con Drive API habilitada. Selecciona su archivo JSON y autoriza en Google.</p>
      <input type="file" id="oauthFile" accept=".json,application/json" aria-label="Cliente OAuth de escritorio">`:
    `<label>${key==='github'?'Repositorio':'Dirección pública'}<input id="target" autocomplete="off" maxlength="550" placeholder="${key==='github'?'usuario/repositorio':'https://ejemplo.com'}"></label>`;
  sheet.innerHTML=`<button class="return" id="allLinks">‹ Todas las conexiones</button>
    <div class="linkTitle">${connectIcon(key)}<h2>${item.title}</h2></div>
    ${fromPrompt?'<div class="request">'+esc(current.nombre)+' solicita una consulta de lectura.</div>':''}
    <p>${item.description}</p>
    ${link?'<div class="address">'+esc(link.target)+'</div>':setup}
    <label>Conversación autorizada<select id="who">${contacts.map(c=>`<option value="${esc(c.id)}">${esc(c.nombre)}</option>`).join('')}</select></label>
    ${link?`<p class="live">Asignada a ${esc(byId(link.chat)?.nombre||link.chat)}</p>
      <button class="main" id="readLink" ${blocked?'hidden':''}>Consultar ahora</button>
      <button class="main" id="grantLink" ${blocked?'':'hidden'}>Cambiar permiso</button>
      <div id="preview"></div>
      <button class="danger" id="disconnect">Desconectar</button>`:
      `<button class="main" id="connectNow">${key==='drive'?'Autorizar en Google':'Probar y conectar'}</button>`}
    ${fromPrompt?'<button class="secondary" id="skipSource">Volver sin añadir la fuente</button>':''}`;
  if(byId(selected))$('who').value=selected;
  $('allLinks').onclick=()=>{activeKey='';fromPrompt=false;drawPanel();};
  if(fromPrompt)$('skipSource').onclick=()=>{state[current.id].skip=input.value;closePanel();};
  if(link)$('who').onchange=()=>{
    $('grantLink').hidden=$('who').value===link.chat;
    $('readLink').hidden=blocked||!$('grantLink').hidden;
    $('preview').replaceChildren();
  };
  action('connectNow',async()=>{
    const args={key,c:$('who').value};
    if(key==='drive'){
      const file=$('oauthFile').files[0];
      if(!file || file.size>32768)throw Error('Selecciona el archivo JSON de Google.');
      let client;
      try{client=JSON.parse(await file.text()).installed;}catch{}
      if(!client?.client_id||!client.client_secret)throw Error('Debe ser un cliente OAuth para escritorio.');
      args.client=client.client_id;args.secret=client.client_secret;
    }else args.target=$('target').value;
    const updated=await controlRequest('connect',args);
    if(activeKey!==key||boxControl.hidden)return;
    prefs=updated;
    if(key==='drive'){
      note('Completa la autorización en el navegador.',true);pollGoogle(panelSeq);
    }else{drawPanel();note('Conexión comprobada.',true);}
  });
  action('grantLink',async()=>{
    if(!confirm('El chat anterior perderá el permiso para esta fuente. ¿Cambiarlo?'))return;
    prefs=await controlRequest('grant',{key,c:$('who').value});
    clearSource(key);drawPanel();note('Permiso actualizado.',true);
  });
  action('disconnect',async()=>{
    if(!confirm('¿Quitar esta conexión de la oficina?'+(key==='drive'?' Puedes revocar el permiso también en tu cuenta de Google.':'')))return;
    prefs=await controlRequest('remove',{key});
    clearSource(key);activeKey='';fromPrompt=false;drawPanel();note('Conexión eliminada.',true);
  });
  action('readLink',async()=>{
    const c=current?.id||'';
    const result=await controlRequest('read',{key,c});
    if(activeKey!==key||boxControl.hidden||c!==(current?.id||''))return;
    $('preview').innerHTML='<b>Vista previa</b><pre></pre>'+(c?'<p>Al enviar el mensaje, Claude recibirá este extracto para una única consulta sin herramientas. Caduca en cinco minutos.</p><button id="include" class="main">Añadir al mensaje</button>':'<p>Abre el chat autorizado y pulsa «Fuente» para usar estos datos.</p>');
    $('preview').querySelector('pre').textContent=result.content;
    $('preview').scrollIntoView({block:'nearest'});
    if(c)$('include').onclick=()=>{
      if(current?.id!==c)return;
      state[c].source={key,ticket:result.ticket};closePanel();input.focus();
    };
  });
}
function clearSource(key){for(const st of Object.values(state))if(st.source?.key===key)st.source=null;}
function pollGoogle(seq){
  refreshTimer=setTimeout(async()=>{
    if(seq!==panelSeq||activeKey!=='drive')return;
    try{
      const data=await controlRequest('status');
      if(seq!==panelSeq||activeKey!=='drive')return;
      prefs=data;
      if(prefs.drivePending)pollGoogle(seq);
      else if(prefs.links.drive){drawPanel();note('Google Drive conectado.',true);}
      else note('Autorización cancelada o caducada.');
    } catch(e){note(e.message);}
  },3000);
}
function suggestSource(text){
  if(text===state[current.id].skip || /^\/junta/i.test(text))return false;
  const key=/\bgithub\b/i.test(text)?'github':/\bdrive\b/i.test(text)?'drive':/\b(mi web|nuestra web|web conectada)\b/i.test(text)?'web':'';
  if(!key)return false;
  panel('links',key,true);return true;
}
$('closeControl').onclick=closePanel;
$('settings').onclick=$('setupControl').onclick=$('tabLinks').onclick=()=>panel();
$('brain').onclick=$('tabIA').onclick=()=>panel('ia');
$('refreshControl').onclick=()=>panel(pageControl,activeKey,fromPrompt,true);
$('linkSource').onclick=()=>{
  const st=state[current.id];
  if(st.source){st.source=null;schedulePlan();}
  else panel();
};
document.addEventListener('keydown',e=>{if(e.key==='Escape'&&!boxControl.hidden)closePanel();});
