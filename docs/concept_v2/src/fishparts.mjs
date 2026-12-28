import {FISH} from './fishes.mjs';import {Cv} from './cv.mjs';import {bounds,crop,OUT} from './parts.mjs';
// 이름: [수조와 연못에 쓰는 폭, 카드에 쓰는 폭]
const N={minnow:[22,56],crucian:[26,66],bluegill:[26,66],carp:[34,84],trout:[34,84],catfish:[36,88],mandarin:[34,84],salmon:[38,96],eel:[38,92],sturgeon:[46,112],goldkoi:[36,90],moonwhale:[36,114]};
/** 다시 줄이거나 늘리지 않고, 여백을 뺀 폭이 맞는 크기로 그린다 */
const draw=(k,s)=>{const p=FISH[k](s).pb,c=new Cv(p.w,p.h);c.spr(p,0,0);return crop(c,...bounds(c))};
for(const[k,ws]of Object.entries(N))ws.forEach((w,i)=>{let best;for(let s=w*1.3;s>w*.5;s-=.5){const c=draw(k,s);if(c.w<=w){best=c;break}}best.save(`${OUT}/fish_${k}${i?'_big':''}.png`);console.log(k,i?'big':'',best.w+'x'+best.h)});
