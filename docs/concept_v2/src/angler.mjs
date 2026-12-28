// 고양이 귀 마녀 낚시꾼 세 자세(기다림, 당김, 낚음)를 굽는다: node angler.mjs <출력 폴더>
// 팔레트와 디자인(마녀 모자, 긴 민트색 머리, 보라 망토옷)은 사용자가 준 그림을 따르고, 고양이 귀와 꼬리를 더했다.
// 그림은 44x52, 왼쪽 아래가 게임 좌표 (184, 41)이다. 손은 낚싯대가 시작하는 (40, 27), 당길 때 (38, 24)에 온다.
import fs from 'node:fs';import {Cv} from './cv.mjs';
const OUT=process.argv[2]??'out';fs.mkdirSync(OUT,{recursive:true});
const P={n:0x30385c,v:0x5c6894,m:0xc0e0d8,b:0x64a4cc,c:0x90c8d8,w:0xfdf1dc,p:0xf3d7b4};
// 줄마다 "행 열:그림"을 이어 쓴다. 0행은 귀 끝이고 모자가 그 위로 7행 더 있다. 점은 비움.
const TAIL=['33 22:mmm','34 22:mmb','35 22:mmb','36 22:mmb','37 21:mmmb','38 21:mmb','39 20:mmmb','40 13:mm','40 19:mmmb','41 13:mmm','41 18:mmmb','42 14:mmmmmmb','43 15:bmmmb'];
const TAIL_UP=['33 22:mmm','34 22:mmb','35 21:mmmb','36 20:mmmb','37 12:mm','37 19:mmmb','38 12:mmm','38 18:mmmb','39 13:mmmmmmmb','40 14:bmmmmb'];
const HAIR=['15 22:mmmm','16 21:mmmmm','17 20:mmmmmm','18 20:mmmmmb','19 19:mmmmmb','20 18:mmmmmbb','21 17:mmmmmbbb','22 16:mmmmmbbb','23 16:mmmmbbbb','24 15:mmmmbbbbb','25 15:mmmmbbbbb','26 14:mmmmbbbbb','27 14:mmmmbbbbb','28 14:mmmbbbbb','29 14:mmmbbbb','30 15:mmmbbb','31 15:mmbbb','32 16:mbb'];
const LEGS=['33 32:ppn','34 31:vvvn','35 31:vvvn','36 31:vvvn','37 31:vvvn','38 31:vvvn','39 31:nnnn','40 31:nnnn','30 33:wwvv','31 33:wwvvvv','32 33:wwvvvvv','33 34:pvvvvvv','34 35:vvvvvv','35 35:nvvvv','36 35:nvvvv','37 35:nvvvv','38 35:nvvvv','39 35:nvvvv','40 35:nvvvv','41 35:nvvvv','42 36:nnnn','43 36:nnnnn','44 36:nnnnnn'];
const BODY=['20 26:ppp','21 24:vvvvvvv','22 23:vvvvvvvvv','23 23:vvvvvvvvvv','24 22:vvvvvvvvvvv','25 22:vvvvvvvvvvv','26 22:vvvvvvvvvv','27 22:vvvvvvvvvv','28 22:vvvvvvvvvv','29 21:vvvvvvvvvvv','30 21:vvvvvvvvvvvv','31 21:vvvvvvvvvvvv','32 20:vvvvvvvvvvvvv','33 20:nnnnnnnnnnnnn'];
const ARM=['22 28:vvvv','23 28:nvvvvv','24 29:nvvvvvv','25 30:nvvvvvvv','26 31:nvvvvvvnww','27 31:nvvvvvvnwww','28 32:nnvvvvnppw','29 34:nnnn'];
const ARM_PULL=['22 28:vvvvvvvn','23 28:nvvvvvvvnww','24 29:nvvvvvvnwww','25 30:nvvvvvnppw','26 31:nnnnnn'];
const HEAD=['11 25:mmmmmmmm','12 24:mmmmmmmmmm','13 23:mmmmmmmmmmmm','14 23:mmmmmmmmmmmm','15 23:mmmmvvpvvmmm','16 22:mmmmwwbwwbwmm','17 21:mmmmmwwcwwcwbm','18 20:mmmmmmwwwwwwwbm','19 25:mwwwwwwbbm','20 25:mvpppvbbm','21 33:bm'];
const FACE_HAPPY=['15 26:mmmpmmm','16 26:wwwwwww','17 26:wvvwvvw','18 26:pwwwwwp','19 26:wwwvww'];
const HAT=['-6 22:nnn','-5 21:nnnnnn','-4 20:nn','-4 24:nnnn','-3 25:nnnn','-2 25:nnnnn','-1 25:nnnnn','0 24:nnnnnnn','1 24:nnnnnnn','2 24:nnnnnnnn','3 24:nnnnnnnn','4 24:nnnnnnnn','5 24:mmmmnnnn','6 24:nnnnmmmm','7 23:vvvvvvvvvv','8 19:vvvvvvvvvvvvvvvvvv','9 17:vvvvvvvvvvvvvvvvvvvvvv','10 16:vvvvvvvvvvvvvvvvvvvvvvvv','11 16:vvvvvvvvv','11 33:vvvvvvv','12 16:vvvvvvv','12 35:vvvvv','13 17:vvvvv','13 36:vvv','14 18:vvvv','15 19:vv'];
const EARS=['1 19:m','2 19:mm','3 19:mbm','4 19:mbbm','5 19:mbbmm','6 19:mmbbm','7 19:mmmmm','8 19:mmmm','1 36:m','2 35:mm','3 34:mbm','4 33:mbbm','5 32:mmbbm','6 32:mbbmm','7 32:mmmmm','8 33:mmmm'];
// 옅은 머리색이 밝은 바탕에 묻히지 않게 다른 그림처럼 바깥에 짙은 선을 두른다
const draw=(id,layers)=>{const c=new Cv(44,52);
 for(const[L,dx=0,dy=0]of layers)for(const s of L){const[,y,x,t]=s.match(/^(-?\d+) (\d+):(.*)$/);[...t].forEach((k,i)=>{if(k==='.')return;if(P[k]==null)throw Error(id+' '+s);c.px(+x+i+dx,+y+7+dy,P[k])})}
 {const d=c.d.slice(),a=(x,y)=>x>=0&&y>=0&&x<c.w&&y<c.h&&d[(y*c.w+x)*4+3]>0;for(let y=0;y<c.h;y++)for(let x=0;x<c.w;x++)if(!a(x,y)&&(a(x-1,y)||a(x+1,y)||a(x,y-1)||a(x,y+1)))c.px(x,y,P.n)}
 c.save(`${OUT}/${id}.png`)};
const back=L=>[L,-1];
draw('angler',[[TAIL],[HAIR],[BODY],[LEGS],[ARM],[HEAD],[HAT],[EARS]]);
draw('angler_pull',[[TAIL_UP],[HAIR],back(HAIR),[BODY],[LEGS],[ARM_PULL],back(HEAD),back(HAT),back(EARS)]);
draw('angler_happy',[[TAIL_UP],[HAIR],back(HAIR),[BODY],[LEGS],[ARM_PULL],back(HEAD),back(FACE_HAPPY),back(HAT),back(EARS)]);
