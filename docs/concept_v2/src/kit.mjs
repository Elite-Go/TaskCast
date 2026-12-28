// The fish kit: pixelcore shapes and PixelBuf; the form is a body round about a spine, the material a hue-shifted ramp.
import { PixelBuf, shapeCurve, shapePoly, shapeEllipse } from './engine/pixelcore.js';
export const C={plum:0x43303f,ink:0x2b2132,cream:0xf7efcb,cream2:0xead2a4,cream3:0xc9a48c,mauve:0x9a6a82,peri:0x6f86b0,white:0xfffbe6};
const h2=(x,y,s)=>{let n=Math.imul(x,374761393)+Math.imul(y,668265263)+Math.imul(s,1274126177)|0;n=Math.imul(n^(n>>>13),1274126177);return((n^(n>>>16))>>>0)/4294967296};
export const noise=(x,y,s=1)=>{const X=Math.floor(x),Y=Math.floor(y),f=t=>t*t*(3-2*t),a=f(x-X),b=f(y-Y);return (h2(X,Y,s)*(1-a)+h2(X+1,Y,s)*a)*(1-b)+(h2(X,Y+1,s)*(1-a)+h2(X+1,Y+1,s)*a)*b};
export const rnd=h2;
const lerpA=(A,t)=>{const n=A.length-1,i=Math.min(n-1,Math.max(0,Math.floor(t*n))),f=t*n-i,p=A[Math.max(0,i-1)],q=A[i],r=A[i+1],s=A[Math.min(n,i+2)];
 return .5*(2*q+(r-p)*f+(2*p-5*q+4*r-s)*f*f+(3*q-p-3*r+s)*f*f*f)};
/** ramp: [outline, deep(mauve), shade, half, body, light, hi] */
export function fish({size,W,H,cx,cy,rot=0,spine,up,dn,ramp,belly,bellyAt=2,bellyWob=.12,pattern,L=[-.35,-.8,.5]}){
  const pb=new PixelBuf(W,H);pb.brush({z:.4,occ:0});
  const cr=Math.cos(rot),sr=Math.sin(rot),P=(x,y)=>[cx+size*(x*cr-y*sr),cy+size*(x*sr+y*cr)];
  const N=240,S=[];for(let i=0;i<=N;i++){const t=i/N,p=P(lerpA(spine.map(p=>p[0]),t),lerpA(spine.map(p=>p[1]),t));S.push({x:p[0],y:p[1],t,u:Math.max(.2,lerpA(up,t)*size),d:Math.max(.2,lerpA(dn,t)*size)})}
  for(let i=0;i<=N;i++){const a=S[Math.max(0,i-2)],b=S[Math.min(N,i+2)],l=Math.hypot(b.x-a.x,b.y-a.y)||1;S[i].tx=(b.x-a.x)/l;S[i].ty=(b.y-a.y)/l}
  // spine runs head -> tail; the "down" side: normal pointing to larger y when head is right (tx<0)
  const flip=S[N>>1].tx<0?-1:1;for(const s of S){s.nx=-s.ty*flip;s.ny=s.tx*flip}
  const F={pb,size,P,S,W,H,ramp};
  F.at=(t,b)=>{const s=S[Math.round(Math.min(1,Math.max(0,t))*N)],k=b<0?s.u:s.d;return[s.x+s.nx*k*b,s.y+s.ny*k*b]};
  F.map=(x,y)=>{let B=1e9,k=0;for(let i=0;i<=N;i++){const d=(S[i].x-x)**2+(S[i].y-y)**2;if(d<B){B=d;k=i}}const s=S[k],q=(x-s.x)*s.nx+(y-s.y)*s.ny;return{t:s.t,b:q/(q<0?s.u:s.d),q,s}};
  const step=(v,R)=>v>1.0?6:v>.8?5:v>.12?4:v>-.2?3:v>-.5?2:1;
  F.px=(x,y,c)=>{x=Math.round(x);y=Math.round(y);if(x>=0&&y>=0&&x<W&&y<H)pb.put(x,y,c)};
  F.on=(x,y,c)=>{x=Math.round(x);y=Math.round(y);if(pb.has(x,y))pb.tint(x,y,c)};
  F.fill=(sh,fn)=>{for(let y=0;y<sh.h;y++)for(let x=0;x<sh.w;x++)if(sh.m[y*sh.w+x])fn(x+sh.x,y+sh.y)};
  F.outline=(sh,lit,dark)=>{const has=(x,y)=>x>=0&&y>=0&&x<sh.w&&y<sh.h&&sh.m[y*sh.w+x];
    for(let y=0;y<sh.h;y++)for(let x=0;x<sh.w;x++)if(has(x,y)){const u=!has(x,y-1),d=!has(x,y+1),l=!has(x-1,y),r=!has(x+1,y);if(u||d||l||r)F.px(x+sh.x,y+sh.y,(d||(r&&!u))?dark:(u||l)?lit:dark)}};
  /** a fin or tail: outline points in units, root point for its rays */
  F.fin=(pts,root,R,o={})=>{const q=pts.map(p=>P(p[0],p[1])),sh=o.sharp?shapePoly(q.flat()):shapeCurve(q,{closed:true,tension:o.tension??.5}),r=P(root[0],root[1]);
    let mx=0;F.fill(sh,(x,y)=>{mx=Math.max(mx,Math.hypot(x-r[0],y-r[1]))});
    const n=o.rays??9;F.fill(sh,(x,y)=>{const dx=x-r[0],dy=y-r[1],d=Math.hypot(dx,dy)/mx,a=Math.atan2(dy,dx),k=((a*n/Math.PI*2)%1+1)%1;
      let i=4-(d<.35?1:0)-(o.far?1:0);if(d>.18&&k<.3&&size>50)i-=1;if(d>.86)i+=o.tip??1;i+=noise(x/3,y/3,7)>.72?-1:0;
      let c=R[Math.max(1,Math.min(6,i))];if(o.paint)c=o.paint(x,y,d,k,c)??c;F.px(x,y,c)});
    F.outline(sh,o.lit??R[size<31?3:o.far?1:2],o.dark??R[size<31?1:0]);return sh};
  F.body=()=>{const T=[],B=[];for(let i=0;i<=N;i+=4){const s=S[i];T.push(s.x-s.nx*s.u,s.y-s.ny*s.u);B.unshift([s.x+s.nx*s.d,s.y+s.ny*s.d])}
    const sh=shapePoly([...T,...B.flat()]);F.shape=sh;
    F.fill(sh,(x,y)=>{const m=F.map(x,y),b=Math.max(-1,Math.min(1,m.b)),nz=Math.sqrt(1-b*b),e=m.t<.08?(.08-m.t)/.08:0;
      const n=(noise(x/2.6,y/1.7,3)-.5)*.3+(noise(x/7,y/4,5)-.5)*.16;let v=L[0]*(m.s.nx*b-m.s.tx*e*.5)+L[1]*(m.s.ny*b)+L[2]*nz+n;
      const isB=belly&&b>bellyAt+(noise(m.t*14,1,9)-.5)*bellyWob*2-(typeof bellyWob==='object'?0:0)&&true,R=isB?belly:ramp;
      let i=step(v,R);if(isB&&v>-.62)i=Math.min(6,i+1);let c=R[i];let pc=pattern?.(m.t,b,x,y,i,m,isB);if(size<31&&typeof pc==='number'&&pc<9)pc=null;if(pc!=null)c=typeof pc==='number'&&pc<9&&pc>=0?R[Math.min(6,Math.round(pc))]:pc;F.px(x,y,c)});
    return sh};
  F.edge=()=>size<31?F.outline(F.shape,ramp[3],ramp[1]):F.outline(F.shape,ramp[2],ramp[0]);
  F.eye=(t,b,r,o={})=>{const[x,y]=F.at(t,b),e=shapeEllipse(x,y,r+1,r+1);F.fill(e,(X,Y)=>F.px(X,Y,ramp[0]));if(r>=1){const i=shapeEllipse(x,y,r,r);F.fill(i,(X,Y)=>F.px(X,Y,o.iris??0xe9c46a))}
    const p=shapeEllipse(x,y,Math.max(.6,r*.58),Math.max(.6,r*.58));F.fill(p,(X,Y)=>F.px(X,Y,C.ink));F.px(x-r*.4,y-r*.5,C.white);if(r>3)F.px(x-r*.4+1,y-r*.5,C.white);
    if(o.lid)for(let X=-r-1;X<=r+1;X++)for(let Y=-r-1;Y<-r*.25+(o.lid*X*.35);Y++)if(X*X+Y*Y<=(r+1.3)**2)F.px(x+X,y+Y,Y>-r*.25+(o.lid*X*.35)-1?ramp[0]:ramp[3])};
  F.stroke=(pts,c,w=1)=>{const q=pts.map(p=>P(p[0],p[1])),sh=shapeCurve(q,{width:w});F.fill(sh,(x,y)=>F.px(x,y,c))};
  F.curveOn=(f,t0,t1,c,n=60)=>{for(let i=0;i<=n;i++){const t=t0+(t1-t0)*i/n,[x,y]=F.at(t,f(t));F.on(x,y,c)}};
  F.arcB=(f,b0,b1,c,n=60)=>{for(let i=0;i<=n;i++){const b=b0+(b1-b0)*i/n,[x,y]=F.at(f(b),b);F.on(x,y,c)}};
  F.whisker=(pts,c,o)=>{F.stroke(pts,o??ramp[0],size>90?2:1);if(size>90)F.stroke(pts,c,1)};
  return F}
export const scales=(t,b,nT,nB)=>{const r=Math.floor((b+1)*nB/2),u=t*nT+(r&1)*.5,f=u-Math.floor(u),g=(b+1)*nB/2-r;return{edge:Math.abs(Math.hypot(1-f,(g-.5)*1.5)-.75)<.17,id:h2(Math.floor(u),r,4)}};
