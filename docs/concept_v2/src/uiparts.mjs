import fs from 'node:fs';import {Cv,K,box,coin} from './cv.mjs';import {OUT,RODS} from './parts.mjs';import {mass,board,WOOD,LEAF,STONE,TRIM,SAND,WA} from './strip.mjs';import {noise} from './kit.mjs';
import {shapeEllipse,shapeCurve,shapePoly,shapeRect} from './engine/pixelcore.js';
const make=(id,w,h,f)=>{const c=new Cv(w,h);f(c);c.save(`${OUT}/${id}.png`)};
const glyph=(c,G,x,y,col)=>G.forEach((r,j)=>[...r].forEach((q,i)=>q==='#'&&c.px(x+i,y+j,col)));
const has=(c,x,y)=>x>=0&&y>=0&&x<c.w&&y<c.h&&c.d[(y*c.w+x)*4+3]>0;
const inline=(c,col)=>{const e=[];for(let y=0;y<c.h;y++)for(let x=0;x<c.w;x++)if(!has(c,x,y)&&[[1,0],[-1,0],[0,1],[0,-1]].some(([a,b])=>has(c,x+a,y+b)))e.push([x,y]);for(const[x,y]of e)c.px(x,y,col)};
// ---- 팝업 틀. 안쪽 판의 자리는 게임의 배치(좌우 5, 아래 5)에 맞춘다. 제목표는 위로 4px 나온다.
const popup=(id,w,h,letters)=>make(id,w,h+4,c=>{const y=4;c.rr(0,y,w,h,K.plum,4);c.rr(1,y+1,w-2,h-2,K.terra,3);c.rect(4,y+1,w-8,1,K.hi);c.rect(1,y+4,1,h-8,K.hi);c.rect(4,y+h-2,w-8,1,K.terra3);c.rect(w-2,y+4,1,h-8,K.terra3);
 c.rr(2,y+2,w-4,15,K.terra2,2);c.rect(2,y+17,w-4,1,K.terra3);c.rr(4,y+18,w-8,h-22,K.terra3,2);c.rr(5,y+19,w-10,h-24,K.cream,2);c.rect(7,y+19,w-14,1,K.sand);
 for(const[a,b]of[[2,y+h-4],[w-4,y+h-4]])c.rect(a,b,2,2,K.gold);
 const t=letters*12+13;c.rr(4,0,t,18,K.plum,3);c.rr(5,1,t-2,16,K.cream,2);c.rect(7,15,t-6,1,K.cream2);c.px(7,8,K.terra2);c.px(t,8,K.terra2)});
popup('popup_tank',262,200,5);popup('popup_dex',262,200,2);popup('popup_shop',262,200,2);popup('popup_settings',104,95,2);
make('card',116,94,c=>box(c,1,1,114,92,null,{top:6}));
make('tail',13,7,c=>{for(let j=0;j<7;j++)for(let i=-6+j;i<=6-j;i++)c.px(6+i,j,Math.abs(i)===6-j?K.plum:K.terra)});
make('fight_plate',70,20,c=>{c.rr(0,0,70,20,K.plum,3);c.rr(1,1,68,18,K.cream,2);c.rect(3,18,64,1,K.cream2)});
make('bite',15,21,c=>{c.rr(0,0,15,17,K.plum,3);for(let k=0;k<5;k++)c.rect(3+k,16+k,9-2*k,1,K.plum);c.rr(1,1,13,15,K.cream,2);for(let k=0;k<3;k++)c.rect(5+k,16+k,5-2*k,1,K.cream);c.rect(6,3,3,7,K.red);c.rect(6,3,1,7,0xe98a72);c.rect(6,11,3,3,K.red)});
make('px',4,4,c=>c.rect(0,0,4,4,0xffffff));
make('coin',9,9,c=>coin(c,0,0));
// ---- 늘어나는 판(테두리 3px)
const button=(id,P)=>make(id,12,12,c=>{c.rr(0,0,12,12,K.plum,3);c.rr(1,1,10,10,P[0],2);c.rr(1,1,10,8,P[1],2);c.rect(3,1,6,1,P[2])});
button('ui_button',[K.lil2,K.lil,K.lil3]);button('ui_button_go',[K.teal2,K.teal,K.teal3]);button('ui_button_gold',[0xb8743a,0xe9a94a,K.gold2]);button('ui_button_off',[K.beige2,K.beige,K.beige]);
make('ui_tab',12,12,c=>c.rr(0,0,12,12,K.beige2,2));make('ui_tab_on',12,12,c=>c.rr(0,0,12,12,K.terra2,2));
make('ui_row',12,12,c=>c.rr(0,0,12,12,K.beige,2));
// 아래 둘은 게임이 등급색을 곱하므로 색을 넣지 않는다
make('ui_slot',12,12,c=>{c.rr(0,0,12,12,0x9c9c9c,3);c.rr(1,1,10,10,0xffffff,2)});
make('ui_frame',12,12,c=>{c.rr(0,0,12,12,0xffffff,2);for(let y=0;y<12;y++)for(let x=0;x<12;x++){const u=Math.min(x,11-x),v=Math.min(y,11-y);if(u>0&&v>0&&u+v>=3)c.d[(y*12+x)*4+3]=0}});
// ---- 작은 단추
make('btn_close',11,11,c=>{c.rr(0,0,11,11,K.plum,2);c.rr(1,1,9,9,K.red,1);c.rect(2,1,7,1,0xe98a72);for(let k=0;k<5;k++){c.px(3+k,3+k,K.white);c.px(7-k,3+k,K.white)}});
const small=(id,G)=>make(id,10,10,c=>{c.rr(0,0,10,10,0x33233a,2);c.rr(1,1,8,8,0xe6cfa0,1);c.rect(2,1,6,1,0xfbf1cc);c.rect(2,8,6,1,0xb5895c);glyph(c,G,(10-G[0].length)>>1,(10-G.length)>>1,0x6a4030)});
small('btn_fold',['..#','.##','##.','.##','..#']);small('btn_unfold',['#..','##.','.##','##.','#..']);small('btn_hide',['....','....','####','####']);small('btn_settings',['#.##.#','.####.','##..##','##..##','.####.','#.##.#']);
// 수조를 접었을 때 창을 옮기는 손잡이
make('handle',22,16,c=>{c.rect(4,11,4,5,0x33233a);c.rect(14,11,4,5,0x33233a);c.rect(5,11,2,5,WOOD[3]);c.rect(15,11,2,5,WOOD[3]);c.rr(0,0,22,13,0x33233a,2);c.rr(1,1,20,11,0xe6cfa0,1);c.rect(2,1,18,1,0xf6e6be);c.rect(2,11,18,1,WOOD[2]);glyph(c,['...#.....#...','..##.....##..','.###########.','..##.....##..','...#.....#...'],4,4,0x7a5244)});
// ---- 판정 고리. 한가운데는 28.5, 게임이 구간의 각도만큼 채우고 돌린다
const R=25,T=7,polar=(c,m,f)=>{for(let y=0;y<c.h;y++)for(let x=0;x<c.w;x++){const d=Math.hypot(x-m,y-m),a=(Math.atan2(x-m,m-y)*180/Math.PI+360)%360,q=f(d,a);if(q!=null)c.px(x,y,...[].concat(q))}};
make('ring',58,58,c=>polar(c,28.5,(d,a)=>d>R+1.4||d<R-T-1.4?null:d>R+.5||d<R-T-.5?K.plum:d>R-.6?K.cream:d<R-T+.6?0xcbb49a:a%30<2?0x6b5470:d>R-3?0x5b4460:0x4d3a52));
const band=(id,hi,lo)=>make(id,58,58,c=>polar(c,28.5,d=>d>R-.6||d<R-T+.6?null:d>R-3?hi:lo));band('ring_zone',K.teal3,K.teal);band('ring_perfect',K.gold2,K.gold);
// 고리 안쪽의 시계. 색은 게임이 곱한다
make('ring_time',58,58,c=>polar(c,28.5,d=>d>15.4||d<12.4?null:0xffffff));
make('needle',66,66,c=>{polar(c,32.5,(d,a)=>d<R-.6&&d>R-T+.6&&a>334&&a<356?[K.hi,a>346?130:60]:null);for(let r=14;r<32;r++)for(const[x,k]of[[31,0],[32,1],[33,2],[34,0]]){const i=(Math.round(32.5-r)*66+x)*4;c.d[i+3]=0;c.px(x,Math.round(32.5-r),k===0||r===14||r===31?K.plum:k===1?K.white:K.red)}});
// ---- 상점 아이콘
const rodIcon=(c,P=[0xefcb8c,0xa8744c,0xef8a5c,0x9a3f4a],marks)=>{for(let k=0;k<=60;k++){const t=k/60,x=4+t*15,y=19-t*16+t*t*2,g=t<.3;c.px(x,y,g?P[2]:marks&&Math.floor(t*18)%4===3?P[1]:P[0]);if(t<.7)c.px(x+1,y,g?P[3]:P[1])}for(let j=0;j<4;j++)for(let i=0;i<4;i++)if(!(i%3===0&&j%3===0))c.px(9+i,16+j,i+j<3?0xe8dcf4:K.lil2)};
const icon=(id,f)=>make(id,24,24,c=>{c.rr(0,0,24,24,K.navy,2);f(c)});
RODS.forEach((P,i)=>icon('icon_rod_'+i,c=>rodIcon(c,P??undefined,i===3)));
icon('icon_damage',c=>{rodIcon(c);for(const[x,y]of[[17,8],[21,7],[20,10],[16,2]])c.rect(x,y,1,2,K.gold);c.rect(20,1,2,1,K.gold2);c.rect(13,3,2,1,K.gold2)});
icon('icon_reel',c=>{polar(c,11.5,(d,a)=>d>10.4||d<4.6?null:d>9.6||d<5.4?K.cream:a>20&&a<48?K.gold:a>48&&a<104?K.teal:0x5b4460);for(let r=3;r<12;r++){c.px(11,12-r,K.white);c.px(12,12-r,K.red)}});
icon('icon_sight',c=>{polar(c,11.5,(d,a)=>d>10.4||d<4.6?null:d>9.6||d<5.4?K.cream:a>330||a<30?K.gold:a>270||a<90?K.teal:0x5b4460);for(const s of[-1,1])for(let k=0;k<3;k++)c.rect(11.5+s*(8-k)-.5+(s>0?0:0),17-k,1,1+2*k,K.gold2)});
icon('icon_tank',c=>{c.rect(3,5,18,14,TRIM[2]);c.rect(3,5,18,1,TRIM[3]);c.rect(3,18,18,1,TRIM[0]);c.rect(4,7,16,10,WA[3]);c.rect(4,7,16,2,WA[5]);c.rect(4,12,16,3,WA[2]);c.rect(4,15,16,2,SAND[2]);c.rect(9,10,5,3,0xf4a23c);c.rect(10,9,3,1,0xf8bd45);c.px(8,10,0xea9238);c.px(8,12,0xea9238);c.px(7,9,0xea9238);c.px(7,13,0xea9238);c.px(13,11,K.plum);for(const[y,x]of[[14,17],[13,17],[12,18],[11,17]])c.px(x,y,LEAF[3])});
// ---- 수조 소품
make('prop_weed',16,26,c=>{for(const[x,h,s]of[[4,18,1],[8,25,3],[12,14,5]])for(let k=0;k<h;k++){const q=x+Math.round(Math.sin(k/4+s)*1.5),y=25-k;c.px(q,y,LEAF[3]);c.px(q+1,y,LEAF[1]);if(k<h-2){if(k%4===1){c.px(q-1,y,LEAF[4]);c.px(q-2,y-1,LEAF[3])}if(k%4===3){c.px(q+2,y,LEAF[2]);c.px(q+3,y-1,LEAF[2])}}}});
const PINK=[0x5a2a3c,0xb35a6e,0xdc8279,0xf2b294,0xfbdcb6];
make('prop_coral',22,22,c=>{const br=(x,y,a,l,w,d)=>{for(let k=0;k<l;k++){x+=Math.cos(a+Math.sin(k/3+d)*.2);y-=Math.sin(a+Math.sin(k/3+d)*.2);for(let i=0;i<w;i++)c.px(x+i,y,i===0?PINK[3]:i<w-1?PINK[2]:PINK[1])}if(d<2){br(x,y,a+.65,l*.72,Math.max(2,w-1),d+1);br(x,y,a-.6,l*.78,Math.max(2,w-1),d+1)}else c.px(x,y-1,PINK[4])};br(9.5,20,1.57,7,3,0);br(8,16,2.5,4,2,1);inline(c,PINK[0])});
make('prop_pot',16,16,c=>{mass(c,shapeCurve([[4,4],[1,9],[4,15],[11,15],[14,9],[11,4]],{closed:true}),[0x5a2a3c,...TRIM],{s:4});c.rect(3,2,10,3,TRIM[2]);c.rect(3,2,10,1,TRIM[3]);c.rect(3,1,10,1,0x5a2a3c);c.rect(2,2,1,3,0x5a2a3c);c.rect(13,2,1,3,0x5a2a3c);c.rect(5,3,6,1,0x3a2530);c.rect(3,8,10,1,K.cream2);for(let i=0;i<5;i++)c.px(4+i*2,10,K.cream2)});
make('prop_bubbler',14,28,c=>{mass(c,shapeEllipse(7,25,6.5,3.6),STONE,{s:3});c.rect(5,21,4,1,STONE[0]);c.rect(5,22,4,1,0x192236);for(const[x,y,r]of[[7,18,1],[5,14,2],[9,10,2],[6,5,2.6],[10,2,1.4]])for(let a=0;a<28;a++){const t=a/28*6.283;c.px(x+Math.cos(t)*r,y+Math.sin(t)*r,t>3.2&&t<5?WA[6]:WA[5])}});
make('prop_chest',24,18,c=>{const B=0x3a2530;c.rr(0,0,24,18,B,2);board(c,1,1,22,6,3);board(c,1,8,22,9,5);c.rect(1,1,22,1,WOOD[5]);c.rect(1,7,22,1,B);for(const x of[3,18])for(let y=1;y<17;y++){if(y===7)continue;c.px(x,y,SAND[3]);c.px(x+1,y,SAND[2]);c.px(x+2,y,SAND[0])}c.rect(10,5,4,5,B);c.rect(11,6,2,3,K.gold);c.px(11,6,K.gold2)});
make('prop_lamp',14,24,c=>{const s=o=>({...o,n:.3});mass(c,shapePoly([7,0,13.5,7,0.5,7]),STONE,s({s:2}));c.rect(2,7,10,7,STONE[0]);c.rect(3,7,8,6,STONE[2]);c.rect(4,8,6,5,STONE[1]);c.rect(5,8,4,5,0xffd264);c.rect(6,9,2,3,0xfffbe0);mass(c,shapeRect(1,13,12,3),STONE,s({s:5}));c.rect(4,16,6,5,STONE[0]);c.rect(5,16,4,5,STONE[2]);c.rect(5,16,1,5,STONE[3]);mass(c,shapeRect(1,20,12,4),STONE,s({s:7}));for(const[x,y]of[[2,20],[3,20],[10,13],[11,13],[11,14]])c.px(x,y,LEAF[3])});
make('prop_arch',28,26,c=>{mass(c,shapeCurve([[3.5,26],[3.5,13],[8,5.5],[14,3.5],[20,5.5],[24.5,13],[24.5,26]],{width:6.4}),STONE,{s:8,n:.34});for(const[x,y]of[[1,18],[2,18],[3,18],[4,18],[5,18],[22,19],[23,19],[24,19],[25,19],[26,19],[7,9],[6,8],[5,7],[20,8],[21,7],[22,6],[13,5],[13,6],[13,4]])c.px(x,y,STONE[1]);for(const[x,y]of[[8,2],[9,2],[9,1],[10,1],[11,1],[1,24],[2,24],[2,23]])c.px(x,y,LEAF[3])});
make('prop_house',24,26,c=>{const D=0x5a2a3c;c.rect(3,11,18,15,D);for(let y=11;y<25;y++)for(let x=4;x<20;x++)c.px(x,y,x<7?0xfbf1cc:x>16?0xd6ae7c:noise(x/3,y,4)>.66?0xe2cf8e:0xf0d9a0);for(let y=1;y<13;y++){const w=y;for(let x=12-w;x<12+w;x++){const e=x===12-w||x===11+w||y===12;c.px(x,y,e?D:y%3===0?TRIM[1]:x<12?TRIM[3]:TRIM[2])}}c.rect(11,0,2,1,D);c.rr(9,17,6,9,D,1);c.rect(10,18,4,8,0x80543f);c.rect(10,18,1,8,0xa8744c);c.px(12,22,K.gold);for(const x of[5,16]){c.rect(x,16,3,4,D);c.rect(x,17,3,2,WA[5])}c.rect(3,25,18,1,D);for(const[x,y]of[[4,24],[5,24],[4,23],[18,24],[19,24]])c.px(x,y,LEAF[2])});
