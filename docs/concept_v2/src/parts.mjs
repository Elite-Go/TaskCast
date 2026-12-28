// 게임에 들어가는 그림을 이름(ID)별 PNG로 굽는다. 이 폴더의 사본 옆에 engine과 galmuri를 둔 뒤(PLAN.md 참고):
//   node parts.mjs out check   낚시터. strip.mjs를 부품으로 나누고, 다시 합쳐 시안과 같은지 확인한다
//   node fishparts.mjs out     물고기 12종
//   node sfx.mjs <소리 폴더>    효과음
//   node uiparts.mjs out       소품, 아이콘, 팝업 틀, 단추, 고리
//   node <pixelcore>/scripts/preview.mjs tankview.js --out tv.png && node frame.mjs tv.png out
// galmuri는 글자를 그릴 때만 쓰이므로 여기서는 빈 BDF로 대신해도 된다.
import fs from 'node:fs';import {strip,rim,W,H} from './strip.mjs';import {Cv} from './cv.mjs';
import {hour,HOURS} from './strip.mjs';
export const OUT=process.argv[2]??'out';fs.mkdirSync(OUT,{recursive:true});
const at=(c,x,y)=>x>=0&&y>=0&&x<c.w&&y<c.h&&c.d[(y*c.w+x)*4+3]>0;
const put=(d,s,x,y)=>{const i=(y*W+x)*4;d.d.set(s.d.subarray(i,i+4),i)};
const over=(d,s)=>{for(let y=0;y<H;y++)for(let x=0;x<W;x++)if(at(s,x,y))put(d,s,x,y);return d};
const keep=(s,f)=>{const c=new Cv(W,H);for(let y=0;y<H;y++)for(let x=0;x<W;x++)if(at(s,x,y)&&f(x,y))put(c,s,x,y);return c};
export const crop=(s,x,y,w,h)=>{const c=new Cv(w,h);for(let j=0;j<h;j++)for(let i=0;i<w;i++)if(at(s,x+i,y+j)){const q=((y+j)*s.w+x+i)*4;c.d.set(s.d.subarray(q,q+4),(j*w+i)*4)}return c};
export const bounds=(...cs)=>{let a=1e9,b=1e9,p=-1,q=-1;for(const c of cs)for(let y=0;y<c.h;y++)for(let x=0;x<c.w;x++)if(at(c,x,y)){a=Math.min(a,x);b=Math.min(b,y);p=Math.max(p,x);q=Math.max(q,y)}return[a,b,p-a+1,q-b+1]};
const RIM=0x33233a;
/** 합친 그림의 바깥에만 두르는 자두색 선을, 맞닿은 부품에게 나눠 준다. 그래야 이음새에 선이 생기지 않는다. */
const edge=(parts,all)=>{for(let y=0;y<H;y++)for(let x=0;x<W;x++)if(!at(all,x,y)){const k=Object.keys(parts).reverse().find(k=>[[1,0],[-1,0],[0,1],[0,-1]].some(([a,b])=>at(parts[k].src,x+a,y+b)));if(k)parts[k].c.px(x,y,RIM)}};
const L=c=>({src:c,c:over(new Cv(W,H),c)}),one=(k,o={})=>strip({noFish:1,tank:[],...o,only:k});
const G=one('ground'),pond=over(keep(G,x=>x>195),one('pond'));
// 아래부터 그리는 순서. sign_*과 왼쪽 것은 수조를 접으면 사라진다.
export const S={ground_left:L(keep(G,x=>x<158)),ground_right:L(keep(G,x=>x>157&&x<196)),pond:L(pond),dock:L(one('dock')),crate:L(one('crate')),lantern:L(one('lantern')),reeds:L(one('reeds')),tank_stand:L(one('stand')),tank:L(one('tank')),sign_post:L(one('post'))};
for(const[k,id]of[['fish','sign_fish'],['tank','sign_tank'],['book','sign_dex'],['shop','sign_shop']])S[id]=L(one(k==='tank'?'sign_tank':k));
// 물결: 수면과 물풀이 한 바퀴 도는 것을 FRAMES장으로 나눈다. 0번은 pond, tank 그대로다
const FRAMES=6,waves={pond:[],tank:[]};
const all=Object.values(S).reduce((d,p)=>over(d,p.src),new Cv(W,H));edge(S,all);
export const RODS=[null,[0xe98a72,0xa8424c,0x6b5470,0x43303f],[0x9fe0dc,0x3f7f9c,0x6787b8,0x2a2f55],[0xf9f2dc,0xb9a996,0xa8744c,0x5d3c38],[0xfff0a0,0xd99a34,0xa574b8,0x5c3a72]];
for(let i=1;i<FRAMES;i++){const t=i/FRAMES*2*Math.PI;for(const k of['pond','tank']){const p=L(k==='pond'?over(keep(G,x=>x>195),one(k,{t})):one(k,{t}));edge({p},Object.entries(S).reduce((d,[n,q])=>over(d,n===k?p.src:q.src),new Cv(W,H)));waves[k].push(p.c)}}
export const pose=(pull,rod=0,happy=0)=>{const o={pull,happy,...(rod?{rod:RODS[rod],marks:rod===3}:{})},P={angler:L(one('angler',o)),rod:L(one('rod',o)),line:L(one('line',o)),bobber:L(one('bobber',o))};
 // 입질 때 찌가 4px 내려가도 줄이 이어지도록 찌 뒤로 더 그려 둔다
 const b=bounds(P.bobber.src);for(let k=0;k<4;k++)P.line.c.px(268,b[1]+k,0xf4f2e4),P.line.src.px(268,b[1]+k,0xf4f2e4);
 edge(P,Object.values(P).reduce((d,p)=>over(d,p.src),over(new Cv(W,H),all)));return P};
const where={};const save=(id,c,r)=>{const o=crop(c,...r);if(bounds(c).some((v,i)=>i<2?v<r[i]:v+bounds(c)[i-2]>r[i]+r[i-2]))throw Error(id+' 잘림');o.save(`${OUT}/${id}.png`);where[id]=[r[0],H-r[1]-r[3],r[2],r[3]]};
for(const[k,p]of Object.entries(S)){const b=bounds(p.c,...waves[k]??[]);waves[k]?.forEach((c,i)=>save(`${k}_${i+1}`,c,b));if(k.startsWith('sign_')&&k!=='sign_post'){const q=bounds(p.src);save(k,p.c,[q[0]-1,q[1]-1,22,15])}else save(k,p.c,b)}
{ // 수조를 접었을 때만 보이는 땅 끝
 const e=L(keep(G,(x,y)=>x>149+Math.max(0,(H-9-y))*.7&&x<158));edge({e},over(keep(all,x=>x>157),e.src));save('ground_edge',e.c,bounds(e.c))}
const A=pose(0),B=pose(1);
const C=pose(1,0,1);
{const r=bounds(A.angler.c,B.angler.c);save('angler_happy',C.angler.c,r);save('angler',A.angler.c,r);save('angler_pull',B.angler.c,r)}
{const Q=RODS.map((_,i)=>[pose(0,i).rod,pose(1,i).rod]),r=bounds(...Q.flat().map(p=>p.c));Q.forEach(([a,b],i)=>{save('rod_'+i,a.c,r);save(`rod_${i}_pull`,b.c,r)})}
save('line',A.line.c,bounds(A.line.c));save('line_pull',B.line.c,bounds(B.line.c));save('bobber',A.bobber.c,bounds(A.bobber.c));
// 밤에만 켜지는 것: 등불의 불빛, 수조 위쪽의 어두운 공기(4줄)
{const n=over(one('lantern',{night:1}),new Cv(W,H)),r=bounds(S.lantern.c),c=over(over(new Cv(W,H),S.lantern.c),n);save('lantern_lit',c,r)}
{const t=keep(one('tank',{night:1}),(x,y)=>x>7&&x<120&&y>=H-74&&y<H-70);save('tank_night',t,bounds(t))}
// 시간대의 빛. 화면에 곱할 값을 200배로 담는다(밝아지는 곳은 1을 넘는다)
for(const h of['dusk','night']){const c=new Cv(W,H);c.rect(0,0,W,H,0xc8c8c8);hour(c,...HOURS[h]).save(`${OUT}/light_${h}.png`)}
// 찌 주변의 물 튐 두 장
for(const[i,k,u]of[[0,1,0],[1,1.35,3]]){const src=new Cv(W,H);for(const[x,y]of[[-7,-4],[-5,-8],[-9,-1],[6,-5],[8,-2],[4,-9],[-2,-10],[10,-6]]){const X=268+Math.round(x*k),Y=H-44+Math.round(y*k)+(i?u*(Math.abs(x)>6):0);src.px(X,Y,0xf0fadf);src.px(X,Y+1,0xb8e2cf)}const p=L(src);edge({p},over(over(new Cv(W,H),all),src));save('splash'+(i?'_1':''),p.c,bounds(p.c))}
export const build=P=>{const d=new Cv(W,H);for(const k of['ground_left','ground_right','pond','dock','crate','lantern'])over(d,S[k].c);for(const k of['angler','rod','line','bobber'])over(d,P[k].c);for(const k of Object.keys(S).slice(6))over(d,S[k].c);return d};
if(process.argv[3]==='check')for(const pull of[0,1]){const a=build(pull?B:A),b=rim(strip({pull,noFish:1,tank:[]}));let n=0,p=[];for(let i=0;i<W*H;i++)if([0,1,2,3].some(k=>a.d[i*4+k]!==b.d[i*4+k])){n++;p.push([i%W,i/W|0])}console.log(pull?'당김':'기본','시안과 다른 픽셀',n,JSON.stringify(p.slice(0,12)));a.save(`${OUT}/../re_${pull}.png`)}
console.log(JSON.stringify(where).replace(/\],/g,']\n'));
