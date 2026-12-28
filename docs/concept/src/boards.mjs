import {Cv,K,GR,F7,F9,F11,FB,tag,coin,btn} from './cv.mjs';import {FISH,INFO} from './fishes.mjs';import {ring} from './ui.mjs';
const NV=0x1c2340,NV2=0x263054;
{ // lineup by grade
 const c=new Cv(640,452);c.rect(0,0,640,452,NV);c.text('물고기 12종 · 등급',16,14,K.cream,FB);c.text('종마다 정지 그림 1장. 헤엄은 코드로 표현 (좌우 반전, 둥실거림, 열 단위 물결)',150,16,0x9aa6c0,F9);
 const V={minnow:[4,360,6],crucian:[6,325,9],bluegill:[8,286,12],carp:[12,259,19],trout:[24,205,36],catfish:[34,205,55],mandarin:[42,170,80],salmon:[80,136,130],eel:[100,126,170],sturgeon:[170,107,300],goldkoi:[210,91,520],moonwhale:[330,78,1200]};
 const S={minnow:80,crucian:84,bluegill:78,carp:102,trout:96,catfish:98,mandarin:98,salmon:100,eel:108,sturgeon:94,goldkoi:94,moonwhale:124};
 const rows=[[['minnow','crucian','bluegill','carp'],34,96],[['trout','catfish','mandarin'],136,100],[['salmon','eel','sturgeon'],242,100],[['goldkoi','moonwhale'],348,100]];
 const G=Object.fromEntries(INFO.map(([k,n,g])=>[k,[n,g]]));
 for(const[ks,y,h]of rows){const w=Math.floor((612-(ks.length-1)*6)/ks.length);ks.forEach((k,i)=>{const x=14+i*(w+6),[n,g]=G[k],[A,B,D]=GR[g],v=V[k];c.rr(x,y,w,h-2,D,3);c.rr(x+1,y+1,w-2,h-4,A,3);c.rr(x+3,y+3,w-6,h-8,NV2,2);
  const p=FISH[k](S[k]).pb;c.spr(p,x+(w>>1)-(p.w>>1)+(ks.length===4?0:ks.length===3?33:20),y+(h>>1)-(p.h>>1)-(ks.length<4?0:2)+(k==='moonwhale'?-3:0));
  if(ks.length===4){c.text(n,x+8,y+8,K.cream,F11);tag(c,g,x+w-7,y+7,{al:'r'});c.text(`체력 ${v[0]}`,x+8,y+h-16,0xb9c6d8,F9);c.text(`판정 ${v[1]}ms`,x+w-8,y+h-16,0xb9c6d8,F9,{al:'r'})}
  else{c.text(n,x+9,y+9,K.cream,F11);tag(c,g,x+9,y+24);c.text(`체력 ${v[0]}`,x+9,y+h-42,0xb9c6d8,F9);c.text(`판정 ${v[1]}ms`,x+9,y+h-29,0xb9c6d8,F9);coin(c,x+9,y+h-19);c.text(v[2].toLocaleString('en-US'),x+21,y+h-16,K.gold,F9)}})}
 c.save('ui/b1.png')}
{ // skill check + palette
 const c=new Cv(640,360);c.rect(0,0,640,360,NV);c.text('스킬 체크 시안',16,14,K.cream,FB);c.text('회색 도형으로 먼저 만들고 같은 크기의 그림으로 교체',118,16,0x9aa6c0,F9);
 const T=[['대기','바늘이 다가옴',18],['성공','피해 x1, 콤보 +1',38],['완벽','피해 x2, 콤보 +1',52],['실패','콤보 끊김, 0.8초 쉼',96]];
 T.forEach(([t,d,n],i)=>{const x=84+i*122;c.rr(x-55,34,112,206,NV2,3);ring(c,x,80,34,{z:52,w:46,p:15,n,trail:1,gray:1});ring(c,x,164,34,{z:52,w:46,p:15,n,trail:1});if(i===3){for(let k=0;k<3;k++)for(let q=-9;q<=9;q++)for(let w=0;w<2;w++){c.px(x+q+w,164+q,K.red);c.px(x-q+w,164+q,K.red)}}if(i===1)c.text('성공',x,162,K.teal3,FB,{al:'c'});if(i===2)c.text('완벽!',x,162,K.gold2,FB,{al:'c'});c.text(t,x,208,i===3?0xe98a72:i===2?K.gold2:K.cream,F11,{al:'c'});c.text(d,x,225,0xb9c6d8,F9,{al:'c'})});
 {const x=578;c.rr(x-55,34,104,206,NV2,3);c.text('느긋한 릴',x-3,44,K.cream,F11,{al:'c'});c.text('달빛고래 기준',x-3,58,0xb9c6d8,F9,{al:'c'});[['강화 전',360,78],['5단계',252,111]].forEach(([s,v,ms],k)=>{const y=80+k*76;c.text(s,x-46,y,K.gold,F9);c.text(`${v}도/초`,x+41,y,0xb9c6d8,F9,{al:'r'});c.rr(x-48,y+14,90,12,K.plum,2);c.rect(x-47,y+15,88,10,0x4d3a52);const w=Math.round(ms*.5);c.rect(x-3-(w>>1),y+15,w,10,K.teal);c.rect(x-3-(w/6|0),y+15,Math.round(w/3),10,K.gold);c.text(`판정 ${ms}ms`,x-3,y+31,K.cream,F9,{al:'c'})})}
 c.text('팔레트 (참고 이미지에서 측정한 색을 바탕으로 정리)',16,254,K.cream,F11);
 const P=[['물/밤',[0x0d1226,0x192236,0x283a60,0x365078,0x5a7f9a,0x9cc4b8]],['나무',[0x2d2020,0x44302c,0x614536,0x835d42,0xa97c52,0xd2a86c]],['풀',[0x22271f,0x333822,0x4a5029,0x6a7436,0x95984c,0xc6c46c]],['UI 틀',[0xa4525a,0xc4705a,0xdb885c,0xf4b982]],['UI 종이',[0xb5a592,0xcfc3ac,0xe2cf8e,0xf6f2d3]],['강조',[0x8f7ab0,0xbba9d6,0x4f8a9a,0x73b0b3,0xc9525a,0xf4c84e]],['외곽선',[0x2b2132,0x43303f,0x6a4458]]];
 let x=16,y=270;for(const[n,C]of P){const w=C.length*22+10;if(x+w>630){x=16;y+=43}c.text(n,x,y+4,0xb9c6d8,F9);C.forEach((q,i)=>{c.rect(x+i*22,y+15,22,18,q)});x+=w+8}
 c.save('ui/b2.png')}
