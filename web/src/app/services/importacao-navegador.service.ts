import { Injectable } from '@angular/core';

/** Sites de onde o botão do navegador pode enviar anúncios. */
const ORIGENS_PERMITIDAS = /^https:\/\/([a-z0-9-]+\.)*(zapimoveis|vivareal|olx)\.com\.br$/;

/** Página do painel que recebe os anúncios. */
export const ROTA_IMPORTACAO = '/painel/importar-navegador';

/**
 * Botão de favorito ("bookmarklet") que lê os anúncios da página da imobiliária
 * na ZAP Imóveis / Viva Real / OLX e envia para o painel.
 *
 * Por que no navegador: esses sites bloqueiam a leitura automática feita por servidores.
 * O botão usa a própria página que o usuário abriu, como se ele fosse passando as páginas,
 * com uma pausa entre elas. Ele lê só os dados estruturados públicos (schema.org) da página.
 */
@Injectable({ providedIn: 'root' })
export class ImportacaoNavegadorService {
  origemPermitida(origem: string): boolean {
    return ORIGENS_PERMITIDAS.test(origem);
  }

  /** Código do favorito, já apontando para este painel. */
  bookmarklet(painel: string = window.location.origin): string {
    const codigo = String.raw`(async()=>{try{
const P=${JSON.stringify(painel)},H=location.hostname;
if(!/(^|\.)(zapimoveis|vivareal|olx)\.com\.br$/.test(H)){alert('Abra a página da imobiliária na ZAP Imóveis, Viva Real ou OLX e clique de novo.');return}
let pronto=false;addEventListener('message',e=>{if(e.origin===P&&e.data&&e.data.tipo==='wa-pronto')pronto=true});
const w=open(P+'${ROTA_IMPORTACAO}','wa_importar');if(!w){alert('Permita pop-ups deste site para enviar ao painel.');return}
const olx=/olx\.com\.br$/.test(H),dorme=t=>new Promise(r=>setTimeout(r,t)),vistos=new Set(),paginas=[];let completa=true;
const pegar=d=>[...d.querySelectorAll('script[type="application/ld+json"],script#__NEXT_DATA__')].map(s=>s.textContent).filter(Boolean);
const chaves=new Set();
for(const t of olx?[null]:['venda','aluguel']){for(let p=1;p<=40;p++){
const u=new URL(location.href);if(t)u.searchParams.set('transacao',t);const k=olx?'o':'pagina';p>1?u.searchParams.set(k,p):u.searchParams.delete(k);
let d;try{const r=await fetch(u,{credentials:'include'});if(!r.ok)throw 0;d=new DOMParser().parseFromString(await r.text(),'text/html')}catch(e){completa=false;break}
const j=pegar(d),ids=new Set([...j.join(' ').matchAll(/"(?:@id|listId)"\s*:\s*"?(\d{5,})/g)].map(m=>m[1])),chave=[...ids].sort().join();
if(!ids.size||chaves.has(chave))break;chaves.add(chave);ids.forEach(i=>vistos.add(i));paginas.push({transacao:t,jsons:j});
if(pronto)w.postMessage({tipo:'wa-progresso',paginas:paginas.length,anuncios:vistos.size},P);if(p===40)completa=false;await dorme(1000)}}
for(let i=0;i<60&&!pronto;i++)await dorme(500);
w.postMessage({tipo:'wa-dados',origem:location.href,completa,paginas},P);
}catch(e){alert('Não foi possível enviar os anúncios ao painel: '+(e&&e.message||e))}})()`;
    return 'javascript:' + encodeURIComponent(codigo.replace(/\n/g, ''));
  }
}
