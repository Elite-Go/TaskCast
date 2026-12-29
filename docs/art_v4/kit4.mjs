// 낚시터 그림을 굽는 도구. pixelcore의 PixelBuf에 색(빛 없음)과 노멀을 함께 그리고, 부품마다 PNG 두 장으로 저장한다.
import fs from 'node:fs';import {savePng} from './png.mjs';
import {PixelBuf,paintSurface,shapeMask,shapePoly,shapeCurve,shapeEllipse,shapeRect} from './engine/pixelcore.js';
export {PixelBuf,shapePoly,shapeCurve,shapeEllipse,shapeRect};
export const W=140,H=68,OY=4; // 낚시터 전체. 게임에서 한 픽셀 = 1/16 유닛으로 모두 같다. 그리는 좌표의 y는 -OY부터다
export const hash=(x,y,s=1)=>{let n=Math.imul(x,374761393)+Math.imul(y,668265263)+Math.imul(s,1274126177)|0;n=Math.imul(n^(n>>>13),1274126177);return((n^(n>>>16))>>>0)/4294967296};
export const noise=(x,y,s=1)=>{const X=Math.floor(x),Y=Math.floor(y),f=t=>t*t*(3-2*t),a=f(x-X),b=f(y-Y);return(hash(X,Y,s)*(1-a)+hash(X+1,Y,s)*a)*(1-b)+(hash(X,Y+1,s)*(1-a)+hash(X+1,Y+1,s)*a)*b};
export const WOOD=[0x3a2530,0x553639,0x764b45,0x966150,0xb58262,0xd3a57a],GRASS=[0x2f4a3a,0x47704a,0x6a9a4c,0x93bd57,0xbcd66e],SOIL=[0x432c35,0x5a3d3e,0x704b45,0x8a6250,0xa67f63],DEEP=0x4a303a,
 BLUE=[0x2b3360,0x35447a,0x435f98,0x5c86b8,0x8fbbd6,0xd2ecec],MINT=[0x2f7c70,0x46a88c,0x68cfa6,0x94e8c2,0xcaf7de],PURP=[0x432658,0x673985,0x8b50aa,0xb077cb],SKIN=[0xcf8f7c,0xeeb99a,0xfbdfc2],IRON=[0x34333f,0x50505f,0x72748a,0x9a9fae,0xc6ccd4],
 WARM=[0xc7682f,0xf0a23c,0xffd768,0xfff6c4];
const clamp=(v,a,b)=>v<a?a:v>b?b:v;
/** 노멀을 돌려주는 pixelcore form. fn(x,y) => [nx, ny], 위쪽이 음수 */
const form=fn=>({kind:'own',at(x,y,F){const n=fn(x,y-OY);F.u=x;F.v=y;F.du=F.dv=F.k=1;F.dz=0;F.nx=clamp(n[0],-.95,.95);F.ny=clamp(n[1],-.95,.95);return true}});
export const flat=form(()=>[0,0]);
/** 둥근 덩어리. 가운데는 정면, 가장자리로 갈수록 바깥을 본다 */
export const dome=(cx,cy,rx,ry,k=.85)=>form((x,y)=>{let a=(x-cx)/rx,b=(y-cy)/ry;const l=Math.hypot(a,b);if(l>1){a/=l;b/=l}return[a*k,b*k]});
export const colV=(cx,r,k=.8)=>form(x=>[clamp((x-cx)/r,-1,1)*k,0]);
export const colH=(cy,r,k=.8)=>form((x,y)=>[0,clamp((y-cy)/r,-1,1)*k]);
export class Layer{
 constructor(id){this.id=id;this.pb=new PixelBuf(W,H);this.alpha=new Map();this.unlit=false}
 /** 모양 하나를 칠한다. color: 색 또는 (x,y) => 색(null이면 비움) */
 fill(shape,color,f=flat,emis=0){const s=shape,pb=this.pb,fn=typeof color==='function'?color:()=>color;
  const m=new Uint8Array(s.w*s.h);for(let y=0;y<s.h;y++)for(let x=0;x<s.w;x++)if(s.m[y*s.w+x]&&fn(x+s.x,y+s.y)!=null)m[y*s.w+x]=1;
  paintSurface(pb,shapeMask(m,s.w,s.h,s.x,s.y+OY),f.kind==='own'?f:{kind:f.kind,at:(x,y,F)=>f.at(x,y-OY,F)},{ramp:[0x808080,0x808080,0x808080],body:1,emis,occ:0},{z:.5});
  for(let y=0;y<s.h;y++)for(let x=0;x<s.w;x++)if(m[y*s.w+x])pb.tint(x+s.x,y+s.y+OY,fn(x+s.x,y+s.y));return this}
 rect(x,y,w,h,c,f){return this.fill(shapeRect(x,y,w,h),c,f)}
 px(x,y,c,nx=0,ny=0){this.pb.brush({z:.5,occ:0,emis:0,nx,ny});this.pb.put(x,y+OY,c);return this}
 erase(x,y){this.pb.erase(x,y+OY);return this}
 /** 글자 그림. 글자마다 [색, form] */
 text(x,y,rows,map){const by={};rows.forEach((r,j)=>[...r].forEach((k,i)=>{if(k!=='.'&&k!==' '){if(!map[k])throw Error(this.id+' 글자 '+k);(by[k]??=[]).push([x+i,y+j])}}));
  for(const k in by){const m=new Uint8Array(W*H);for(const[a,b]of by[k])if(a>=0&&b+OY>=0&&a<W&&b+OY<H)m[(b+OY)*W+a]=1;const[c,f]=[].concat(map[k]);this.fill({x:0,y:-OY,w:W,h:H,m},c,f??flat)}return this}
 /** 바깥으로 드러난 가장자리의 노멀을 바깥쪽으로 눕힌다 */
 bevel(k=.55){const pb=this.pb,o=[];for(let y=0;y<H;y++)for(let x=0;x<W;x++)if(pb.has(x,y)){const l=!pb.has(x-1,y),r=!pb.has(x+1,y),u=!pb.has(x,y-1),d=!pb.has(x,y+1);if(l||r||u||d){const i=(y*W+x)*4,nx=(pb.aux[i+2]-128)/127+(r-l)*k,ny=(pb.aux[i+3]-128)/127+(d-u)*k;o.push([x,y,clamp(nx,-.9,.9),clamp(ny,-.9,.9)])}}for(const q of o)pb.setNormal(...q);return this}
 bounds(){let a=W,b=H,p=-1,q=-1;for(let y=0;y<H;y++)for(let x=0;x<W;x++)if(this.pb.has(x,y)){a=Math.min(a,x);b=Math.min(b,y);p=Math.max(p,x);q=Math.max(q,y)}return[a,b,p-a+1,q-b+1]}
}
export const OUT=process.argv[2]??'out';fs.mkdirSync(OUT,{recursive:true});export const where={};
/** id.png(색)와 id_n.png(노멀, OpenGL 방향)를 저장한다. box를 주면 여러 장이 같은 칸으로 잘린다 */
export const save=(L,{box,id=L.id,normal=true,alpha=255}={})=>{const[x0,y0,w,h]=box??L.bounds(),A=new Uint8Array(w*h*4),N=new Uint8Array(w*h*4),pb=L.pb;
 for(let y=0;y<h;y++)for(let x=0;x<w;x++){const j=(y*w+x)*4,X=x+x0,Y=y+y0;N[j]=N[j+1]=128;N[j+2]=255;N[j+3]=255;if(!pb.has(X,Y))continue;const c=pb.colorAt(X,Y),i=(Y*W+X)*4;A[j]=c>>16;A[j+1]=c>>8&255;A[j+2]=c&255;A[j+3]=typeof alpha==='function'?alpha(X,Y):alpha;
  const nx=(pb.aux[i+2]-128)/127,ny=-(pb.aux[i+3]-128)/127,nz=Math.sqrt(Math.max(.05,1-nx*nx-ny*ny)),l=Math.hypot(nx,ny,nz);N[j]=Math.round((nx/l*.5+.5)*255);N[j+1]=Math.round((ny/l*.5+.5)*255);N[j+2]=Math.round((nz/l*.5+.5)*255)}
 savePng(`${OUT}/${id}.png`,w,h,A);if(normal)savePng(`${OUT}/${id}_n.png`,w,h,N);where[id]=[x0,H-y0-h,w,h]};
export const union=(...Ls)=>{const b=Ls.map(l=>l.bounds()),x=Math.min(...b.map(q=>q[0])),y=Math.min(...b.map(q=>q[1]));return[x,y,Math.max(...b.map(q=>q[0]+q[2]))-x,Math.max(...b.map(q=>q[1]+q[3]))-y]};
