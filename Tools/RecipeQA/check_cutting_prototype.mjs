// Exercise the authored prototype without a browser or external dependencies.
// Checks the visible input contract: no cut before contact, one cut per stroke,
// complete cutting passes, and prepared food staying in its own bowl.
import fs from 'node:fs';
import vm from 'node:vm';
import assert from 'node:assert/strict';
const source=fs.readFileSync('Docs/RecipeQuality/prototypes/vegetable-cutting.html','utf8');
const code=source.match(/<script>([\s\S]*?)<\/script>/)[1];
const out='Logs/RecipeLab/CuttingPrototype';fs.mkdirSync(out,{recursive:true});
const pixels=new Uint8Array(320*180*3);
const context={fillStyle:'#000000',fillRect(x,y,w,h){
  const rgb=this.fillStyle.match(/[\da-f]{2}/gi).map(v=>parseInt(v,16));
  for(let yy=Math.max(0,Math.round(y));yy<Math.min(180,Math.round(y+h));yy++)
    for(let xx=Math.max(0,Math.round(x));xx<Math.min(320,Math.round(x+w));xx++)pixels.set(rgb,(yy*320+xx)*3);
}};
const element=()=>({style:{},children:[],textContent:'',disabled:false,attrs:{},setAttribute(k,v){this.attrs[k]=v;},replaceChildren(...xs){this.children=xs;},onclick:null});
const els=Object.fromEntries(['canvas','.canvas-wrap','.stage','.instruction','.detail','.position','.one','.slow','.next','.ingredients','.steps'].map(k=>[k,element()]));
els.canvas.getContext=()=>context;els['.canvas-wrap'].clientWidth=736;
let now=0,raf;
const sandbox={document:{getElementById:()=>({querySelector:s=>els[s]}),createElement:element},window:{},
  performance:{now:()=>now},requestAnimationFrame:f=>raf=f,ResizeObserver:class{constructor(f){this.f=f;}observe(){this.f();}}};
vm.runInNewContext(code,sandbox,{timeout:10000});
const press=e=>{assert.equal(e.disabled,false);e.onclick();};
const pick=(group,text)=>{const e=els[group].children.find(e=>e.textContent===text);assert.ok(e,text);press(e);};
const frame=delta=>{now+=delta;raf(now);};
const save=name=>fs.writeFileSync(`${out}/${name}.ppm`,Buffer.concat([Buffer.from('P6\n320 180\n255\n'),pixels]));
const stroke=()=>{press(els['.one']);frame(500);frame(100);frame(300);};
const reports=[];
for(const [vegetable,phase,total] of [['양파 ½개','길게 칼집',10],['양파 ½개','가로 썰기',18],['애호박 ⅓개','넓적하게',4],['애호박 ⅓개','막대',5],['애호박 ⅓개','작은 네모',10],['청양고추 1개','송송',24]]){
  pick('.ingredients',vegetable);pick('.steps',phase);save(`${vegetable.startsWith('양파')?'onion':vegetable.startsWith('애호박')?'zucchini':'chili'}_${total}_before`);
  press(els['.one']);frame(500);assert.equal(els['.position'].textContent,`0 / ${total}회`,'cut must wait for blade contact');
  frame(100);assert.equal(els['.position'].textContent,`1 / ${total}회`,'contact commits the visible cut count');assert.equal(els['.one'].disabled,true,'the next stroke stays blocked during retraction');
  frame(300);assert.equal(els['.position'].textContent,`1 / ${total}회`,'one completed stroke produces one cut');
  for(let i=1;i<total;i++)stroke();
  assert.equal(els['.position'].textContent,`${total} / ${total}회`);assert.equal(els['.one'].disabled,true,'no extra cuts after this pass');
  save(`${vegetable.startsWith('양파')?'onion':vegetable.startsWith('애호박')?'zucchini':'chili'}_${total}_after`);
  reports.push(`PASS ${vegetable} ${phase}: ${total} strokes; contact precedes separation`);
}
for(const name of ['양파 ½개','애호박 ⅓개','청양고추 1개']){pick('.ingredients',name);pick('.steps','그릇');stroke();}
pick('.ingredients','양파 ½개');assert.equal(els['.position'].textContent,'1 / 1회','completed preparation survives ingredient changes');save('three_prepared_bowls');
reports.push('PASS prepared bowls persist across ingredient switches');
assert.equal(els.canvas.style.width,'640px','736px host uses integer 2x pixel scaling');
// Narrow browser layout is checked separately against the real DOM.
const report=reports.join('\n')+'\n';fs.writeFileSync(`${out}/Report.txt`,report);console.log(report);
