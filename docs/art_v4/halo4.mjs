// 등불 둘레의 빛무리. 바탕화면에 빛을 더하는 그림이라 색이 곧 밝기다: node halo4.mjs <출력 폴더>
import {savePng} from './png.mjs';const OUT=process.argv[2]??'out',R=26,S=R*2+1,o=new Uint8Array(S*S*4);
for(let y=0;y<S;y++)for(let x=0;x<S;x++){const k=Math.max(0,1-Math.hypot(x-R,y-R)/R),s=Math.ceil(k*k*6)/6,j=(y*S+x)*4;o[j]=95*s;o[j+1]=52*s;o[j+2]=18*s;o[j+3]=255}savePng(OUT+'/halo.png',S,S,o);
