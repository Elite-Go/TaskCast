import * as P from './pop.mjs';const {strip,rim,hour,HOURS,SH,SW,Cv,K,F9,F11,FB,F7,blit}=P;
const st=(o,h='day')=>rim(hour(strip({...o,night:h==='night'}),...HOURS[h]));
{ // A: working, fight running at the corner. 960 x 516 above the taskbar
 const c=new Cv(960,516),ox=600,oy=516-SH;blit(c,st({pull:1,hook:'sturgeon',hs:46,hx:236,hy:12,splash:1}),ox,oy);P.fight(c,ox,oy,{k:'sturgeon',n:53,hp:.36,lag:.53,time:.58,dmg:'-29'});c.text('완벽!',ox+302,oy-26,K.gold2,FB,{al:'c',out:K.plum});c.save('ui/mA.png')}
{ // B: menu popups, night
 const c=new Cv(960,516),ox=600,oy=516-SH;blit(c,st({tab:2},'night'),ox,oy);P.dex(c,ox+30,oy-166);P.tail(c,ox+137,oy-14);P.dexCard(c,ox-84,oy-122);c.save('ui/mB.png')}
{ // C: the four beats
 const T=[['기다림',{},null],['입질!',{sink:1,splash:1,hook:'salmon'},'b'],['스킬 체크',{pull:1,hook:'salmon',splash:1},'f'],['낚았다!',{pull:1,noLine:1,happy:1,noFish:0},'c']];const w=176,h=236,c=new Cv(w*4+24,h+22);
 T.forEach(([t,o,k],i)=>{const X=i*(w+8),s=st(o),oy=h-SH;const v=new Cv(w,h);const ox=-160;blit(v,s,ox,oy);if(k==='b')P.bang(v,ox,oy);if(k==='f'){P.fight(v,ox,oy,{k:'salmon',n:50,hp:.5,lag:.64,time:.7});v.text('완벽!',142,oy-25,K.gold2,FB,{al:'c',out:K.plum})}if(k==='c'){P.catchCard(v,49,oy-28);}blit(c,v,X,0)});c.save('ui/mC.png')}
{for(const h of['day','dusk','night'])st({},h).save(`ui/h_${h}.png`);st({pull:1,hook:'salmon'}).save('ui/h_pull.png')}
{const c=new Cv(240,160);P.shop(c,6,8);c.save('ui/p_shop.png')}
import fs from 'node:fs';import {FISH} from './fishes.mjs';import {shapeCurve,shapeEllipse} from './engine/pixelcore.js';
const fill=(c,x,y,w,h,a,b)=>{for(let j=0;j<h;j++){const t=Math.floor(j/h*9)/9,q=[16,8,0].reduce((s,k)=>s|Math.round((a>>k&255)*(1-t)+(b>>k&255)*t)<<k,0);c.rect(x,y+j,w,1,q)}};
{ // beats with labels
 const T=[['1 기다림','다른 일을 해도 됨',{}],['2 입질','느낌표와 소리만',{sink:1,splash:1,hook:'salmon'},'b'],['3 스킬 체크','고리가 떠오름',{pull:1,hook:'salmon',splash:1},'f'],['4 낚음','판매 또는 보관',{pull:1,noLine:1,happy:1,noFish:0},'c']];
 const w=176,h=252,c=new Cv(w*4+50,h+44);c.rect(0,0,c.w,c.h,0x1c2340);T.forEach(([t,d,o,k],i)=>{const X=10+i*(w+10),oy=h-SH,ox=-172;fill(c,X,8,w,h,0x86b4dc,0xdfe6d8);const v=new Cv(w,h);blit(v,st(o),ox,oy);if(k==='b')P.bang(v,ox,oy);if(k==='f'){P.fight(v,ox,oy,{k:'salmon',n:52,hp:.5,lag:.64,time:.7});v.text('완벽!',130,oy-25,K.gold2,FB,{al:'c',out:K.plum})}if(k==='c')P.catchCard(v,30,oy-106);blit(c,v,X,8);c.rect(X,h+8,w,3,0x2c3350);c.text(t,X+2,h+18,K.cream,F11);c.text(d,X+w-2,h+20,0xa9b6d0,F9,{al:'r'})});c.save('ui/b3.png')}
{ // hours, wallpapers, sizes
 const c=new Cv(720,420);c.rect(0,0,720,420,0x1c2340);const R=[['낮 · 흰 바탕','day',0xffffff,0xeef0f4],['해 질 녘 · 화려한 바탕','dusk',0x6a4a86,0xf2a36a],['밤 · 검은 바탕','night',0x101018,0x16161f]];
 R.forEach(([t,h,a,b],i)=>{const x=i%2*358+8,y=8+Math.floor(i/2)*206;fill(c,x,y,350,170,a,b);blit(c,st({},h),x+7,y+170-SH);c.rect(x,y+170,350,3,0x2c3350);c.text(t,x+2,y+180,K.cream,F11)});
 {const x=366,y=214;fill(c,x,y,350,170,0xb9d3c4,0x7fae9c);const v=new Cv(180,130);blit(v,st({}),-158,130-SH);for(let y=0;y<130;y++)for(let x=0;x<14;x++){const cut=y>112?6+Math.round((130-y)*.25):y>70?9:0;if(x<cut)v.d[(y*180+x)*4+3]=0;else if(x===cut&&v.d[(y*180+x)*4+3]){v.d.set([0x33,0x23,0x3a,255],(y*180+x)*4)}}blit(c,v,x+162,y+40);c.rect(x,y+170,350,3,0x2c3350);c.text('작게 · 수조를 접은 상태',x+2,y+180,K.cream,F11);c.text('작업 표시줄 위 어디든 이동',x+10,y+12,0x2f4a44,F9);c.text('크기 x1 / x2 / x3',x+10,y+26,0x2f4a44,F9);c.text('버튼 한 번으로 모두 숨기기',x+10,y+40,0x2f4a44,F9);c.text('전체 화면 앱에서는 자동 숨김',x+10,y+54,0x2f4a44,F9)}
 c.save('ui/b4.png')}
{ // popups: tank and shop
 const c=new Cv(560,268);fill(c,0,0,560,268,0x7fb0d8,0xdfe2d0);const x=14,y=16,w=292,h=232,[ix,iy,iw,ih]=P.box(c,x,y,w,h,'아쿠아리움');P.close(c,x+w-14,y+3);c.text('7 / 10 마리',x+w-20,y+5,K.cream,F9,{al:'r'});
 const A=fs.readFileSync('aq.raw');for(let j=0;j<150;j++)for(let i=0;i<270;i++){const q=(j*270+i)*3;c.px(ix+3+i,iy+3+j,A[q]<<16|A[q+1]<<8|A[q+2])}const cl=[ix+3,iy+3,270,150],f=P.f;for(const[k,s,a,b,fl]of[['moonwhale',92,130,22,1],['sturgeon',56,8,16],['goldkoi',44,40,56],['trout',36,98,8,1],['bluegill',30,92,40],['eel',44,2,60],['crucian',30,108,92,1]])c.spr(f(k,s),ix+3+a,iy+3+b,{flip:fl,clip:cl});
 for(let i=0;i<270;i++){c.px(ix+3+i,iy+2,K.plum);c.px(ix+3+i,iy+153,K.plum)}
 ['수조1','수조2','+'].forEach((s,i)=>{const X=ix+6+i*35;c.rr(X,iy+6,33,14,K.plum,3);c.rr(X+1,iy+7,31,12,i?K.beige:K.cream,2);c.text(s,X+17,iy+9,i?K.text:K.terra3,F9,{al:'c'})});
 for(let i=0;i<6;i++){const X=ix+4+i*36,Y=iy+159;c.rr(X,Y,33,38,i===1?K.gold:K.beige2,2);c.rr(X+1,Y+1,31,36,i===1?0xfff3c8:K.beige,2);const G=[[0x24483f,0x5b9457,0xcad67e],[0x5a2a3c,0xdc8279,0xfbdcb6],[0x4a4258,0x9f9aaa,0xd2cdc8],[0x5d3c38,0xa8744c,0xefcb8c],[0x7c3c44,0xdb885c,0xf4b982],[0x1f3358,0x4f92ab,0xb8e2cf]][i],cx=X+16,by=Y+31,p=(a,b,q)=>c.px(cx+a,by-b,G[q]);
  if(i===0)for(const[a,H,s]of[[-6,18,1],[0,24,2],[6,15,3]])for(let k=0;k<H;k++){const q=a+Math.round(Math.sin(k/4+s)*1.6);p(q,k,1);p(q+1,k,0);if(k%3===0)p(q-1,k,2);if(k%3===1)p(q+2,k,1)}
  if(i===1){const br=(a,b,t,l,d)=>{for(let k=0;k<l;k++){a+=Math.cos(t);b+=Math.sin(t);p(a,b,1);p(a+1,b,0);p(a-1,b,2)}if(d<2){br(a,b,t+.6,l*.7,d+1);br(a,b,t-.55,l*.7,d+1)}};br(0,-1,1.57,10,0)}
  if(i===2)for(let a=0;a<200;a++){const t=a/200*3.14;for(let r=8;r<13;r++)p(Math.cos(t)*r,Math.sin(t)*r*1.6,r===8||r===12?0:t>1.8?2:1)}
  if(i===3){for(let a=-11;a<12;a++)for(let b=0;b<17;b++)p(a,b,b===9||b===0||Math.abs(a)>10?0:b>9?2:1);for(const a of[-7,7])for(let b=0;b<17;b++)p(a,b,2);for(let b=7;b<12;b++)for(let a=-1;a<2;a++)c.px(cx+a,by-b,K.gold)}
  if(i===4){for(let a=-9;a<10;a++)for(let b=0;b<14;b++)if(Math.abs(a)<10-(b>9?0:1))p(a,b,Math.abs(a)>7?0:a<-2?2:1);for(let a=-11;a<12;a++)for(let b=14;b<24;b++)if(Math.abs(a)<(24-b)*1.2)p(a,b,Math.abs(a)>(24-b)*1.2-1.4?0:a<0?2:1);for(let b=0;b<7;b++)for(let a=-2;a<3;a++)p(a,b,0)}
  if(i===5){for(const[a,b,r]of[[-5,4,4],[3,10,5],[-3,18,3],[5,22,2]])for(let k=0;k<40;k++){const t=k/40*6.283;p(a+Math.cos(t)*r,b+Math.sin(t)*r,t>1.6&&t<3.6?2:1)}}}
 P.btn(c,ix+iw-55,iy+168,50,20,'저장',{kind:'go',F:F11});P.shop(c,322,16);c.save('ui/b5.png')}
