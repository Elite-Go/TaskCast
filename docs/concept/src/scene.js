import { createApp, setFrame, bakeScene, PixelBuf, rampFrom, buildPalette, registerPalette, sheetEnv, hexToLinear, paintSurface, patternOf, formFlat, formRound, formRelief, formPlane, shapeRect, shapeCurve, shapePoly, shapeEllipse, shapeBlob, shapeEdge, shapeOp } from './engine/pixelcore.js';
import { noise, rnd } from './kit.mjs';
const W=384,H=216;setFrame(W,H);
const WATER=[0x0d1226,0x131a30,0x192236,0x1f2b49,0x283a60,0x365078,0x5a7f9a,0x9cc4b8],WOOD=[0x1a1218,0x2d2020,0x44302c,0x614536,0x835d42,0xa97c52,0xd2a86c,0xf3d79a],
 GRASS=[0x15181c,0x22271f,0x333822,0x4a5029,0x6a7436,0x95984c,0xc6c46c,0xeceaa0],LEAF=[0x161c20,0x243026,0x36482f,0x55703c,0x86994a,0xb5bf60,0xdde08c],
 STONE=[0x1d1c28,0x302d3c,0x4a4554,0x6a6370,0x92878e,0xc0b2ac,0xe6dcc4],COAT=[0x2b2132,0x5a2f42,0x8c4350,0xc05a52,0xde8259,0xf2b06f,0xfbdc9c],HAT=[0x43303f,0x7a5244,0xa97c46,0xd2a852,0xeccb74,0xf9e8a8,0xfffbe0],PANT=[0x1f1f38,0x2f3558,0x475682,0x6f86b0,0x9db8c8,0xc8dcd8],SKIN=[0x5a3440,0x9a5a56,0xcf8a6a,0xf0b98a,0xfbdcae],LAMP=[0x5a3440,0xc7604f,0xf0a24a,0xffd77a,0xfff6cc];
const CAST=[WATER,WOOD,GRASS,LEAF,STONE,COAT,HAT,PANT,SKIN,LAMP];
registerPalette('lake',buildPalette({ramps:CAST}));
const M=(ramp,{contrast=1.25,lamps,...o}={})=>({ramp,light:{ramp:true,contrast,...(lamps!=null?{lamps}:{})},occ:0,...o});
function paint(ctx){const pb=ctx.layers.play;
 const put=(R,x,y,i,z=.5)=>{pb.brush({z,occ:0,mat:{ramp:R,contrast:1.2}}).put(x,y,R[Math.max(0,Math.min(R.length-1,i))])};
 // water: calm bands, held ripple dashes, a moon path
 for(let y=0;y<H;y++)for(let x=0;x<W;x++){let i=2;const n=noise(x/46,y/11,3),d=noise(x/9+noise(x/30,y/20,8)*3,y/1.6,5);if(n>.56)i=3;if(n<.33)i=1;if(d>.86&&n>.34)i+=1;
  const mx=286+Math.sin(y/9)*5,mw=16+y*.12,k=Math.abs(x-mx)/mw;if(k<1&&noise(x/7,y/1.25,11)>.52+k*.34)i=k<.45?6:5;if(k<.4&&noise(x/6,y/1.3,13)>.8)i=7;put(WATER,x,y,i,.62)}
 // the far bank: turf edge, bushes, reeds
 const bank=shapeEdge(shapePoly([-12,-14,W+12,-14,W+12,20,338,26,300,22,250,17,190,20,140,30,92,34,40,46,-12,64]),{kind:'wobble',amp:4,cell:9,seed:4});
 paintSurface(pb,bank,formRelief({shape:bank,round:8,seed:3}),M(GRASS,{body:2,pattern:patternOf('clumps',{cell:7,seed:4}),wear:.2}),{z:.58});
 for(let y=0;y<bank.h;y++)for(let x=0;x<bank.w;x++)if(bank.m[y*bank.w+x]&&!(bank.m[(y+1)*bank.w+x]))for(let k=1;k<5;k++)put(k<4?WOOD:WATER,x+bank.x,y+bank.y+k,k<3?1:k<4?0:4,.57);
 const bush=(cx,cy,r,s,R=LEAF,b=2)=>{for(let j=0;j<5;j++){const a=rnd(j,s,3)*6.28,q=r*(.55+.4*rnd(j,s,4)),B=shapeEdge(shapeEllipse(cx+Math.cos(a)*r*.7,cy+Math.sin(a)*r*.4,q,q*.82),{kind:'scallop',amp:2,cell:5,seed:s+j});paintSurface(pb,B,formRound({of:'sphere',box:[B.x,B.y,B.w,B.h]}),M(R,{body:b,pattern:patternOf('clumps',{cell:5,seed:s+j}),contrast:1.5}),{z:.55-j*.002})}};
 bush(24,14,17,1);bush(62,10,13,2,GRASS,2);bush(112,8,15,3);bush(168,5,12,4,GRASS,2);bush(214,2,13,5);bush(330,4,17,6);bush(372,10,16,7,GRASS,2);
 const reed=(x,y,n,h,s)=>{for(let j=0;j<n;j++){const X=x+rnd(j,s,1)*n*2.6,hh=h*(.6+.5*rnd(j,s,2)),l=(rnd(j,s,3)-.4)*9;for(let k=0;k<hh;k++){const q=k/hh;put(LEAF,Math.round(X+l*q*q),Math.round(y-k),q>.7?4:q>.3?3:2,.36)}if(rnd(j,s,4)>.45)for(let k=0;k<6;k++)for(let w=0;w<2;w++)put(WOOD,Math.round(X+l)+w,Math.round(y-hh-k+2),k>3?5:3,.35)}};
 reed(240,26,7,16,3);reed(268,25,5,12,5);
 // lily pads
 const pad=(cx,cy,r,s)=>{const e=shapeEllipse(cx,cy,r,r*.52);for(let y=0;y<e.h;y++)for(let x=0;x<e.w;x++)if(e.m[y*e.w+x]){const X=x+e.x,Y=y+e.y,a=Math.atan2((Y-cy)*2,X-cx);if(Math.abs(a+.7)<.3)continue;const below=y+1>=e.h||!e.m[(y+1)*e.w+x],top=y===0||!e.m[(y-1)*e.w+x];put(LEAF,X,Y,below?1:top?5:(Math.floor(a*3)%2===0&&rnd(X>>1,Y,s)>.55?3:4),.5)}for(let x=0;x<e.w;x++)put(WATER,x+e.x,e.y+e.h,0,.6)};
 pad(338,150,13,1);pad(362,163,10,2);pad(318,168,8,3);pad(214,62,9,4);pad(196,71,6,5);pad(352,134,6,6);
 for(const[x,y]of[[340,146],[214,59]]){for(let a=0;a<9;a++){const q=a/9*6.28;put(COAT,Math.round(x+Math.cos(q)*3.2),Math.round(y+Math.sin(q)*1.8-1),5,.45);put(COAT,Math.round(x+Math.cos(q)*1.8),Math.round(y+Math.sin(q)-2),6,.44)}put(LAMP,x,y-2,3,.43)}
 // the dock
 const X1=172,Y0=112,Y1=166,face=11;
 for(let x=0;x<X1+4;x++)for(let y=Y1+face;y<Y1+face+17;y++){const q=(y-Y1-face)/17;if(noise(x/4,y/1.4,9)>q*.9)put(WATER,x,y,q<.4?0:1,.61)}
 const post=(x,y0,y1,w=8,wet=true)=>{const s=shapeRect(x,y0,w,y1-y0);paintSurface(pb,s,formRound({of:'cylinder',box:[s.x,s.y,s.w,s.h]}),M(WOOD,{body:3,pattern:patternOf('streaks',{along:'v',seed:x}),contrast:1.6}),{z:.4});const c=shapeEllipse(x+w/2-.5,y0,w/2,2.4);for(let y=0;y<c.h;y++)for(let q=0;q<c.w;q++)if(c.m[y*c.w+q])put(WOOD,q+c.x,y+c.y,y===c.h-1?3:5,.39);if(!wet)return;for(let k=0;k<9;k++)if(noise(k,x,3)>.2)for(let q=0;q<w;q++)put(WATER,x+q+(k&1),y1+k,k<4?0:1,.6);for(let q=-2;q<w+2;q++)put(WATER,x+q,y1,5,.38)};
 for(const x of[18,70,122])post(x,Y1+2,Y1+24,7);
 const deck=shapeRect(0,Y0,X1,Y1-Y0);paintSurface(pb,deck,formFlat({origin:[0,Y0]}),M(WOOD,{body:3,pattern:patternOf('boards',{along:'v',cell:[64,10],seed:7}),wear:.35}),{z:.46});
 for(let x=0;x<X1;x++)for(let y=0;y<face;y++){const g=(x%10)===0,k=Math.floor(x/10),s=Math.floor(rnd(k,1,5)*4);if(y<face-3+s-1)put(WOOD,x,Y1+y,y===0?5:g?0:y>face-5+s?1:2,.45)}
 for(let x=0;x<X1;x++)if((x%10)!==0){put(WOOD,x,Y1-1,4,.45);put(WOOD,x,Y0,rnd(Math.floor(x/10),2,2)>.4?4:2,.45)}
 for(let k=0;k<17;k++)for(const y of[Y0+4,Y1-6]){put(STONE,k*10+3,y,1,.44);put(STONE,k*10+7,y,1,.44)}
 post(160,Y0-12,Y0+4,8,false);post(162,Y1-8,Y1+22,9);
 // crates, a bucket, a barrel
 const crate=(x,y,w,h,t)=>{const T=shapeRect(x,y,w,t),F=shapeRect(x,y+t,w,h);paintSurface(pb,T,formPlane({origin:[x,y],pitch:50}),M(WOOD,{body:5,pattern:patternOf('boards',{along:'u',cell:[60,5],seed:x})}),{z:.42});paintSurface(pb,F,formFlat({origin:[x,y+t]}),M(WOOD,{body:3,pattern:patternOf('boards',{along:'u',cell:[60,6],seed:x+1})}),{z:.42});
  for(let q=0;q<w;q++){for(const r of[0,1]){put(WOOD,x+q,y+t+r,r?4:6,.41);put(WOOD,x+q,y+t+h-1-r,r?4:1,.41)}put(WOOD,x+q,y,6,.41)}for(let q=0;q<h;q++)for(const r of[0,1,w-2,w-1])put(WOOD,x+r,y+t+q,r===w-1?1:4,.41);for(let q=0;q<h-4;q++)for(const r of[0,1])put(WOOD,x+2+Math.round(q*(w-5)/(h-4))+r,y+t+2+q,r?2:5,.405);for(let q=-1;q<w+2;q++)for(let r=0;r<3;r++)put(WOOD,x+q+2,y+t+h+r,1,.455)};
 crate(6,84,30,24,11);crate(36,96,24,19,9);crate(12,66,20,15,7);
 {const x=84,y=128,s=shapeProfile2(x,y,13,15);paintSurface(pb,s,formRound({of:'cylinder',box:[s.x,s.y,s.w,s.h]}),M(PANT,{body:3,contrast:1.7}),{z:.4});const e=shapeEllipse(x,y,7,2.6);for(let j=0;j<e.h;j++)for(let i=0;i<e.w;i++)if(e.m[j*e.w+i])put(j===0||j===e.h-1?PANT:WATER,e.x+i,e.y+j,j===0||j===e.h-1?5:j<3?3:5,.39);for(let q=-7;q<11;q++)for(let r=0;r<3;r++)put(WOOD,x+q,y+15+r,1,.455);
  for(let i=0;i<7;i++){put(COAT,x-1+i%3,y-4+(i>>1),4,.385)}put(COAT,x-3,y-6,3,.38);put(COAT,x+2,y-6,3,.38);put(COAT,x-2,y-5,5,.38);put(COAT,x+1,y-5,5,.38)}
 // the lantern post
 {const x=139,y=74;for(let k=0;k<44;k++)for(let w=0;w<3;w++)put(WOOD,x+w,y+k,w===0?5:w===1?3:1,.35);for(let k=0;k<13;k++)for(let w=0;w<2;w++)put(WOOD,x+k,y+w,w?2:5,.35);for(let k=0;k<3;k++)put(STONE,x+12,y+2+k,2,.35);
  for(let j=0;j<12;j++)for(let i=0;i<9;i++){const cap=j<2,foot=j>10,side=i===0||i===8;if(cap&&(i<2-j||i>6+j))continue;pb.brush({z:.33,occ:0,emis:cap||foot||side?0:120,mat:{unlit:true}}).put(x+8+i,y+5+j,cap||foot||side?0x43303f:(i-4)**2+(j-6)**2<7?0xfff6cc:0xffd77a)}pb.brush({emis:0})}
 // the angler, on the edge, legs over the water
 {const ox=151,oy=140,P=(R,s,form,b,z)=>paintSurface(pb,s,form??formRound({of:'sphere',box:[s.x,s.y,s.w,s.h]}),M(R,{body:b,contrast:1.5,lamps:.4}),{z});
  const line=(s,R,c=0)=>{for(let y=0;y<s.h;y++)for(let x=0;x<s.w;x++)if(s.m[y*s.w+x]&&(!s.m[(y+1)*s.w+x]||y+1>=s.h||x+1>=s.w||!s.m[y*s.w+x+1]))pb.tint(s.x+x,s.y+y,R[c])};
  for(let q=-13;q<12;q++)for(let r=0;r<4;r++)if(Math.abs(q)<13-r)put(WOOD,ox+q,oy+11+r,1,.449);
  let s=shapeCurve([[ox,oy+8],[ox+12,oy+7],[ox+17,oy+12],[ox+17,oy+24]],{width:7});P(PANT,s,null,2,.3);line(s,PANT);
  s=shapeRect(ox+13,oy+22,10,5);P(WOOD,s,null,3,.295);line(s,WOOD);
  s=shapeCurve([[ox-10,oy+12],[ox-9,oy-6],[ox-3,oy-14],[ox+5,oy-12],[ox+9,oy],[ox+8,oy+12]],{closed:true});P(COAT,s,null,3,.29);line(s,COAT);
  for(let k=0;k<4;k++)put(HAT,ox-7+k*4,oy+4,2,.285);
  s=shapeCurve([[ox,oy-7],[ox+8,oy-1],[ox+17,oy-5]],{width:5});P(COAT,s,null,4,.28);line(s,COAT);s=shapeEllipse(ox+18,oy-6,2.6,2.6);P(SKIN,s,null,3,.27);
  s=shapeEllipse(ox+2,oy-19,8,7.5);P(SKIN,s,null,3,.285);line(s,SKIN);put(COAT,ox+7,oy-18,0,.28);put(COAT,ox+7,oy-17,0,.28);put(COAT,ox+5,oy-15,4,.28);put(COAT,ox+4,oy-15,4,.28);
  s=shapeEllipse(ox-3,oy-17,5,6);P(WOOD,s,null,3,.284);
  s=shapeEllipse(ox+1,oy-23,15,4.6);P(HAT,s,null,2,.27);line(s,HAT);s=shapeCurve([[ox-8,oy-24],[ox-6,oy-32],[ox+1,oy-34],[ox+8,oy-31],[ox+9,oy-24],[ox+1,oy-22]],{closed:true});P(HAT,s,null,2,.265);
  for(let q=-8;q<10;q++)for(let r=0;r<3;r++)put(COAT,ox+q,oy-26+r+Math.round((1-(q/9)**2)*1.4),r?3:4,.26);
  // rod
  const rx=ox+15,ry=oy-3;for(let k=0;k<=150;k++){const t=k/150,x=rx+t*62,y=ry-t*62*1.02+t*t*18;const w=t<.18?3:t<.55?2:1;for(let q=0;q<w;q++)put(t<.18?COAT:WOOD,Math.round(x),Math.round(y)+q,t<.18?(q?3:5):q?4:6,.25)}
  const tx=rx+62,ty=ry-62*1.02+18;for(let k=0;k<=160;k++){const t=k/160,x=tx+t*(262-tx),y=ty+t*(118-ty)+Math.sin(t*3.14)*7;put(WATER,Math.round(x),Math.round(y),7,.24)}
  for(let j=0;j<5;j++)for(let i=0;i<5;i++)if((i-2)**2+(j-2)**2<6)put(COAT,rx+1+i,ry+1+j,(i-1)**2+(j-1)**2<3?5:2,.24)}
 // fish shadow, rings, bobber
 {const S=(cx,cy)=>{for(let x=-44;x<42;x++)for(let y=-9;y<10;y++){const t=(x+44)/86,u=Math.abs(y-Math.sin(t*4)*1.5),h=t<.17?9*(1-t/.17)+1.5:8*Math.sin(Math.min(1,(t-.1)/.9)*3.05)**.7;if(u<h&&!(t<.12&&u<(.12-t)*55)&&noise((cx+x)/5,(cy+y)/1.5,21)>.16)put(WATER,cx+x,cy+y,0,.605)}};S(272,134);
  for(const[r,i]of[[9,6],[17,5],[27,4]])for(let a=0;a<260;a++){const q=a/260*6.283;if(noise(q*4,r,4)>.33)put(WATER,Math.round(262+Math.cos(q)*r),Math.round(124+Math.sin(q)*r*.42),i,.6)}
  for(let j=0;j<9;j++)for(let i=-3;i<4;i++)if(i*i/10+(j-4.5)**2/18<1)put(j<5?COAT:HAT,262+i,116+j,j<5?(i<0?5:3):(i<0?6:5),.23);put(HAT,262,114,6,.23);put(HAT,262,115,6,.23)}
 // near corner leaves
 bush(378,206,20,31,LEAF,3);reed(330,216,10,34,8);bush(6,212,15,33,GRASS,2);
}
function shapeProfile2(x,y,w,h){return shapePoly([x-w/2,y,x+w/2,y,x+w/2-1.5,y+h,x-w/2+1.5,y+h])}
const L=[{x:151,y:86,radius:120,intensity:.62,color:[1,.7,.42],kind:'point'}];
const scene=(app)=>({camera:{x:0,y:0},enter(){const b=bakeScene({seed:3,view:[W,H],size:[W,H],layers:[{name:'play',z:.5,parallax:1}],stages:[{name:'all',paint}]});
  const E=sheetEnv({key:[.4,-.8]});app.renderer.setEnvironment({palette:'lake',...E,ambient:{...(E.ambient||{}),near:[.56,.6,.76],far:[.56,.6,.76]},sun:{...(E.sun||{}),intensity:.35,color:[.7,.85,1]},bloom:{threshold:.9,intensity:.5}});app.setLayers(b)},
 render(r){for(const l of L)r.addLight(l)},time(){},inspect:()=>({warnings:[]}),boxes:()=>[]});
const app=await createApp({canvas:document.getElementById('view'),width:W,height:H,seed:1,scenes:{main:scene},initial:'main'});app.start();
