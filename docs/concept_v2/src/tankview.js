// 아쿠아리움 팝업의 빈 수조. aqua.js에서 소품으로 파는 것(아치, 산호, 수초, 상자)을 뺀 배경이다.
import { createApp, setFrame, bakeScene, buildPalette, registerPalette, sheetEnv, paintSurface, patternOf, formFlat, formRound, formRelief, shapeRect, shapeCurve, shapePoly, shapeEllipse, shapeEdge } from './engine/pixelcore.js';
import { noise, rnd } from './kit.mjs';
const W=248,H=120;setFrame(W,H);
const WA=[0x16203c,0x1c2e54,0x24426c,0x2f5c84,0x40799a,0x5b98ab,0x84b9b9,0xb9d9c4,0xe6f0cf],SAND=[0x43303f,0x7a5560,0xa67c72,0xcaa283,0xe3c698,0xf3e3b6,0xfbf3d2],ROCK=[0x26233c,0x3f3a5c,0x5d567c,0x7f7899,0xa5a0b0,0xcfc8c0],PL=[0x16323c,0x1f4c48,0x34704f,0x5b9457,0x92b862,0xcad67e],PK=[0x4a2744,0x7d3c5c,0xb35a6e,0xdc8279,0xf2b294,0xfbdcb6],WOOD=[0x2d2020,0x4c3230,0x72503e,0x9a7049,0xc99a5e,0xf0cc86];
registerPalette('aq',buildPalette({ramps:[WA,SAND,ROCK,PL,PK,WOOD]}));
const M=(ramp,{contrast=1.4,...o}={})=>({ramp,light:{ramp:true,contrast},occ:0,...o});
function paint(ctx){const pb=ctx.layers.play;const put=(R,x,y,i,z=.5)=>{pb.brush({z,occ:0,mat:{ramp:R,contrast:1.1}}).put(Math.round(x),Math.round(y),R[Math.max(0,Math.min(R.length-1,i))])};
 for(let y=0;y<H;y++)for(let x=0;x<W;x++){let v=5.4-y/H*4.3+(noise(x/30,y/10,3)-.5)*1.1;for(const[a,w,s]of[[34,13,.42],[92,20,.36],[150,12,.3],[204,18,.26]]){const c=a+y*s,d=Math.abs(x-c)/(w*(.6+y/H*.7));if(d<1&&noise(x/5-y*s/5,2,7)>.3)v+=(1-y/H)*1.25*(d<.55?1:.5)}put(WA,x,y,Math.floor(v),.7)}
 for(let x=0;x<W;x++){const y=3+Math.round(Math.sin(x/11)*1.2+Math.sin(x/29)*1.4);for(let k=0;k<3;k++)put(WA,x,y+k,k===0?8:k===1?7:6,.6);for(let k=0;k<y;k++)put(WA,x,k,7,.6)}
 const blob=(cx,cy,rx,ry,R,b,s,z,p)=>{const S=shapeEdge(shapeEllipse(cx,cy,rx,ry),{kind:'chip',amp:2,cell:6,seed:s});paintSurface(pb,S,formRelief({shape:S,round:Math.min(rx,ry)*.8,seed:s,bumps:[[.08,3]]}),M(R,{body:b,...(p?{pattern:p}:{}),wear:.2}),{z})};
 // far rocks and weed, in the water's tones
 for(const[x,y,rx,ry,s]of[[24,96,24,22,1],[66,104,22,13,2],[214,92,32,28,3],[172,106,20,12,4]]){const S=shapeEdge(shapeEllipse(x,y,rx,ry),{kind:'chip',amp:3,cell:8,seed:s});for(let j=0;j<S.h;j++)for(let i=0;i<S.w;i++)if(S.m[j*S.w+i])put(WA,i+S.x,j+S.y,noise((i+S.x)/8,(j+S.y)/5,s)>.6?2:1,.65)}
 const weed=(x,y,h,R,s,z=.42,w=3,far)=>{for(let k=0;k<h;k++){const q=k/h,X=x+Math.sin(k/9+s)*3.2*q+Math.sin(s*7)*8*q*q,ww=w*(1-q*.8);for(let i=-ww;i<=ww;i++)put(R,X+i,y-k,far??(i<-ww*.2?4:i<ww*.4?3:2)-(q<.2?1:0),z);if(!far&&k%6===2){const d=(k/6&1)?1:-1;for(let i=0;i<8;i++){const t=Math.sin((i+1)/9*3.14)*2.1;for(let j=-t;j<=t;j++)put(R,X+d*(ww*.5+i),y-k-i*.75+j,j<0?4:j<1?3:2,z)}}}};
 for(let i=0;i<7;i++)weed(12+i*36+rnd(i,1,1)*16,108,22+rnd(i,2,1)*28,WA,i*2,.63,2,2);
 // sand
 const sand=shapeCurve([[-10,106],[34,101],[80,106],[132,102],[190,107],[258,101],[258,130],[-10,130]],{closed:true});for(let y=0;y<sand.h;y++)for(let x=0;x<sand.w;x++)if(sand.m[y*sand.w+x]){const X=x+sand.x,Y=y+sand.y,top=!(y&&sand.m[(y-1)*sand.w+x]);let i=top?5:4-Math.floor((Y-103)/10);if(noise(X/7,Y/1.7,4)>.68)i+=1;if(noise(X/9,Y/1.7,14)>.72)i-=1;if(rnd(X>>1,Y,3)>.992)i=6;put(SAND,X,Y,i,.5)}
 // rocks at the edges only: the middle is the player's to furnish
 blob(224,103,19,12,ROCK,3,5,.47);blob(239,108,13,9,ROCK,2,6,.46);blob(205,109,8,5,ROCK,3,8,.45);blob(11,109,15,8,ROCK,2,9,.46);
}
const scene=(app)=>({camera:{x:0,y:0},enter(){const b=bakeScene({seed:3,view:[W,H],size:[W,H],layers:[{name:'play',z:.5,parallax:1}],stages:[{name:'all',paint}]});const E=sheetEnv({key:[-.4,-.8]});app.renderer.setEnvironment({palette:'aq',...E,ambient:{...(E.ambient||{}),near:[.8,.88,.98],far:[.8,.88,.98]},sun:{...(E.sun||{}),intensity:.4}});app.setLayers(b)},render(){},time(){},inspect:()=>({warnings:[]}),boxes:()=>[]});
const app=await createApp({canvas:document.getElementById('view'),width:W,height:H,seed:1,scenes:{main:scene},initial:'main'});app.start();
