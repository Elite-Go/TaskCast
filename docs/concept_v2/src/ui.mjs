import {Cv,K,GR,F7,F9,F11,FB,box,coin,purse,tag,btn,tabs,icon,sprig} from './cv.mjs';import {FISH,INFO} from './fishes.mjs';import {shapeCurve} from './engine/pixelcore.js';
import fs from 'node:fs';fs.mkdirSync('ui',{recursive:true});const W=384,H=216,N=()=>new Cv(W,H);
const G=Object.fromEntries(INFO.map(([k,n,g])=>[k,{n,g}])),big={},sm={};const f=(k,s)=>big[k+s]??=FISH[k](s).pb;
const winbar=(c,ox=0,oy=0)=>{for(const[i,ch]of[[0,'-'],[1,'x']]){const x=354+i*14+ox;c.rr(x,4+oy,12,12,K.plum,2);c.rr(x+1,5+oy,10,10,i?K.red:K.lil2,1);if(i)for(let k=0;k<4;k++){c.px(x+4+k,8+k+oy,K.white);c.px(x+7-k,8+k+oy,K.white)}else c.rect(x+4,10+oy,4,1,K.white)}};
export function ring(c,cx,cy,R,o){const Th=o.th??8;for(let y=-R-3;y<=R+3;y++)for(let x=-R-3;x<=R+3;x++){const d=Math.hypot(x,y);if(d>R+1.6||d<R-Th-1.6)continue;let a=Math.atan2(x,-y)*180/Math.PI;a=(a+360)%360;const dz=((a-o.z+540)%360)-180;
  let col;if(d>R+.5||d<R-Th-.5)col=K.plum;else if(d>R-.6)col=K.cream;else if(d<R-Th+.6)col=0xcbb49a;else if(o.gray)col=Math.abs(dz)<o.p/2?0xe8e8e8:Math.abs(dz)<o.w/2?0xa8a8a8:0x4a4a4a;else if(Math.abs(dz)<o.p/2)col=d>R-3?K.gold2:K.gold;else if(Math.abs(dz)<o.w/2)col=d>R-3?K.teal3:K.teal;else{const q=((a%30)+30)%30;col=q<2?0x6b5470:d>R-3?0x5b4460:0x4d3a52}
  c.px(cx+x,cy+y,col)}
 const A=o.n*Math.PI/180,ux=Math.sin(A),uy=-Math.cos(A);
 for(let y=-R-6;y<=R+6;y++)for(let x=-R-6;x<=R+6;x++){const r=x*ux+y*uy,q=-x*uy+y*ux,d=Math.hypot(x,y),b=(A-Math.atan2(x,-y))*180/Math.PI;const bb=((b%360)+360)%360;
  if(o.trail&&d<R-.6&&d>R-Th+.6&&bb>3&&bb<22*o.trail)c.px(cx+x,cy+y,o.gray?0xffffff:K.hi,bb<9*o.trail?130:60);}
 for(let y=-R-7;y<=R+7;y++)for(let x=-R-7;x<=R+7;x++){const r=x*ux+y*uy,q=-x*uy+y*ux;if(r>R-Th-5&&r<R+6&&Math.abs(q)<2.4)c.px(cx+x,cy+y,o.gray?(Math.abs(q)>1.4?0x222222:0xffffff):(Math.abs(q)>1.4||r>R+4.8||r<R-Th-3.8)?K.plum:q<-.3?K.white:K.red)}}
function hp(c,x,y,w,k,l){c.rr(x-1,y-1,w+2,9,K.plum,2);c.rect(x,y,w,7,0x5a2f42);c.rect(x,y,w*l,7,K.cream);c.rect(x,y,w*k,7,K.red);c.rect(x,y,w*k,2,0xe98a72);c.rect(x,y+6,w*k,1,K.terra3);for(let i=1;i<10;i++)c.rect(x+Math.round(w*i/10),y+5,1,2,K.plum)}
{ // 1 fishing + skill check
 const c=N();purse(c,70,5,1284);c.rr(6,24,52,14,K.plum,3);c.rr(7,25,50,12,K.terra2,2);c.text('강화 Lv.7',32,27,K.cream,F9,{al:'c'});winbar(c);
 const x=116,y=6,w=192;c.rr(x-1,y-1,w+2,40,K.plum,4);c.rr(x,y,w,38,K.terra,3);c.rect(x+3,y,w-6,1,K.hi);c.rect(x+3,y+37,w-6,1,K.terra3);c.rr(x+4,y+4,w-8,30,K.cream,2);c.rr(x+7,y+7,28,24,K.beige,2);
 {const q=f('sturgeon',58);c.spr(q,x+7-52,y+3,{clip:[x+8,y+8,26,22]})}
 const e=c.text('철갑상어',x+40,y+6,K.text,F11);tag(c,'에픽',e+4,y+5);c.text('62 / 170',x+w-9,y+8,K.terra3,F9,{al:'r'});hp(c,x+41,y+20,w-50,.365,.535);
 const tw=w-50;c.rect(x+41,y+29,tw,2,K.beige2);c.rect(x+41,y+29,tw*.58,2,K.gold);
 ring(c,262,112,40,{z:52,w:46,p:15,n:54,trail:1});
 c.text('완벽!',262,60-1,K.gold2,FB,{al:'c',out:K.plum});c.text('-29',310,96,K.white,FB,{out:K.plum});c.text('x2',334,96,K.gold,FB,{out:K.plum});c.rr(289,150,44,14,K.plum,3);c.rr(290,151,42,12,K.lil,2);c.text('4 콤보',311,153,K.plum,F9,{al:'c'});
 for(const a of[52]){const A=a/57.3;for(let k=0;k<6;k++){const B=A+(k-2.5)*.16;for(let r=47+(k&1)*2;r<52+(k&1)*3;r++)c.px(262+Math.sin(B)*r,112-Math.cos(B)*r,K.gold2)}}
 tabs(c,0);c.save('ui/1.png')}
{ // 2 catch
 const c=N();const x=126,y=42,w=132,h=142;box(c,x,y,w,h,null,{top:8});c.rect(x+9,y+9,w-18,46,0xf3e3b6);
 for(let a=0;a<20;a++){const t=a/20*6.283;for(let r=24;r<62;r+=1)for(let q=-1;q<=1;q++){const X=192+Math.cos(t+q*.03)*r,Y=y+34+Math.sin(t+q*.03)*r*.8;if(X>x+9&&X<x+w-10&&Y>y+9&&Y<y+54)c.px(X,Y,0xfaf3cf)}}
 sprig(c,x-2,y+h-16);const p=f('goldkoi',130);c.spr(p,192-(p.w>>1)-2,y+13-(p.h>>1));
 c.rr(x+12,y+62,w-24,15,K.beige,2);c.text('황금잉어',192,y+64,K.text,F11,{al:'c'});tag(c,'에픽',192,y+79,{al:'c'});
 const row=(i,a,b,col)=>{const Y=y+94+i*13;c.rr(x+12,Y,w-24,11,K.sand,2);c.text(a,x+17,Y+1,K.terra3,F9);c.text(b,x+w-17,Y+1,col??K.text,F9,{al:'r'})};row(0,'크기','71.4 cm');row(1,'품질','최상 ★★★',0xb0562e);row(2,'완벽 판정','9 / 13');
 btn(c,270,96,78,20,'판매 832',{kind:'gold',coin:1,F:F11});btn(c,270,124,78,20,'보관 6/10',{kind:'go',F:F11});c.text('신규 도감 등록!',309,78,K.gold2,F9,{al:'c',out:K.plum});
 c.text('낚았다!',50,64,K.gold2,FB,{al:'c',out:K.plum});c.text('연속 완벽 6회',50,80,K.cream,F9,{al:'c',out:K.plum});purse(c,70,5,1284);winbar(c);tabs(c,0);c.save('ui/2.png')}
{ // 3 aquarium
 const c=N();const S=[['moonwhale',118,196,60,1],['sturgeon',62,40,46],['goldkoi',44,96,112],['trout',36,186,36,1],['bluegill',28,122,62],['eel',46,30,92],['crucian',26,158,132,1]];for(const[k,s,x,y,fl]of S)c.spr(f(k,s),x,y,{flip:fl});
 for(let i=0;i<W;i++){c.rect(i,0,1,5,K.terra);c.px(i,5,K.plum);c.px(i,0,K.hi);c.px(i,4,K.terra3)}for(let j=0;j<H;j++){for(const x of[0,W-5]){c.rect(x,j,5,1,K.terra);c.px(x+(x?0:4),j,K.plum)}c.px(1,j,K.hi)}
 for(let i=0;i<3;i++){const x=12+i*34,a=i===0,o=i===2;c.rr(x-1,9,32,17,K.plum,3);c.rr(x,10,30,15,a?K.cream:o?K.beige2:K.beige,2);c.rect(x+2,10,26,2,a?K.terra:K.lil);c.text(o?'+':`수조${i+1}`,x+15,o?11:14,a?K.terra3:K.text,o?FB:F9,{al:'c'})}
 purse(c,338,10,1284);winbar(c,-9,7);c.rr(118,10,54,15,K.plum,3);c.rr(119,11,52,13,K.teal2,2);c.text('7 / 10',150,14,K.white,F9,{al:'c'});icon(c,'fish',122,13,K.teal3);
 btn(c,322,174,50,17,'꾸미기',{F:F11});
 // picked fish
 {const x=213,y=53,w=151,h=96,L=9;for(const[a,b,p,q]of[[x,y,1,1],[x+w,y,-1,1],[x,y+h,1,-1],[x+w,y+h,-1,-1]])for(let k=0;k<L;k++)for(let r=0;r<2;r++){c.px(a+p*k,b+q*r,K.gold2);c.px(a+p*r,b+q*k,K.gold2)}}
 {const x=236,y=136,w=104;c.rr(x-1,y-1,w+2,33,K.plum,3);c.rr(x,y,w,31,K.cream,2);c.text('달빛고래',x+6,y+5,K.text,F11);tag(c,'전설',x+w-5,y+3,{al:'r'});c.text('212.8 cm',x+6,y+20,K.terra3,F9);coin(c,x+62,y+18);c.text('1,200',x+w-5,y+20,K.terra3,F9,{al:'r'})}
 tabs(c,1,0);c.save('ui/3.png')}
{ // 4 dex
 const c=N();const[ix,iy,iw,ih]=box(c,150,16,224,176,'도감');c.text('발견 10 / 12',366,21,K.cream,F9,{al:'r'});const got=new Set(INFO.map(q=>q[0]).filter(q=>q!=='catfish'&&q!=='mandarin'));
 INFO.forEach(([k,n,g],i)=>{const x=ix+5+i%4*50,y=iy+5+Math.floor(i/4)*47,o=got.has(k);c.rr(x,y,47,44,k==='salmon'?K.lil2:GR[g][0],2);c.rr(x+1,y+1,45,42,o?(k==='salmon'?K.lil3:K.beige):0xb7a79c,2);const q=f(k,{minnow:34,crucian:32,bluegill:30,carp:34,trout:34,catfish:32,mandarin:33,salmon:32,eel:36,sturgeon:34,goldkoi:31,moonwhale:36}[k]);c.spr(q,x+23-(q.w>>1),y+17-(q.h>>1),{clip:[x+1,y+1,45,32],...(o?{}:{sil:0x6b5a62})});c.rect(x+1,y+31,45,12,o?K.cream2:0xa39389);c.text(o?n:'???',x+24,y+35,o?K.text:0x6b5a62,F7,{al:'c'})});
 const x=14,y=56,w=122,h=136;box(c,x,y,w,h,null,{top:8});const p=f('salmon',114);c.spr(p,x+62-(p.w>>1),y+17-(p.h>>1));c.rr(x+12,y+53,w-24,15,K.beige,2);c.text('연어',x+61,y+56,K.text,F11,{al:'c'});tag(c,'희귀',x+61,y+71,{al:'c'});
 [['최대 크기','88.2 cm'],['잡은 수','3 마리'],['첫 기록','26.12.28']].forEach(([a,b],i)=>{const Y=y+86+i*13;c.rr(x+12,Y,w-24,11,K.sand,2);c.text(a,x+16,Y+1,K.terra3,F9);c.text(b,x+w-16,Y+1,K.text,F9,{al:'r'})});sprig(c,376,176);winbar(c);tabs(c,2);c.save('ui/4.png')}
{ // 5 shop
 const c=N();const[ix,iy,iw,ih]=box(c,66,16,296,176,'상점');purse(c,356,17,1284);
 ['강화','낚싯대','수조','소품'].forEach((s,i)=>{const a=i===0,y=42+i*26,xx=a?18:24;c.rr(xx-1,y-1,67-xx+1,23,K.plum,3);c.rr(xx,y,67-xx,21,a?K.cream:K.beige,2);c.rect(xx,y+2,2,17,a?K.terra:K.lil);c.text(s,xx+(66-xx>>1)+2,y+5,a?K.terra3:K.text,F11,{al:'c'})});
 const card=(y,ic,t,d,lv,mx,a,b,cost,dis)=>{c.rr(ix+5,y,iw-10,62,K.beige2,2);c.rr(ix+5,y,iw-10,61,K.beige,2);c.rr(ix+10,y+6,48,48,K.plum,3);c.rr(ix+11,y+7,46,46,K.navy,2);ic(ix+34,y+30);c.text(t,ix+66,y+6,K.text,FB);c.text(d,ix+66,y+21,K.terra3,F9);for(let i=0;i<mx;i++){const w=mx>6?9:16;c.rr(ix+66+i*(w+2),y+33,w,6,K.plum,1);c.rect(ix+67+i*(w+2),y+34,w-2,4,i<lv?K.gold:K.beige2);if(i<lv)c.rect(ix+67+i*(w+2),y+34,w-2,1,K.gold2)}const e=c.text(a,ix+66,y+46,K.text,F11);const e2=c.text(' ▶ ',e,y+46,K.terra,F11);c.text(b,e2,y+46,0x3f7a4c,FB);btn(c,ix+iw-72,y+38,60,18,cost,{kind:dis?undefined:'gold',coin:1,F:F11,dis})};
 const rod=(x,y)=>{for(let k=0;k<44;k++){const X=x-18+k*.8,Y=y+17-k*.86+(k/44)**2*6;c.rect(X,Y,k<12?3:k<26?2:1,k<12?3:1,k<12?K.red:0xd2a86c);if(k<12)c.px(X,Y,0xf2b06f)}for(let j=0;j<9;j++)for(let i=0;i<9;i++)if((i-4)**2+(j-4)**2<18)c.px(x-10+i,y+8+j,(i-4)**2+(j-4)**2<5?K.gold:K.lil)};
 const slow=(x,y)=>ring(c,x,y,17,{z:50,w:80,p:28,n:352,th:6,trail:2});
 card(iy+5,rod,'챔질 강화','판정 성공 1회당 피해가 늘어나요',7,10,'피해 11','15','1,900',true);card(iy+72,slow,'느긋한 릴','스킬 체크 바늘이 천천히 움직여요',3,5,'속도 82%','76%','1,600',true);
 sprig(c,64,180);winbar(c);tabs(c,3);c.save('ui/5.png')}
