// The taskbar diorama: everything stands on y = H (the top of the taskbar), nothing behind it.
import {Cv,K,GR,F7,F9,F11,FB,icon,coin} from './cv.mjs';import {FISH} from './fishes.mjs';import {noise,rnd} from './kit.mjs';import {ring} from './ui.mjs';
import {shapeEllipse,shapeCurve,shapePoly,shapeRect,shapeEdge} from './engine/pixelcore.js';
export const W=336,H=112,OX=0;
export const WOOD=[0x3a2530,0x5d3c38,0x80543f,0xa8744c,0xcf9c62,0xefcb8c],GRASS=[0x2c3a34,0x3f5a3c,0x5f8443,0x8fae52,0xc3d272,0xeef0a8],SOIL=[0x3a2834,0x573a3e,0x7a5147,0x9c6c52,0xc09068],WA=[0x1f3358,0x2a4d78,0x376d94,0x4f92ab,0x7dbcbc,0xb8e2cf,0xf0faDf],
 HAT=[0x6a4030,0xa97038,0xd9a344,0xf4cd6c,0xfdeaa4],SKIN=[0x8a4a48,0xd68d6c,0xf7c49a,0xfde3bd],COAT=[0x5a2a3c,0x9a3f4a,0xd45c50,0xef8a5c,0xf9b980],BLUE=[0x2a2f55,0x43568c,0x6787b8,0x9dc0d6],TRIM=[0x7c3c44,0xb35a50,0xdb885c,0xf4b982],SAND=[0xa67c62,0xd6ae7c,0xf0d9a0,0xfbf1cc],LEAF=[0x24483f,0x34704f,0x5b9457,0x92b862,0xcad67e],STONE=[0x4a4258,0x716a84,0x9f9aaa,0xd2cdc8];
const pf=(k,s)=>(pf.c??={})[k+s]??=FISH[k](s).pb;
const each=(sh,fn)=>{for(let y=0;y<sh.h;y++)for(let x=0;x<sh.w;x++)if(sh.m[y*sh.w+x])fn(x+sh.x,y+sh.y,(x+.5)/sh.w*2-1,(y+.5)/sh.h*2-1)};
/** a rounded mass in whole ramp steps, with its own dark edge */
export function mass(c,sh,R,o={}){const has=(x,y)=>{x-=sh.x;y-=sh.y;return x>=0&&y>=0&&x<sh.w&&y<sh.h&&sh.m[y*sh.w+x]},n=R.length-1;each(sh,(x,y,u,v)=>{const e=!has(x-1,y)||!has(x+1,y)||!has(x,y-1)||!has(x,y+1);let l=.56-.3*u*(o.flip?-1:1)*.6-.46*v+(noise(x/2.4,y/1.8,o.s??2)-.5)*(o.n??.22);let i=1+Math.floor(Math.max(0,Math.min(.999,l+(o.b??0)))*n);c.px(x,y,e&&!o.soft?(o.edge??R[0]):R[Math.min(n,i)])})}
export const board=(c,x,y,w,h,s=1)=>{for(let i=0;i<w;i++)for(let j=0;j<h;j++){const e=j===0?4:j===h-1?1:noise((x+i)/9,(y+j)/1.3,s)>.62?2:3;c.px(x+i,y+j,WOOD[e])}};
/** o.only: draw one part of the diorama by itself (parts.mjs), else all of it */
export function strip(o={}){const c=new Cv(W,H),wet=o.t??0,on=k=>!o.only||o.only===k;
 // ---- the slice of ground, ragged at both ends
 const gy=H-13;if(on('ground'))for(let x=2;x<W-2;x++){const l=Math.min(x-2,W-3-x),top=gy+(l<7?Math.round((7-l)**2/9):0)+(noise(x/13,1,4)>.62?-1:0);const inP=x>204&&x<322;
  for(let y=top;y<H;y++){const d=y-top;if(inP&&y<H-5)continue;c.px(x,y,d===0?GRASS[4]:d===1?GRASS[3]:d<4&&rnd(x>>1,1,3)>(d-1)*.33?GRASS[2]:SOIL[Math.max(0,3-Math.floor(d/4)+(noise(x/4,y/2,7)>.7?1:0))])}
  if(!inP&&l>6&&rnd(x,5,1)>.8){const g=1+Math.floor(rnd(x,6,1)*3);for(let k=1;k<=g;k++)c.px(x,top-k,GRASS[k===g?4:3])}}
 // ---- the pond in section
 const sy=H-44,X0=205,X1=321;
 const bed=x=>{const t=(x-X0)/(X1-X0);return H-6-Math.round(Math.max(0,1-Math.min(t,1-t)*7)**2*17+noise(x/7,3,2)*3)};
 if(on('pond'))for(let x=X0;x<=X1;x++){const b=bed(x);for(let y=sy;y<H-3;y++){if(y<b){const d=(y-sy)/(b-sy+4);let v=4.4-d*3.6+(noise(x/12,y/4,5)-.5)*.9;for(const q of[232,262,296]){const k=Math.abs(x-(q+(y-sy)*.35))/(4+d*5);if(k<1)v+=.7*(1-d)}c.px(x,y,WA[Math.max(0,Math.min(5,Math.floor(v)))])}else c.px(x,y,y===b?SAND[2]:y<b+3?SAND[noise(x/3,y,2)>.5?1:0]:SOIL[2])}}
 if(on('pond'))for(let x=X0;x<=X1;x++){const w=Math.round(Math.sin(x/6+wet)*.7+Math.sin(x/15+wet)*.6);c.px(x,sy-1+w,WA[6]);c.px(x,sy+w,WA[5]);if(w<0)c.px(x,sy,WA[5])}
 // banks rise at both ends of the water
 if(on('pond'))for(const[a,b,d]of[[196,212,1],[318,333,-1]])for(let x=a;x<=b;x++){const k=d>0?(b-x)/(b-a):(x-a)/(b-a),top=Math.round(H-13-Math.min(1,k*1.8)*25);for(let y=top;y<H;y++){const q=y-top;c.px(x,y,q===0?GRASS[4]:q<3?GRASS[3-(q>>1)]:SOIL[y<H-13?Math.min(3,2+(noise(x/3,y/2,9)>.6?1:0)):Math.max(0,3-Math.floor((y-H+13)/4)+(noise(x/4,y/2,7)>.7?1:0))])}}
 // ---- weed, stones, fish in the water
 if(on('pond'))for(const[x,h,s]of[[222,17,1],[227,11,3],[303,20,2],[309,12,5]])for(let k=0;k<h;k++){const q=Math.round(Math.sin(k/3.4+s+wet)*1.3),y=bed(x)-k;c.px(x+q,y,LEAF[3]);c.px(x+q+1,y,LEAF[1]);if(k%4===1)c.px(x+q-1,y,LEAF[4]);if(k%4===3)c.px(x+q+2,y,LEAF[2])}
 if(on('pond'))for(const[x,r]of[[240,5],[247,3],[286,4]])mass(c,shapeEllipse(x,bed(x),r,r*.7),STONE,{s:x});
 const sh=(k,s,x,y,f,m)=>!o.only&&c.spr(pf(k,s),x,y,{flip:f,mix:[WA[1],m??.62]});
 if(!o.noFish){sh('minnow',20,276,sy+21,true);sh('minnow',17,290,sy+15,true)}
 if(o.hook&&!o.only)c.spr(pf(o.hook,o.hs??34),(o.hx??246),sy+(o.hy??7),{mix:[WA[1],.28],flip:true});
 // ---- the dock and its posts
 if(on('dock')){for(const x of[176,199,224]){for(let y=H-48;y<(x>200?H-9:H-12);y++)for(let i=0;i<4;i++)c.px(x+i,y,x>200&&y>sy?[WA[2],WA[3],WA[1],WA[1]][i]:WOOD[[4,3,2,1][i]])}
 board(c,166,H-52,66,4,3);for(let x=166;x<232;x+=8)c.px(x,H-51,WOOD[1]);for(let x=166;x<232;x++)c.px(x,H-48,WOOD[0]);
 for(let y=H-48;y<H-14;y+=9)for(let i=0;i<9;i++)if(true)c.px(170+(i>7?0:0),y,0,0);
 // steps up to the dock
 for(let i=0;i<4;i++){board(c,150+i*5,H-22-i*8,12,3,i);for(let k=0;k<2;k++)c.px(150+i*5+k*11,H-19-i*8,WOOD[0])}for(let y=H-20;y<H-12;y++){c.px(153,y,WOOD[2]);c.px(159,y,WOOD[1])}for(let i=1;i<4;i++)for(let y=H-19-i*8;y<H-12;y++)c.px(158+i*5,y,WOOD[1])}
 // crate, bucket, lantern
 if(on('crate')){const x=171,y=H-65;board(c,x,y,14,13,7);for(let i=0;i<14;i++){c.px(x+i,y,WOOD[5]);c.px(x+i,y+1,WOOD[4]);c.px(x+i,y+12,WOOD[1]);c.px(x+i,y+7,WOOD[1])}for(let j=0;j<13;j++){c.px(x,y+j,WOOD[4]);c.px(x+13,y+j,WOOD[1])}}
 if(on('lantern')){const x=190,y=H-86;for(let j=0;j<34;j++){c.px(x,y+j,WOOD[4]);c.px(x+1,y+j,WOOD[2])}for(let i=0;i<8;i++)c.px(x-6+i,y,WOOD[4]);for(let j=0;j<8;j++)for(let i=0;i<6;i++){const f=j===0||j===7||i===0||i===5;c.px(x-9+i,y+2+j,f?0x4b3440:o.night?(i>1&&i<4&&j>1&&j<6?0xfffbe0:0xffd264):0xf6e2a8)}c.px(x-6,y+1,0x4b3440)}
 // ---- the angler: two heads tall, big hat
 {const x=o.pull?209:211,y=H-70+(o.pull?0:0),ax=x+13,ay=y+(o.pull?8:11);if(on('angler')){
  mass(c,shapeCurve([[x+1,y+17],[x+9,y+16],[x+11,y+20],[x+11,y+26]],{width:4.6}),BLUE,{s:3});mass(c,shapeRect(x+9,y+25,6,4),WOOD,{});
  mass(c,shapeCurve([[x-6,y+18],[x-6,y+8],[x,y+5],[x+6,y+8],[x+7,y+18]],{closed:true}),COAT,{s:5,b:.05});c.rect(x-4,y+14,9,1,HAT[3]);
  mass(c,shapeEllipse(x+1,y-1,8,7.4),SKIN,{n:.08,b:.12});
  for(let j=-5;j<5;j++)for(let i=-8;i<-1-Math.max(0,j)*.6;i++)if(i*i/64+j*j/50<1)c.px(x+1+i,y-1+j,j<-2?0x7a4a38:0x9a6244);
  c.rect(x+4,y-2,1,3,C2);c.rect(x+7,y-2,1,3,C2);c.px(x+3,y+2,0xef9a84);c.px(x+4,y+2,0xef9a84);c.px(x+8,y+2,0xef9a84);if(o.happy){c.rect(x+5,y+3,2,1,0xa84848);c.px(x+4,y-2,SKIN[2]);c.px(x+7,y-2,SKIN[2])}else c.px(x+6,y+3,0xa84848);
  mass(c,shapeEllipse(x,y-6,13,3.4),HAT,{b:.1});mass(c,shapeCurve([[x-7,y-6],[x-6,y-13],[x,y-15],[x+6,y-13],[x+8,y-6]],{closed:true}),HAT,{b:.08});for(let i=-6;i<8;i++){c.px(x+i,y-7,COAT[2]);c.px(x+i,y-8,COAT[3])}
  mass(c,shapeCurve([[x+1,y+9],[x+7,y+13],[ax,ay]],{width:3.6}),COAT,{b:.12});c.rect(ax-1,ay-1,3,3,SKIN[2]);c.px(ax+1,ay+1,SKIN[1])}
  // rod and line
  const T=o.pull?[252,H-92]:[262,H-93],M=o.pull?[232,H-101]:[238,H-84];const q=(t)=>[(1-t)**2*ax+2*t*(1-t)*M[0]+t*t*T[0],(1-t)**2*ay+2*t*(1-t)*M[1]+t*t*T[1]];
  const[r0,r1,g0,g1]=o.rod??[WOOD[5],WOOD[3],COAT[3],COAT[1]];if(on('rod')){for(let i=0;i<=120;i++){const t=i/120,[u,v]=q(t),m=o.marks&&Math.floor(t*22)%4===3;c.px(u,v,t<.16?g0:m?r1:r0);if(t<.62)c.px(u,v+1,t<.16?g1:r1)}for(let j=0;j<4;j++)for(let i=0;i<4;i++)if(!((i%3===0)&&(j%3===0)))c.px(ax+1+i,ay+2+j,i+j<3?0xe8dcf4:K.lil2)}
  if(!o.noLine){const bx=o.bx??268,by=sy-(o.sink?-4:3);if(on('line'))for(let i=0;i<=70;i++){const t=i/70;c.px(T[0]+(bx-T[0])*t,T[1]+(by-T[1])*t+(o.pull?0:Math.sin(t*3.14)*3),0xf4f2e4)}
   if(!o.catch&&on('bobber'))for(let j=0;j<7;j++)for(let i=-2;i<3;i++)if(Math.abs(i)+Math.abs(j-3)<5)c.px(bx+i,by+j,by+j>sy+1?(j<3?0x8d5a78:0x9cc4c4):j<3?(i<0?0xf08a6a:0xd04c4c):(i<0?0xfffbe6:0xe2cfae))}}
 // splash
 if(o.splash&&!o.only)for(const[x,y]of[[-7,-4],[-5,-8],[-9,-1],[6,-5],[8,-2],[4,-9],[-2,-10],[10,-6]]){c.px((o.bx??268)+x,sy+y,WA[6]);c.px((o.bx??268)+x,sy+y+1,WA[5])}
 // reeds on the right bank
 if(on('reeds'))for(const[x,h,s]of[[323,30,1],[327,23,2],[330,33,3],[320,17,4]]){for(let k=0;k<h;k++){const q=Math.round((k/h)**2*(s%2?-3:3));c.px(x+q,H-36+5-k,k>h*.6?GRASS[4]:GRASS[2])}if(s<4){const q=(s%2?-3:3);for(let k=0;k<6;k++){c.px(x+q,H-31-h-k+2,k>3?WOOD[3]:WOOD[2]);c.px(x+q+1,H-31-h-k+2,WOOD[1])}}}
 // ---- the tank on its stand
 {const x=8,y=H-74,w=112,h=50;if(on('stand')){for(let j=0;j<11;j++)for(let i=4;i<w-4;i++)c.px(x+i,y+h+j+1,j===0?WOOD[4]:j>9?WOOD[1]:(i-4)%26<1||(i-4)%26>24?WOOD[1]:noise((x+i)/8,j/1.2,4)>.6?WOOD[2]:WOOD[3]);for(const q of[17,43,69,95])c.rect(x+q-1,y+h+5,2,2,K.gold)}
  if(on('tank')){
  for(let j=0;j<h;j++)for(let i=0;i<w;i++){let v=4.2-j/h*2.7+(noise((x+i)/12,j/5,6)-.5)*.8;for(const q of[22,58,88]){const k=Math.abs(i-q-j*.4)/(5+j*.12);if(k<1)v+=.75}let col=WA[Math.max(1,Math.min(5,Math.floor(v)))];if(j<5)col=j===4?WA[6]:o.night?0x3a4468:0xdceee6;c.px(x+i,y+j,col)}
  for(let i=0;i<w;i++){const b=h-6-Math.round(noise(i/9,2,3)*3);for(let j=b;j<h;j++)c.px(x+i,y+j,j===b?SAND[3]:SAND[noise(i/3,j,1)>.5?2:1])}
  if(!o.v4)for(const[a,g,s]of[[10,28,1],[16,19,2],[96,25,3],[102,15,4],[50,12,5]])for(let k=0;k<g;k++){const q=Math.round(Math.sin(k/4+s+wet)*1.6),Y=y+h-7-k;c.px(x+a+q,Y,LEAF[3]);c.px(x+a+q+1,Y,LEAF[2]);if(k%3===0){c.px(x+a+q-1,Y,LEAF[4]);c.px(x+a+q-2,Y-1,LEAF[3])}if(k%3===1){c.px(x+a+q+2,Y,LEAF[1]);c.px(x+a+q+3,Y-1,LEAF[2])}}
  if(!o.v4)mass(c,shapeCurve([[x+66,y+h-5],[x+65,y+h-16],[x+73,y+h-23],[x+82,y+h-16],[x+81,y+h-5]],{width:5}),STONE,{s:8,n:.4});mass(c,shapeEllipse(x+30,y+h-6,7,4),STONE,{s:4});
  for(const[k,s,a,b,f]of o.tank??[['goldkoi',34,12,11],['bluegill',22,82,16,1],['trout',30,42,2,1]])c.spr(pf(k,s),x+a,y+b,{flip:f,clip:[x+1,y+1,w-2,h-3]});
  for(const[a,b]of[[60,20],[62,14],[59,9]])c.px(x+a,y+b,WA[6]);
  for(let j=2;j<h-2;j++){c.px(x+3,y+j,0xf4fff4,j<26?190:90);if(j<20)c.px(x+5,y+j,0xf4fff4,110)}
  for(let i=-2;i<w+2;i++){for(let j=0;j<4;j++)c.px(x+i,y-3+j,TRIM[[3,2,2,1][j]]);for(let j=0;j<3;j++)c.px(x+i,y+h-1+j,TRIM[[3,2,0][j]])}for(let j=0;j<h;j++){for(const[a,k]of[[-2,2],[-1,1],[w,2],[w+1,0]])c.px(x+a,y+j,TRIM[k])}
  for(const a of[-1,w])for(const b of[-2,h])c.px(x+a,y+b,K.gold)}}
 // ---- the signpost: the four tabs
 {const x=136;if(on('post')){for(let y=o.v4?H-58:H-72;y<H-11;y++){c.px(x,y,WOOD[4]);c.px(x+1,y,WOOD[3]);c.px(x+2,y,WOOD[1])}c.rect(x-1,o.v4?H-59:H-73,5,2,WOOD[5])}
  ['fish','tank','book','shop'].forEach((k,i)=>{if(!on(k==='tank'?'sign_tank':k)||o.v4&&!i)return;const y=H-69+i*14,d=i%2?1:-1,lit=o.tab===i,L=x-9+(d>0?1:-1),w=20,R=lit?[0xb35a50,0xf6f2d3,0xfffbe6]:[WOOD[2],0xe6cfa0,0xf6e6be];for(let j=0;j<13;j++)for(let i2=0;i2<w;i2++){const tip=Math.max(0,Math.abs(j-6)-2);if(d>0?i2>w-1-tip:i2<tip)continue;c.px(L+i2,y+j,j===12?R[0]:j===0?R[2]:R[1])}icon(c,k,L+(d>0?3:5),y+2,lit?K.terra3:0x7a5244)
   if(o.badge===i){for(let j=0;j<7;j++)for(let q=0;q<7;q++)if((q-3)**2+(j-3)**2<=11)c.px(L+15+q,y-3+j,K.red);c.rect(L+18,y-2,1,3,K.white);c.px(L+18,y+2,K.white)}})}
 return c}
const C2=0x43303f;
/** one plum line round every silhouette: the art must stand on any wallpaper */
export function rim(c,col=0x33233a){const d=c.d.slice(),a=(x,y)=>x>=0&&y>=0&&x<c.w&&y<c.h&&d[(y*c.w+x)*4+3]>0;for(let y=0;y<c.h;y++)for(let x=0;x<c.w;x++)if(!a(x,y)&&(a(x-1,y)||a(x+1,y)||a(x,y-1)||a(x,y+1)))c.px(x,y,col);return c}
/** the hour, in held bands of light */
export function hour(c,m,glow=[]){for(let y=0;y<c.h;y++)for(let x=0;x<c.w;x++){const i=(y*c.w+x)*4;if(!c.d[i+3])continue;let g=[...m];for(const[gx,gy,r,col]of glow){const k=1-Math.hypot(x-gx,(y-gy)*1.05)/r+(noise(x/2,y/2,3)-.5)*.08;if(k>0){const s=Math.ceil(k*4)/4;for(let q=0;q<3;q++)g[q]=Math.min(1.12,g[q]+col[q]*s)}}for(let q=0;q<3;q++)c.d[i+q]=Math.min(255,c.d[i+q]*g[q])}return c}
export const HOURS={day:[[1,1,1]],dusk:[[1,.82,.76],[[183,31,46,[.12,.1,.02]]]],night:[[.54,.58,.86],[[183,31,64,[.72,.52,.14]],[64,60,70,[.34,.42,.3]]]]};
