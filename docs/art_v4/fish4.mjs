// 물고기 12종: 작은 것(연못 그림자, 양동이, 도감)과 큰 것(낚은 카드). node fish4.mjs <출력 폴더>. UI에 쓰므로 노멀맵은 없다
import {FISH} from './fishes.mjs';import {savePng} from './png.mjs';import fs from 'node:fs';
const OUT=process.argv[2]??'out';fs.mkdirSync(OUT,{recursive:true});const EDGE=0x3a2530;
const N={minnow:[14,34],crucian:[16,40],bluegill:[16,40],carp:[20,50],trout:[20,50],catfish:[21,52],mandarin:[20,50],salmon:[20,54],eel:[20,54],sturgeon:[21,58],goldkoi:[20,52],moonwhale:[21,58]};
const draw=(k,s)=>{const p=FISH[k](s).pb;let a=1e9,b=1e9,c=-1,d=-1;for(let y=0;y<p.h;y++)for(let x=0;x<p.w;x++)if(p.has(x,y)){a=Math.min(a,x);b=Math.min(b,y);c=Math.max(c,x);d=Math.max(d,y)}return{p,x:a,y:b,w:c-a+1,h:d-b+1}};
for(const[k,ws]of Object.entries(N))ws.forEach((w,i)=>{let q;for(let s=w*1.4;s>w*.4;s-=.25){q=draw(k,s);if(q.w<=w)break}
 // 다른 그림처럼 짙은 갈색 한 줄을 두른다
 const W=q.w+2,H=q.h+2,o=new Uint8Array(W*H*4),at=(x,y)=>q.p.has(x+q.x-1,y+q.y-1),fat=(x,y)=>at(x,y)&&[[0,0],[-1,0],[0,-1],[-1,-1]].some(([a,b])=>at(x+a,y+b)&&at(x+a+1,y+b)&&at(x+a,y+b+1)&&at(x+a+1,y+b+1)); // 수염처럼 가는 곳에는 선을 두르지 않는다
 for(let y=0;y<H;y++)for(let x=0;x<W;x++){const j=(y*W+x)*4,c=at(x,y)?q.p.colorAt(x+q.x-1,y+q.y-1):fat(x-1,y)||fat(x+1,y)||fat(x,y-1)||fat(x,y+1)?EDGE:null;if(c==null)continue;o[j]=c>>16;o[j+1]=c>>8&255;o[j+2]=c&255;o[j+3]=255}
 savePng(`${OUT}/fish_${k}${i?'_big':''}.png`,W,H,o)});
