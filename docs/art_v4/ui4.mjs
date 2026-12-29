// 창, 단추, 아이콘, 싸움 HUD: node ui4.mjs <출력 폴더>. 조명을 받지 않으므로 색만 굽는다
import {PixelBuf} from './engine/pixelcore.js';import {savePng} from './png.mjs';import fs from 'node:fs';import {FISH} from './fishes.mjs';
const OUT=process.argv[2]??'out';fs.mkdirSync(OUT,{recursive:true});
const K={ink:0x3a2530,wood:0x764b45,woodD:0x553639,woodL:0x966150,woodH:0xb58262,cream:0xf4e6c8,cream2:0xe3cda6,cream3:0xc9a983,red:0xc7504a,redL:0xe98a72,gold:0xf0a23c,goldL:0xffd768,goldD:0xb9722f,teal:0x3f9488,tealL:0x6fc4ac,tealD:0x2c6b69,mauve:0x504b81,mauveL:0x7a74ad,slot:0xd3b48b,slotD:0xb08e69,lock:0x9a7f68,white:0xfff9e6,iron:0x9a9fae,ironD:0x50505f,ironL:0xc6ccd4};
class C{constructor(w,h){this.b=new PixelBuf(w,h);this.w=w;this.h=h;this.a=new Map();this.b.brush({z:.5})}
 px(x,y,c,a){x=Math.round(x);y=Math.round(y);if(x<0||y<0||x>=this.w||y>=this.h)return;this.b.put(x,y,c);if(a!=null)this.a.set(y*this.w+x,a);else this.a.delete(y*this.w+x)}
 rect(x,y,w,h,c){for(let j=0;j<h;j++)for(let i=0;i<w;i++)this.px(x+i,y+j,c)}
 rr(x,y,w,h,c,r=1){for(let j=0;j<h;j++)for(let i=0;i<w;i++){const u=Math.min(i,w-1-i),v=Math.min(j,h-1-j);if(u+v>=r)this.px(x+i,y+j,c)}}
 art(x,y,rows,map){rows.forEach((r,j)=>[...r].forEach((k,i)=>k!=='.'&&this.px(x+i,y+j,map[k])))}
 save(id){const o=new Uint8Array(this.w*this.h*4);for(let y=0;y<this.h;y++)for(let x=0;x<this.w;x++)if(this.b.has(x,y)){const c=this.b.colorAt(x,y),j=(y*this.w+x)*4;o[j]=c>>16;o[j+1]=c>>8&255;o[j+2]=c&255;o[j+3]=this.a.get(y*this.w+x)??255}savePng(`${OUT}/${id}.png`,this.w,this.h,o)}}
const make=(id,w,h,f)=>{const c=new C(w,h);f(c);c.save(id)};
// ---- 창. 위 14px가 제목 줄이다. 늘어나도 나무결이 이어지게 가장자리만 꾸민다
const win=(id,bar)=>make(id,24,30,c=>{c.rr(0,0,24,30,K.ink,2);c.rr(1,1,22,28,K.wood,1);c.rect(2,1,20,1,K.woodH);c.rect(1,2,1,26,K.woodL);c.rect(22,2,1,26,K.woodD);c.rect(2,28,20,1,K.woodD);
 c.rect(2,2,20,11,bar[0]);c.rect(2,2,20,1,bar[1]);c.rect(2,12,20,1,bar[2]);c.rect(1,13,22,1,K.ink);c.rect(3,14,18,13,K.cream);c.rect(3,14,18,1,K.cream3);c.rect(3,26,18,1,K.cream2);c.rect(2,14,1,13,K.ink);c.rect(21,14,1,13,K.ink);c.rect(3,27,18,1,K.ink);
 for(const[x,y]of[[2,28],[21,28]])c.px(x,y,K.gold)});
win('ui_window',[K.wood,K.woodH,K.woodD]);win('ui_window_card',[K.gold,K.goldL,K.goldD]);
const btn=(id,P)=>make(id,12,12,c=>{c.rr(0,0,12,12,K.ink,1);c.rect(1,1,10,10,P[0]);c.rect(1,1,10,1,P[1]);c.rect(1,9,10,2,P[2])});
btn('ui_button',[K.cream2,K.white,K.cream3]);btn('ui_button_gold',[K.gold,K.goldL,K.goldD]);btn('ui_button_go',[K.teal,K.tealL,K.tealD]);btn('ui_button_off',[K.slotD,K.slot,K.lock]);btn('ui_button_on',[K.red,K.redL,0x8f3440]);
make('ui_tab',12,12,c=>{c.rr(0,0,12,12,K.ink,1);c.rect(1,1,10,11,K.cream3);c.rect(1,1,10,1,K.cream2)});make('ui_tab_on',12,12,c=>{c.rr(0,0,12,12,K.ink,1);c.rect(1,1,10,11,K.red);c.rect(1,1,10,1,K.redL)});
make('ui_row',12,12,c=>{c.rr(0,0,12,12,K.cream3,1);c.rect(1,1,10,10,K.cream2)});
const slot=(id,b,f,s)=>make(id,12,12,c=>{c.rr(0,0,12,12,b,1);c.rect(1,1,10,10,f);c.rect(1,1,10,1,s);c.rect(1,1,1,10,s)});
slot('ui_slot',K.woodD,K.slot,K.slotD);slot('ui_slot_on',K.red,K.white,K.cream2);slot('ui_slot_locked',K.lock,0xb79d83,0xa88d74);
// 게임이 등급색을 곱한다
make('ui_badge',12,12,c=>{c.rr(0,0,12,12,0x9c9c9c,2);c.rr(1,1,10,10,0xffffff,1)});
make('px',4,4,c=>c.rect(0,0,4,4,0xffffff));
make('icon_lock',7,8,c=>c.art(0,0,['..###..','.#...#.','.#...#.','#######','###.###','###.###','#######','.#####.'],{'#':K.lock}));
make('btn_close',9,9,c=>{c.rr(0,0,9,9,K.ink,1);c.rect(1,1,7,7,K.red);c.rect(1,1,7,1,K.redL);for(let k=0;k<5;k++){c.px(2+k,2+k,K.white);c.px(6-k,2+k,K.white)}});
make('coin',9,9,c=>{c.rr(0,0,9,9,K.ink,3);c.rr(1,1,7,7,K.gold,2);c.rect(3,1,3,1,K.goldL);c.rect(1,3,1,3,K.goldL);c.rect(4,3,1,3,K.goldD)});
// ---- 흙 위의 메뉴 단추 (10x10)
const hud=(id,rows,map)=>make(id,10,10,c=>{c.rr(0,0,10,10,K.ink,1);c.rect(1,1,8,8,K.cream2);c.rect(1,1,8,1,K.white);c.rect(1,8,8,1,K.cream3);c.art(2,2,rows,map)});
const M={'#':K.woodD,o:K.wood,g:K.gold,r:K.red,i:K.ironD,l:K.iron,w:K.white,t:K.teal};
hud('hud_bucket',['.####.','#....#','iiiiii','.llll.','.llll.','.iiii.'],M);hud('hud_dex',['......','##.##.','#w#w#.','#w#w#.','#w#w#.','.#.#..'].map(r=>r),M);hud('hud_shop',['rwrwrw','rwrwrw','#....#','#.##.#','#.##.#','######'],M);hud('hud_settings',['.rr...','######','......','...rr.','######','......'],M);hud('hud_hide',['......','......','......','......','######','######'],M);
// ---- 상점 아이콘 (20x20)
const icon=(id,f)=>make(id,20,20,c=>{c.rr(0,0,20,20,K.ink,1);c.rect(1,1,18,18,K.mauve);c.rect(1,1,18,1,K.mauveL);f(c)});
const RODS=[[0x966150,0xb58262,0x764b45],[0xb8434f,0xe07a6c,0x6b4a5a],[0x4f9ab0,0x9adbd6,0x3f5890],[0xe6dcc0,0x9a7058,0x7a5144],[0xe0a63a,0xffe28a,0x8a4f9c]];
const rod=(c,[a,b,g])=>{for(let k=0;k<=40;k++){const t=k/40,x=3+t*13,y=16-t*13+t*t*1.5;c.px(x,y,t<.28?g:Math.round(k/3)%3===0?b:a);if(t<.5)c.px(x+1,y,t<.28?g:a)}c.rect(7,13,3,3,K.iron);c.px(7,13,K.ironL);c.px(9,15,K.ironD);for(let y=5;y<11;y++)c.px(16,y,K.white)};
RODS.forEach((p,i)=>icon('icon_rod_'+i,c=>rod(c,p)));
icon('icon_damage',c=>{rod(c,RODS[0]);for(const[x,y]of[[14,2],[17,5],[12,5]]){c.px(x,y,K.goldL);c.px(x,y+1,K.gold);c.px(x+1,y,K.gold)}});
const pol=(c,m,f)=>{for(let y=0;y<c.h;y++)for(let x=0;x<c.w;x++){const d=Math.hypot(x-m,y-m),a=(Math.atan2(x-m,m-y)*180/Math.PI+360)%360,q=f(d,a);if(q!=null)c.px(x,y,...[].concat(q))}};
icon('icon_reel',c=>{pol(c,9.5,(d,a)=>d>8||d<4?null:d>7?K.cream:a>30&&a<60?K.gold:a>60&&a<110?K.teal:K.ink);for(let r=2;r<9;r++){c.px(9,10-r,K.white);c.px(10,10-r,K.red)}});
icon('icon_sight',c=>pol(c,9.5,(d,a)=>d>8||d<4?null:d>7?K.cream:a>325||a<35?K.gold:a>250||a<110?K.teal:K.ink));
icon('icon_bucket',c=>{c.art(4,3,['..#######...','.#.......#..','#.........#.','LLLLLLLLLLL.','LttttttttlL.','.lllllllll..','.iiiiiiiii..','.lllllllll..','..lllllll...','..iiiiiii...','..lllllll...','...lllll....'],{'#':K.ironD,L:K.ironL,l:K.iron,i:0x72748a,t:0x4f86a8});for(const[x,y]of[[14,14],[15,13],[15,14],[16,14],[15,15]])c.px(x,y,K.goldL)});
// ---- 싸움 HUD. 고리 한가운데는 23, 게임이 구간의 각도만큼 채우고 돌린다
const R=20.6,T=6;
make('ring',47,47,c=>pol(c,23,(d,a)=>d>R+1.5||d<R-T-1.5?null:d>R+.5||d<R-T-.5?K.ink:d>R-.6?K.cream2:d<R-T+.6?K.woodL:a%30<3?0x6d5a86:d>R-3?0x4a4270:0x3f3861));
const band=(id,hi,lo)=>make(id,47,47,c=>pol(c,23,d=>d>R-.7||d<R-T+.6?null:d>R-3?hi:lo));band('ring_zone',K.tealL,K.teal);band('ring_perfect',K.goldL,K.gold);
make('ring_time',47,47,c=>pol(c,23,d=>d>12.6||d<10.4?null:0xffffff));
// 바늘은 가늘어야 완벽 구간을 가리지 않는다. 폭 3px은 판정의 여유(좌우 4도)와 같다
make('needle',55,55,c=>{for(let r=12;r<27;r++)for(const[x,k]of[[26,0],[27,1],[28,0]])c.px(x,27-r,k===0||r===12||r===26?K.ink:r>21?K.red:K.white)});
make('fight_plate',60,19,c=>{c.rr(0,0,60,19,K.ink,2);c.rr(1,1,58,17,K.wood,1);c.rect(2,1,56,1,K.woodH);c.rect(2,2,56,15,K.cream);c.rect(2,2,56,1,K.cream3)});
make('bite',11,15,c=>{c.rr(0,0,11,12,K.ink,2);c.rr(1,1,9,10,K.cream,1);for(let k=0;k<3;k++)c.rect(3+k,12+k,5-2*k,1,K.ink);c.rect(4,11,3,1,K.cream);c.px(5,12,K.cream);c.rect(5,2,2,5,K.red);c.rect(5,8,2,2,K.red)});
