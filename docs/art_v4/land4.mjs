// 월드 2~4의 땅, 물, 풀을 굽는다: node land4.mjs <출력 폴더>
// 모양과 자리는 첫 월드(scene4.mjs)와 같아서 게임이 그림만 바꿔 끼우면 된다. 빛은 넣지 않는다.
import {W,Layer,save,noise,hash,flat,dome,colV,shapePoly,shapeCurve,shapeEllipse,shapeRect,IRON} from './kit4.mjs';
const G=37,WL=38,BOX={ground:[0,37,140,31],back:[38,42,86,21],front:[38,43,85,20],surface:[38,42,86,6],weeds:[54,49,59,13],reeds:[100,6,40,50]}; // reeds는 왼쪽 아래만 첫 월드와 맞으면 된다
const wallL=y=>{const t=(y-WL)/21;return 38+Math.round(27*t**1.55+(hash(0,y>>1,3)-.5)*1.4)},wallR=y=>{const t=(y-WL)/21;return 123-Math.round(25*t**1.6+(hash(1,y>>1,4)-.5)*1.4)},inPond=(x,y)=>y>=WL&&y<59&&x>=wallL(y)&&x<=wallR(y);
const LEAF=[[1,3,0],[4,2,1],[9,3,0],[12,2,1],[31,3,1],[33,4,0],[35,2,1],[126,3,0],[129,4,1],[132,3,0],[135,2,1],[138,3,0]];
const wave=(x,k,s,t,a=1.1)=>x+Math.round(Math.sin(k/2.2+s+t)*a);
const THEMES={
 // 산호 바다: 모래땅, 청록 물, 산호와 야자수
 w2:{grass:[0xb98a5a,0xd2a76c,0xe6c686,0xf4dfa6,0xfdf2cc],soil:[0x7c5340,0x9a6b4c,0xb5855a,0xcda06e,0xe2bd8a],deep:0x5e4038,blue:[0x155a78,0x1c7c96,0x2ba4b0,0x62cfc8,0xa6ecdc,0xf0fff4],rock:[0x3b8b98,0x2b6f84],leaf:n=>n%3===0,
  weeds(L,t){for(const[x,h,s,c]of[[55,7,0,0],[60,5,1,1],[85,6,2,0],[105,8,3,1],[110,6,4,2]]){const C=[[0xd9566f,0xf58aa0],[0xe8893e,0xffc06a],[0x8a5cc0,0xbf96ea]][c],b=57-(x<57?6:x>108?7:x>104?4:0);for(let k=0;k<h;k++){const q=wave(x,k,s,t,.5),y=b-k,p=(a,c2)=>inPond(a,y)&&L.px(a,y,c2,.2,-.3);p(q,k>h-3?C[1]:C[0]);if(k>1&&k%2===0){p(q-1-(k>3),C[0]);p(q+1+(k>3),C[1])}if(k>2&&k%2===1){p(q-2,C[1]);p(q+2,C[0])}}}},
  reeds(L,t){const s=Math.sin(t)*1.2,T=[128+s,14];L.fill(shapeCurve([[125,37],[124,29],[126,21],T],{width:3}),(x,y)=>(y&3)===0?0x6b4636:x%2?0xb88557:0x9a6b48,colV(126,3,.8));
   for(const[a,b,e]of[[-10,3],[-8,-3],[-2,-6],[4,-5],[8,-2],[9,4]])L.fill(shapeCurve([T,[T[0]+a*.55,T[1]+b-2],[T[0]+a+s*.5,T[1]+b+4]],{width:k=>3-2*k}),(x,y)=>(x+y)%3===0?0x9ed06a:(x+y)%3===1?0x5fae5c:0x3f8a56,dome(T[0],T[1]+2,11,8,.8));
   for(const[x,y]of[[126.5,16],[129.5,17]])L.fill(shapeEllipse(x+s,y,1.5,1.5),0x7a4c38,dome(x+s,y,2,2,.8))}},
 // 얼음 바다: 눈밭, 차가운 물, 얼음 결정과 눈 쌓인 나무
 w3:{grass:[0x7f9cc0,0xa9c4dc,0xcfe2ee,0xeaf5fa,0xffffff],soil:[0x3d4a66,0x50607e,0x667995,0x8296ae,0xa3b6c8],deep:0x323c58,blue:[0x1d3f6e,0x2b5c8e,0x4583b0,0x7fb8d6,0xb9e2f0,0xffffff],rock:[0x7fa6c4,0x5f86aa],leaf:n=>n%4===1,
  weeds(L){for(const[x,h,w]of[[55,6,2],[60,9,3],[85,5,2],[106,9,3],[110,6,2]]){const b=58-(x<57?6:x>108?7:x>104?4:0);L.fill(shapePoly([[x-w,b],[x-.4,b-h],[x+w,b]]),(q,y)=>!inPond(q,y)?null:q<x?0xb7e4f4:q===x?0xe9fbff:0x6fa9cf,colV(x,w,.8))}},
  reeds(L,t){const s=t===Math.PI/2?1:0;L.rect(126,32,3,5,0x5a4038,colV(127,2,.8));for(const[y,w,h]of[[25,8.5,8],[19,7,7],[14,5,6],[10,3,5]])L.fill(shapePoly([[127.4-w,y+h-2],[127.4,y-2],[127.4+w,y+h-2]]),(x,q)=>{const e=q>y+h-5&&hash(x,q>>1,3)>.45,top=q<y+1+noise(x/2,y,5)*3;return top?0xffffff:e&&x%3===s?0xd6ecf4:x<127?0x4f8a86:0x346a72},dome(127,y+2,w,h,.8))}},
 // 별빛 심해: 보랏빛 땅, 별이 비치는 물, 빛나는 풀과 수정
 w4:{grass:[0x2c2456,0x3f3476,0x5a48a0,0x7d68c8,0x7ff0dc],soil:[0x1f1a3a,0x2b2450,0x382f64,0x4a3f80,0x6355a0],deep:0x18142e,blue:[0x222c74,0x303e92,0x4456b0,0x6274cc,0x8e9cec,0xdce2ff],rock:[0x5058a8,0x3c4490],leaf:()=>true,stars:1,
  weeds(L,t){for(const[x,h,s]of[[55,6,0],[59,9,1],[84,6,2],[106,9,3],[110,7,4]])for(let k=0;k<h;k++){const y=57-k-(x<57?6:x>108?7:x>104?4:0),q=wave(x,k,s,t);if(!inPond(q,y))continue;L.px(q,y,k===h-1?0xe4fff8:k>h-4?0x6ff0d8:0x2f9c9c,.2,-.2);if(k%3===1&&inPond(q+1,y))L.px(q+1,y,0x49c4b8,.5,0)}},
  reeds(L,t){const g=Math.sin(t)>.5?1:0;for(const[x,b,h,w,l]of[[108,51,22,3.2,-3],[114,51,29,3.8,2],[119,50,16,2.8,3],[104,51,12,2.4,-3]])L.fill(shapePoly([[x-w,b],[x-w+l,b-h+5],[x+l,b-h],[x+w+l,b-h+6],[x+w,b]]),(q,y)=>{const m=x+l*(b-y)/h,d=q-m;return d<-w*.3?0x8e7bf0:d<w*.35?(y%7===g?0xffffff:0xc9bcff):0x5b48b8},colV(x,w+2,.85));
   for(const[x,y]of[[102,47],[111,49],[122,47]]){L.rect(x,y,1,4,0xb9aee0);L.fill(shapeEllipse(x,y-1,2.2,1.6),(a,b)=>b<y-1?0x9ffff0:0x4fd0c4,dome(x,y,2.4,2,.8))}}}};
const PIN=k=>({box:BOX[k]});
for(const[n,T]of Object.entries(THEMES)){
 {const L=new Layer(n+'_ground'),GR=T.grass,S=T.soil;
  L.fill(shapeRect(0,G,W,64-G),(x,y)=>{if(inPond(x,y)||(y<WL&&x>37&&x<124))return null;const g=y-G,deep=2+Math.round(noise(x/2.3,1,5)*2.4);
   if(g<=deep)return GR[g===0?(hash(x,1,8)>.35?3:n==='w4'?(x%5===0?4:3):4):g===1?(hash(x,2,8)>.3?3:2):g===deep?1:2];
   if(y>58)return T.deep;if(y>47)return((x>>1)+(y>>1))&1?S[1]:S[y>54?1:2]===S[1]?S[0]:S[2];const c=noise(x/2.2,y/1.6,11);return c>.7?S[3]:c>.62?S[4]:c<.2?S[1]:S[2]},
   {kind:'soil',at(x,y,F){const e=.9,a=noise((x+e)/2.2,y/1.6,11)-noise((x-e)/2.2,y/1.6,11),b=noise(x/2.2,(y+e)/1.6,11)-noise(x/2.2,(y-e)/1.6,11),g=y-G,q=y>47&&y<59?.12:.55;F.u=x;F.v=y;F.du=F.dv=F.k=1;F.dz=0;F.nx=g<2?(hash(x,3,2)-.5)*.7:-a*q;F.ny=g===0?-.85:g===1?-.5:g<5?.15:-b*q;return true}});
  for(let y=WL;y<59;y++){L.pb.setNormal(wallL(y)-1,y+4,.6,-.35);L.pb.setNormal(wallR(y)+1,y+4,-.6,-.35)}
  LEAF.forEach(([x,h,s],i)=>{if(T.leaf(i))for(let k=1;k<=h;k++)L.px(x+(k===h?(s?1:-1):0),G-k,GR[k===h?4:n==='w2'?1:3],s?.5:-.5,-.5)});
  for(const[x,y,w]of[[5,43,3],[20,45,2],[29,42,2],[128,44,3],[134,42,2]])for(let i=0;i<w;i++){const P=n==='w2'?[0xffd9d0,0xe89a94]:n==='w4'?[0x9ffff0,0x4a7fd0]:[IRON[4],IRON[3]];L.px(x+i,y,P[0],i===0?-.5:i===w-1?.5:0,-.6);L.px(x+i,y+1,P[1],0,.4)}
  save(L,PIN('ground'))}
 {const L=new Layer(n+'_pond_back');L.fill(shapeRect(36,WL,90,21),(x,y)=>{if(!inPond(x,y))return null;if(T.stars&&hash(x,y,21)>.972)return hash(x,y,22)>.5?0xe8ecff:0x8a94e8;const d=(y-WL)+Math.round((noise(x/9,2,6)-.5)*5);return T.blue[d>14?0:d>7?1:2]});
  for(const[x,y,rx,ry]of[[64,57,4,2],[101,55,5,3],[91,58,3,1.6]])L.fill(shapeEllipse(x,y,rx,ry),(a,b)=>!inPond(a,b)?null:T.rock[b<y?0:1],dome(x,y,rx,ry));save(L,PIN('back'))}
 {const L=new Layer(n+'_pond_front');L.fill(shapeRect(36,WL+1,90,20),(x,y)=>inPond(x,y)?T.blue[y-WL+Math.round((noise(x/8,4,9)-.5)*4)>9?1:2]:null);save(L,{...PIN('front'),alpha:(x,y)=>y<WL+8?(T.stars?60:80):T.stars?80:100})}
 for(let i=0;i<4;i++){const t=i/4*2*Math.PI;
  {const L=new Layer(n+'_surface_'+i),B=T.blue;for(let x=wallL(WL);x<=wallR(WL);x++){const w=Math.sin(x*.42+t)+Math.sin(x*.19-t+1);L.px(x,WL,B[w>.9?5:w>-.4?4:3],w*.35,-.75)}
   for(const[x,y,w,s]of[[60,1,5,0],[72,1,8,1],[82,1,6,2],[67,2,6,3],[78,2,7,0],[90,1,5,3],[73,3,5,2],[84,3,4,1],[96,2,3,0],[79,5,3,3],[52,1,4,2],[104,1,4,1]]){if((s+i)%4===3)continue;const o=((s+i)%4)-1;for(let k=0;k<w-(s+i)%2;k++)L.px(x+k+o,WL+y,B[(s+i)%4===1?5:4],0,-.9)}save(L,PIN('surface'))}
  {const L=new Layer(n+'_weeds_'+i);T.weeds(L,t);save(L,PIN('weeds'))}{const L=new Layer(n+'_reeds_'+i);T.reeds(L,t);save(L,PIN('reeds'))}}}
