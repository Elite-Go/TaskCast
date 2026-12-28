import { createApp, setFrame, bakeScene, buildPalette, registerPalette, sheetEnv, paintSurface, patternOf, formFlat, formRound, formRelief, shapeRect, shapeCurve, shapePoly, shapeEllipse, shapeEdge } from './engine/pixelcore.js';
import { noise, rnd } from './kit.mjs';
const W=384,H=216;setFrame(W,H);
const WA=[0x16203c,0x1c2e54,0x24426c,0x2f5c84,0x40799a,0x5b98ab,0x84b9b9,0xb9d9c4,0xe6f0cf],SAND=[0x43303f,0x7a5560,0xa67c72,0xcaa283,0xe3c698,0xf3e3b6,0xfbf3d2],ROCK=[0x26233c,0x3f3a5c,0x5d567c,0x7f7899,0xa5a0b0,0xcfc8c0],PL=[0x16323c,0x1f4c48,0x34704f,0x5b9457,0x92b862,0xcad67e],PK=[0x4a2744,0x7d3c5c,0xb35a6e,0xdc8279,0xf2b294,0xfbdcb6],WOOD=[0x2d2020,0x4c3230,0x72503e,0x9a7049,0xc99a5e,0xf0cc86];
registerPalette('aq',buildPalette({ramps:[WA,SAND,ROCK,PL,PK,WOOD]}));
const M=(ramp,{contrast=1.4,...o}={})=>({ramp,light:{ramp:true,contrast},occ:0,...o});
function paint(ctx){const pb=ctx.layers.play;const put=(R,x,y,i,z=.5)=>{pb.brush({z,occ:0,mat:{ramp:R,contrast:1.1}}).put(Math.round(x),Math.round(y),R[Math.max(0,Math.min(R.length-1,i))])};
 for(let y=0;y<H;y++)for(let x=0;x<W;x++){let v=5.4-y/H*4.6+(noise(x/40,y/14,3)-.5)*1.1;for(const[a,w,s]of[[70,22,.42],[150,34,.36],[236,20,.3],[300,30,.26]]){const c=a+y*s,d=Math.abs(x-c)/(w*(.6+y/H*.7));if(d<1&&noise(x/5-y*s/5,2,7)>.3)v+=(1-y/H)*1.25*(d<.55?1:.5)}put(WA,x,y,Math.floor(v),.7)}
 for(let x=0;x<W;x++){const y=13+Math.round(Math.sin(x/11)*1.2+Math.sin(x/29)*1.4);for(let k=0;k<3;k++)put(WA,x,y+k,k===0?8:k===1?7:6,.6);for(let k=9;k<y;k++)put(WA,x,k,7,.6)}
 const blob=(cx,cy,rx,ry,R,b,s,z,p)=>{const S=shapeEdge(shapeEllipse(cx,cy,rx,ry),{kind:'chip',amp:2,cell:6,seed:s});paintSurface(pb,S,formRelief({shape:S,round:Math.min(rx,ry)*.8,seed:s,bumps:[[.08,3]]}),M(R,{body:b,...(p?{pattern:p}:{}),wear:.2}),{z})};
 // far rocks and weed, in the water's tones
 for(const[x,y,rx,ry,s]of[[40,170,34,30,1],[96,182,30,20,2],[330,166,46,40,3],[270,186,28,18,4]]){const S=shapeEdge(shapeEllipse(x,y,rx,ry),{kind:'chip',amp:3,cell:8,seed:s});for(let j=0;j<S.h;j++)for(let i=0;i<S.w;i++)if(S.m[j*S.w+i])put(WA,i+S.x,j+S.y,noise((i+S.x)/8,(j+S.y)/5,s)>.6?2:1,.65)}
 const weed=(x,y,h,R,s,z=.42,w=3,far)=>{for(let k=0;k<h;k++){const q=k/h,X=x+Math.sin(k/9+s)*3.2*q+Math.sin(s*7)*8*q*q,ww=w*(1-q*.8);for(let i=-ww;i<=ww;i++)put(R,X+i,y-k,far??(i<-ww*.2?4:i<ww*.4?3:2)-(q<.2?1:0),z);if(!far&&k%6===2){const d=(k/6&1)?1:-1;for(let i=0;i<8;i++){const t=Math.sin((i+1)/9*3.14)*2.1;for(let j=-t;j<=t;j++)put(R,X+d*(ww*.5+i),y-k-i*.75+j,j<0?4:j<1?3:2,z)}}}};
 for(let i=0;i<9;i++)weed(16+i*44+rnd(i,1,1)*20,190,40+rnd(i,2,1)*46,WA,i*2,.63,2,2);
 // sand
 const sand=shapeCurve([[-10,186],[50,178],[120,186],[200,181],[290,188],[394,178],[394,230],[-10,230]],{closed:true});for(let y=0;y<sand.h;y++)for(let x=0;x<sand.w;x++)if(sand.m[y*sand.w+x]){const X=x+sand.x,Y=y+sand.y,top=!(y&&sand.m[(y-1)*sand.w+x]);let i=top?5:4-Math.floor((Y-180)/14);if(noise(X/7,Y/1.7,4)>.68)i+=1;if(noise(X/9,Y/1.7,14)>.72)i-=1;if(rnd(X>>1,Y,3)>.992)i=6;put(SAND,X,Y,i,.5)}
 // rocks, arch
 blob(322,176,30,24,ROCK,3,5,.47);blob(350,184,24,18,ROCK,2,6,.46);blob(296,188,16,10,ROCK,3,8,.45);blob(30,186,24,15,ROCK,2,9,.46);
 {const A=shapeCurve([[196,190],[194,160],[204,138],[226,128],[248,138],[258,160],[256,190]],{width:t=>13+Math.sin(t*19)*1.4});paintSurface(pb,A,formRelief({shape:A,round:6,seed:3}),M(ROCK,{body:3,pattern:patternOf('courses',{cell:[13,8],seed:5}),wear:.4}),{z:.44});for(let i=0;i<34;i++){const a=3.3+rnd(i,1,8)*2.6;put(PL,226+Math.cos(a)*(33+rnd(i,3,8)*4),162+Math.sin(a)*(33+rnd(i,2,8)*4),3+(i&1),.43);put(PL,227+Math.cos(a)*(33+rnd(i,3,8)*4),162+Math.sin(a)*(33+rnd(i,2,8)*4),2,.43)}}
 // coral
 for(const[x,y,h,s]of[[70,190,34,1],[342,170,26,5]]){const br=(X,Y,a,l,w,d)=>{for(let k=0;k<l;k++){const q=a+Math.sin(k/6+d)*.25;X+=Math.cos(q);Y+=Math.sin(q);for(let i=-w;i<=w;i++)put(PK,X+i,Y,i<0?4:i<w?3:2,.41)}if(d<3){br(X,Y,a-.55,l*.62,Math.max(.5,w-.7),d+1);br(X,Y,a+.5,l*.68,Math.max(.5,w-.7),d+1)}else{put(PK,X,Y-1,5,.4)}};br(x,y,-1.57,h*.42,2.4,s*0)}
 weed(104,196,58,PL,1);weed(113,198,40,PL,3);weed(96,199,30,PL,5);weed(284,196,70,PL,2);weed(276,199,44,PL,7);weed(12,200,66,PL,4,.4,3);weed(372,202,58,PL,6,.4,3);weed(362,205,34,PL,9,.39,3);
 // treasure chest
 {const x=150,y=180;let S=shapeRect(x,y+8,32,15);paintSurface(pb,S,formFlat({origin:[x,y]}),M(WOOD,{body:3,pattern:patternOf('boards',{along:'u',cell:[60,5],seed:2})}),{z:.38});S=shapePoly([x-1,y+8,x+1,y+1,x+6,y-3,x+26,y-3,x+31,y+1,x+33,y+8]);paintSurface(pb,S,formRound({of:'cylinderX',box:[x,y-4,32,22]}),M(WOOD,{body:3,contrast:1.8,pattern:patternOf('boards',{along:'u',cell:[60,4],seed:4})}),{z:.38});
  for(let q=0;q<34;q++){put(WOOD,x-1+q,y+7,1,.37);put(WOOD,x-1+q,y+8,5,.37)}for(const c of[4,26])for(let k=-3;k<23;k++)for(let q=0;q<3;q++)put(SAND,x+c+q,y+k,q===2?2:5,.36);for(let j=0;j<6;j++)for(let i=0;i<5;i++)put(SAND,x+14+i,y+6+j,i===0||j===0?6:i===2&&j>1&&j<5?0:4,.35);for(let q=-2;q<37;q++)for(let r=0;r<2;r++)put(SAND,x+q,y+23+r,1,.45)}
 for(const[x,y,r]of[[166,150,3],[170,138,2],[164,126,4],[172,108,2],[166,92,3],[120,60,2],[300,96,3],[306,84,2],[298,70,4],[60,120,2],[56,104,3]])for(let a=0;a<24;a++){const q=a/24*6.283;put(WA,x+Math.cos(q)*r,y+Math.sin(q)*r,q>3.2&&q<5?8:6,.3)}
}
const scene=(app)=>({camera:{x:0,y:0},enter(){const b=bakeScene({seed:3,view:[W,H],size:[W,H],layers:[{name:'play',z:.5,parallax:1}],stages:[{name:'all',paint}]});const E=sheetEnv({key:[-.4,-.8]});app.renderer.setEnvironment({palette:'aq',...E,ambient:{...(E.ambient||{}),near:[.8,.88,.98],far:[.8,.88,.98]},sun:{...(E.sun||{}),intensity:.4}});app.setLayers(b)},render(){},time(){},inspect:()=>({warnings:[]}),boxes:()=>[]});
const app=await createApp({canvas:document.getElementById('view'),width:W,height:H,seed:1,scenes:{main:scene},initial:'main'});app.start();
