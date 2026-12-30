// 물고기 27종: 작은 것(연못 그림자, 양동이, 도감)과 큰 것(낚은 카드). node fish4.mjs <출력 폴더>. UI에 쓰므로 노멀맵은 없다
import {FISH as F1} from './fishes.mjs';import {FISH2} from './fishes5.mjs';import {savePng} from './png.mjs';import fs from 'node:fs';
const OUT=process.argv[2]??'out';fs.mkdirSync(OUT,{recursive:true});const EDGE=0x3a2530,FISH={...F1,...FISH2};
// [작은 것, 큰 것]의 폭. 큰 것은 실제 크기를 따른다: 29 * (평균 cm / 8)^0.34. 그대로 비례하면 100배 넘게 벌어져 줄였다
const N={minnow:[14,34],crucian:[16,44],bluegill:[16,39],carp:[20,58],trout:[20,53],catfish:[21,59],mandarin:[20,50],salmon:[20,63],eel:[20,63],sturgeon:[21,78],goldkoi:[20,61],moonwhale:[21,89],
 clownfish:[15,32],bluetang:[17,42],puffer:[17,50],lionfish:[21,47],shark:[22,116],smelt:[15,33],cod:[20,65],char:[20,59],icedragon:[22,52],narwhal:[23,115],lanternfish:[15,31],hatchetfish:[15,29],anglerfish:[19,59],oarfish:[23,122],abyssdragon:[23,133]};
const draw=(k,s)=>{const p=FISH[k](s).pb;let a=1e9,b=1e9,c=-1,d=-1;for(let y=0;y<p.h;y++)for(let x=0;x<p.w;x++)if(p.has(x,y)){a=Math.min(a,x);b=Math.min(b,y);c=Math.max(c,x);d=Math.max(d,y)}return{p,x:a,y:b,w:c-a+1,h:d-b+1}};
for(const[k,ws]of Object.entries(N))ws.forEach((w,i)=>{let q;for(let s=w*1.4;s>w*.4;s-=.25){q=draw(k,s);if(q.w<=w)break}
 // 다른 그림처럼 짙은 갈색 한 줄을 두른다
 const W=q.w+2,H=q.h+2,o=new Uint8Array(W*H*4),at=(x,y)=>q.p.has(x+q.x-1,y+q.y-1),fat=(x,y)=>at(x,y)&&[[0,0],[-1,0],[0,-1],[-1,-1]].some(([a,b])=>at(x+a,y+b)&&at(x+a+1,y+b)&&at(x+a,y+b+1)&&at(x+a+1,y+b+1)); // 수염처럼 가는 곳에는 선을 두르지 않는다
 for(let y=0;y<H;y++)for(let x=0;x<W;x++){const j=(y*W+x)*4,c=at(x,y)?q.p.colorAt(x+q.x-1,y+q.y-1):fat(x-1,y)||fat(x+1,y)||fat(x,y-1)||fat(x,y+1)?EDGE:null;if(c==null)continue;o[j]=c>>16;o[j+1]=c>>8&255;o[j+2]=c&255;o[j+3]=255}
 savePng(`${OUT}/fish_${k}${i?'_big':''}.png`,W,H,o)});
