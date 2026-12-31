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
// ---- 월드 지도
const h2=(x,y,s)=>{let n=Math.imul(x,374761393)+Math.imul(y,668265263)+Math.imul(s,1274126177)|0;n=Math.imul(n^(n>>>13),1274126177);return((n^(n>>>16))>>>0)/4294967296};
hud('hud_map',['.#rr..','.#rrr.','.#rr..','.#....','.#....','###...'],M);
const PATH=[[34,59],[94,37],[154,61],[214,35],[274,59]],SW=312,SH=94; // 월드 칸의 가운데. 씬의 칸 자리와 같다. 마지막은 준비 중인 섬
make('map_back',208,96,c=>{c.rr(0,0,208,96,K.ink,2);c.rr(1,1,206,94,0x24507a,1)});
// 테두리 안에서 좌우로 움직이는 바다
make('map_sea',SW,SH,c=>{c.rect(0,0,SW,SH,0x2b5c86);for(let y=0;y<SH;y++)for(let x=0;x<SW;x++)if(Math.min(x,SW-1-x,y,SH-1-y)<4+Math.sin(x*.3+y*.4)*1.5)c.px(x,y,0x24507a);
 for(let q=0;q<9;q++)for(let p=0;p<17;p++)if(h2(p,q,4)>.45){const x=8+p*18+Math.round(h2(p,q,5)*10),y=8+q*10+Math.round(h2(p,q,6)*4);for(const[a,b]of[[0,1],[1,0],[2,0],[3,1],[4,1],[5,0],[6,0],[7,1]])c.px(x+a,y+b,0x4583a8)}
 for(let i=0;i<4;i++){const[a,b]=PATH[i],[p,q]=PATH[i+1];for(let k=0;k<=9;k++){const t=k/9,x=a+(p-a)*t,y=b+(q-b)*t+Math.sin(t*Math.PI)*(i%2?7:-7);c.rect(Math.round(x)-1,Math.round(y)-1,2,2,i<3?K.cream:0x7fa6bd);c.px(Math.round(x)-1,Math.round(y)+1,0x1d4268);c.px(Math.round(x),Math.round(y)+1,0x1d4268)}}
 const X=228,Y=80;c.rr(X-9,Y-9,19,19,0x1d4268,6);for(let k=0;k<7;k++){c.px(X,Y-k,k>4?K.red:K.cream);c.px(X,Y+k,K.cream2);c.px(X-k,Y,K.cream2);c.px(X+k,Y,K.cream2)}for(const[a,b]of[[1,1],[-1,1],[1,-1],[-1,-1],[2,2],[-2,2],[2,-2],[-2,-2]])c.px(X+a,Y+b,K.cream3)});
// 준비 중인 섬: 안개에 싸인 그림자와 물음표
make('map_soon',38,30,c=>{const E=(x,y,a,b,f)=>{for(let j=Math.floor(y-b);j<=y+b;j++)for(let i=Math.floor(x-a);i<=x+a;i++)if(((i-x)/a)**2+((j-y)/b)**2<1)c.px(i,j,typeof f==='function'?f(i,j):f)};
 E(18.5,21,17,6,0x3f7398);E(18.5,17,12,8,0x35506f);E(14,11,5,7,0x35506f);E(24,13,5,5,0x35506f);
 for(const[x,y,a,b]of[[8,21,7,3.6],[29,21,8,3.8],[19,23,10,3.6],[30,15,5,2.4],[6,15,4,2]]){E(x,y+1,a,b,0x8fabc4);E(x,y,a,b,0xc3d3e2);E(x-1,y-1,a*.6,b*.5,0xe6eef5)}
 const Q=['.###.','##.##','...##','..##.','..##.','.....','..##.'];for(const[a,b]of[[1,0],[-1,0],[0,1],[0,-1]])c.art(16+a,8+b,Q,{'#':0x1f3350});c.art(16,8,Q,{'#':K.goldL})});
/** 섬 그림: 물결 테두리 위에 땅을 얹는다. 외곽선 그림은 바깥으로 1px 넓힌 흰 실루엣이다 */
const island=(n,land,top,deco)=>{const c=new C(38,30),cx=18.5;for(let y=17;y<28;y++)for(let x=1;x<37;x++){const a=(x-cx)/17.5,b=(y-21)/6;if(a*a+b*b<1)c.px(x,y,b>.55||(x+y)%7===0?0x8fd0dc:0x5fb0cc)}
 for(let y=12;y<27;y++)for(let x=3;x<35;x++){const a=(x-cx)/14.5,b=(y-19)/5.4,d=a*a+b*b;if(d<1)c.px(x,y,b>.35?land[b>.7?0:1]:top[h2(x>>1,y,n)>.7?1:b<-.5?2:0])}deco(c);
 const E=new C(40,32),has=(x,y)=>c.b.has(x,y);const o=[];for(let y=0;y<30;y++)for(let x=0;x<38;x++)if(!has(x,y)&&(has(x-1,y)||has(x+1,y)||has(x,y-1)||has(x,y+1)))o.push([x,y]);for(const[x,y]of o)c.px(x,y,K.ink);
 for(let y=-1;y<31;y++)for(let x=-1;x<39;x++)if([[0,0],[1,0],[-1,0],[0,1],[0,-1],[1,1],[-1,1],[1,-1],[-1,-1]].some(([a,b])=>has(x+a,y+b)))E.px(x+1,y+1,0xffffff);c.save('map_world'+n);E.save('map_world'+n+'_outline')};
island(1,[0x5a3d3e,0x8a6250],[0x6a9a4c,0x93bd57,0xbcd66e],c=>{for(let y=17;y<22;y++)for(let x=15;x<28;x++){const a=(x-21)/6.5,b=(y-19)/2.4;if(a*a+b*b<1)c.px(x,y,y<18?0x8fbbd6:0x435f98)}c.rect(9,5,2,12,K.woodL);c.rect(11,5,5,1,K.woodL);c.rect(14,6,3,4,K.goldL);c.px(15,7,K.white);c.rect(12,17,8,1,K.woodH);c.rect(13,18,1,2,K.wood);c.rect(17,18,1,2,K.wood);for(const x of[26,28,30])c.rect(x,11+(x>>1)%2,1,6,0x47704a);c.rect(28,9,1,3,K.wood)});
island(2,[0xb5855a,0xd2a76c],[0xf4dfa6,0xe6c686,0xfdf2cc],c=>{for(let k=0;k<12;k++)c.rect(16+Math.round(Math.sin(k/5)*2),6+k,2,1,k%3?0xb88557:0x6b4636);for(const[a,b]of[[-7,2],[-5,-3],[0,-5],[5,-3],[7,2]])for(let k=0;k<=7;k++){const t=k/7;c.rect(Math.round(17+a*t),Math.round(6+b*t+t*t*3),2,1,k%2?0x5fae5c:0x9ed06a)}for(const[x,y,q]of[[26,16,0xf58aa0],[28,14,0xf58aa0],[27,17,0xd9566f],[29,16,0xd9566f],[28,17,0xd9566f],[9,19,0xffc06a],[8,18,0xffc06a],[10,18,0xe8893e]])c.rect(x,y,1,2,q)});
island(3,[0x667995,0x8296ae],[0xeaf5fa,0xcfe2ee,0xffffff],c=>{for(const[x,b,w,h]of[[22,18,7,15],[12,18,5,9]])for(let k=0;k<h;k++){const z=w*(1-k/h);for(let i=-z;i<=z;i++)c.px(x+i,b-k,k>h*.62?(i<0?0xffffff:0xdff0f8):i<-z*.2?0xb9e2f0:0x7fb8d6)}for(let k=0;k<3;k++)c.rect(28-k,14+k*2,3+k*2,2,k?0x4f8a86:0xffffff);c.rect(29,20,1,1,K.wood)});
island(4,[0x2b2450,0x4a3f80],[0x5a48a0,0x7d68c8,0x7ff0dc],c=>{for(const[x,b,w,h,l]of[[17,18,3,15,-2],[23,19,3,11,2],[11,19,2,7,-1]])for(let k=0;k<h;k++){const z=k>h-4?w*(h-k)/4:w,m=x+l*k/h;for(let i=-z;i<z;i++)c.px(m+i,b-k,i<-z*.3?0x8e7bf0:i<z*.4?0xc9bcff:0x5b48b8)}for(const[x,y]of[[28,8],[7,6],[31,13],[26,3]])for(const[a,b]of[[0,0],[1,0],[-1,0],[0,1],[0,-1]])c.px(x+a,y+b,a||b?0x9fb0ff:0xffffff);c.rect(28,17,1,3,0xb9aee0);c.rect(27,15,3,2,0x7ff0dc)});
make('map_here',9,12,c=>{c.rect(1,0,1,12,K.ink);c.rect(2,1,6,5,K.red);c.rect(2,1,6,1,K.redL);c.px(7,3,0,0);c.b.erase(7,3);c.rect(0,11,3,1,K.ink)});
// 도감 칸의 외곽선 (가운데가 빈 틀)
make('ui_outline',12,12,c=>{for(let y=0;y<12;y++)for(let x=0;x<12;x++){const u=Math.min(x,11-x),v=Math.min(y,11-y);if(Math.min(u,v)<2&&u+v>0)c.px(x,y,0xffffff)}});
// 낚시 포기: 낚시꾼 머리 위의 흰 깃발
make('hud_giveup',12,13,c=>c.art(0,0,['.###........','#oo####.###.','#owwwww#www#','#owwwwwwwww#','#owwwwwwwww#','#owwcccwwww#','#occ###cccc#','#o##...####.','#o#.........','#o#.........','#o#.........','#o#.........','.#..........'],{'#':K.ink,o:K.wood,w:K.white,c:K.cream3}));
hud('hud_orders',['......','######','##ww##','#wrrw#','#wwww#','######'],M);
// 메뉴 묶음 단추
hud('hud_menu',['######','......','######','......','######','......'],M);
// 도감 칸을 두르는 테두리 (칸과 같은 31x26): 바깥은 어둡게, 안쪽은 밝게
// 두께 4픽셀. 안팎 끝의 어두운 줄이 고를 때의 외곽선이나 칸 바탕과 섞이지 않게 나눈다
const medal=(id,f)=>make('medal_'+id,31,26,c=>{for(let y=0;y<26;y++)for(let x=0;x<31;x++){const u=Math.min(x,30-x),v=Math.min(y,25-y),d=Math.min(u,v);if(d<4&&u+v>0)c.px(x,y,f(d%3?1:0,x,y))}});
for(const[id,lo,mid,hi]of[['bronze',0x7a4527,0xd08850,0xf6c394],['silver',0x66708a,0xc3ccd9,0xffffff],['gold',0xa8641f,0xffc83a,0xfff3b0]])medal(id,(d,x,y)=>!d?lo:(x+y)%26<4?hi:mid);
const RAIN=[[0xa8323f,0xff6b6b],[0xb05a1c,0xffa64a],[0xa08a1c,0xffe45c],[0x2f8a44,0x6fe07a],[0x2a6fb0,0x5cc4ff],[0x5a48b0,0x9a8cff],[0xa03f96,0xff8ae0]];
medal('rainbow',(d,x,y)=>RAIN[Math.floor((x+y)/5.7)%7][d]);
// 의뢰 교체 단추. 기다리는 동안은 어두운 그림을 쓴다
const SWAP=['..#.....','.##.....','########','.##.....','.....##.','########','.....##.','.....#..'];
for(const[id,P,k]of[['btn_swap',[K.cream,K.white,K.cream3],K.tealD],['btn_swap_off',[K.lock,K.slotD,K.woodL],K.woodD]])make(id,12,12,c=>{c.rr(0,0,12,12,K.ink,1);c.rect(1,1,10,10,P[0]);c.rect(1,1,10,1,P[1]);c.rect(1,10,10,1,P[2]);c.art(2,2,SWAP,{'#':k})});
// 강화 아이콘: 판매가(동전과 오르는 화살표), 의뢰 칸(게시판)
icon('icon_sale',c=>{for(let y=0;y<20;y++)for(let x=0;x<20;x++){const d=Math.hypot(x-7.5,y-11.5);if(d<5.8)c.px(x,y,d>4.8?K.ink:d>3.6?K.goldL:K.gold)}c.rect(7,9,2,5,K.goldD);c.art(12,3,['..#..','.###.','#####','.###.','.###.','.###.','.###.'],{'#':K.tealL})});
icon('icon_board',c=>{c.rect(4,14,2,4,K.woodD);c.rect(14,14,2,4,K.woodD);c.rr(2,3,16,12,K.ink,1);c.rect(3,4,14,10,K.woodL);c.rect(3,4,14,1,K.woodH);for(const[x,y]of[[4,6],[11,5]]){c.rect(x,y,5,7,K.cream);c.rect(x+1,y+3,3,1,K.cream3);c.rect(x+1,y+5,3,1,K.cream3);c.rect(x+2,y,1,2,K.red)}});
// 강화 아이콘: 입질 시간(찌와 시계)
icon('icon_bait',c=>{c.rect(6,2,1,4,K.white);for(let y=0;y<20;y++)for(let x=0;x<20;x++){const d=Math.hypot(x-6.5,y-9);if(d<4.6)c.px(x,y,d>3.7?K.ink:y>9?K.white:x<6&&y<8?K.redL:K.red)}c.rect(6,14,1,3,K.ink);for(let y=0;y<20;y++)for(let x=0;x<20;x++){const d=Math.hypot(x-13,y-13);if(d<4.7)c.px(x,y,d>3.8?K.ink:K.cream)}c.rect(13,10,1,4,K.ink);c.rect(13,13,3,1,K.red)});
// ---- 소리 슬라이드 바의 손잡이
make('slider_knob',7,11,c=>{c.rr(0,0,7,11,K.ink,1);c.rect(1,1,5,9,K.cream2);c.rect(1,1,5,1,K.white);c.rect(1,8,5,2,K.cream3);c.rect(3,3,1,4,K.wood)});
// ---- 월드 이동의 물결. 가운데 160은 낚시터(140)보다 거품 두께만큼 넓고 양 끝 14가 이빨이다. wipe는 지우는 모양, wipe_crest는 그 가장자리의 거품
{const T=14,W=160+2*T,H=96,L=[14,9,13,7,14,10];const reach=y=>{const p=16,i=Math.floor(y/p),f=(y%p+.5)/p;return Math.round(L[i%6]*(1-Math.abs(2*f-1)))};
make('wipe',W,H,c=>{for(let y=0;y<H;y++){const r=reach(y);c.rect(T-r,y,160+2*r,1,0xffffff)}});
make('wipe_crest',W,H,c=>{for(let y=0;y<H;y++){const r=reach(y);for(let k=0;k<10;k++){const q=k<3?0xf4fdff:k<7?0x8fd6e8:0x3f8fb4;c.px(T-r+k,y,q);c.px(W-1-T+r-k,y,q)}}})}
