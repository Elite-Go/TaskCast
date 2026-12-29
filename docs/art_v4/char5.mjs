// 낚시꾼 새 시안 3종 (기다리는 자세): node char5.mjs <출력 폴더>
// 첨부 그림처럼 바깥 선 없이 단색 면으로 나누고, 두 팔과 두 다리를 서로 다른 밝기로 떼어 놓는다. 그림에 빛은 넣지 않는다.
// 좌표: 0행은 머리 꼭대기, 24행이 선착장 바닥. 두 손은 낚싯대 손잡이(20,20)에 온다.
import fs from 'node:fs';
import {Layer,save,union,where,OUT,flat,dome,colV,colH,shapeCurve} from './kit4.mjs';
const X=38,Y=1;
const hex=s=>parseInt(s,16);
/** 글자마다 색 하나. form은 부위 전체의 둥근 정도 */
const part=(L,P,x,y,rows,form)=>{const m={};for(const r of rows)for(const k of r)if(k!=='.'){if(P[k]==null)throw Error(L.id+' '+k);m[k]=[hex(P[k]),form??flat]}L.text(X+x,Y+y,rows,m)};
const D=(cx,cy,rx,ry,k)=>dome(X+cx,Y+cy,rx,ry,k);
const near=(L,P,a,sh,cuff)=>{const q={...P,A:P[a],S:P[sh],C:P[cuff??a]};part(L,q,6,17,['AAA.........','AAAA........','SAAAA.......','SAAAAAAAAAAC','.SAAAAAAAAAC','..SSSSSSSSSS'],D(11,19.5,7,4,.75));hand(L,P,18,20)};
const far=(L,P,a,cuff)=>{const q={...P,A:P[a],C:P[cuff??a]};part(L,q,14,17,['AA....','AAAAAC','.AAAAC'],D(16,18.5,4,2.5,.6));hand(L,P,20,18)};
const hand=(L,P,x,y,k='w')=>part(L,P,x,y,[k+k,k+'p'],D(x+.5,y+.5,1.6,1.6,.5));
/** 얼굴 10x7. L 속눈썹, W 흰자, i·j 눈동자, r 볼, o 입 */
const face=(L,P,x,y,mouth='.oo.')=>part(L,P,x,y,['pppppppppp','wLLLwwLLLw','LwWiwwWiwL','wwijwwijww','rrwwwwwwrr','.ww'+mouth.replaceAll('.','w')+'ww.','..wwwwww..'],D(x+4.5,y+3,7,6,.4));
const legs=(L,P,x,y,far,near)=>{part(L,P,x+5,y,far,colV(X+x+6.5,2.4,.6));part(L,P,x,y,near,colV(X+x+1.5,2.4,.6))};
/** 목 뒤로 보이는 머리. 턱 옆에 바탕이 비치지 않게 막는다 */
const nape=(L,P,k,n=3)=>part(L,P,6,13,Array(n).fill(k.repeat(11)),D(11,10,9,8,.8));
const out={};
// ---- P1 바닷가 마녀: 넓은 챙 모자, 긴 민트 머리, 남보라 망토옷 (첫 번째 그림의 팔레트)
{const P={n:'303a5e',v:'5d6895',u:'7280b0',m:'c3e2da',b:'67a7cd',w:'fff3dd',p:'f3d7b4',L:'303a5e',W:'ffffff',i:'4a7fb4',j:'8fd0dc',r:'f3cdb8',o:'e3a598'},L=new Layer('p1');
 part(L,P,0,13,['..mmmmm','..mmmmm','.mmmmmb','.mmmmbb','.mmmbbb','mmmmbbb','mmmbbbb','mmmbbbb','mmmbbb.','.mmbbb.','.mmbb..','..mb...'],D(4,17,5,8,.8));
 nape(L,P,'b',4);far(L,P,'n');
 part(L,P,5,15,['....ppp....','...vvvvvv..','..vvnvvnvv.','.vvvvnnvvvv','.vvvvvvvvvv','.vvvvvvvvvv','.vvvvvvvvvvv','vvvvvvvvvvvvvv','vvvvvvvvvvvvvvv','nnnnnnnnnnnnnnn'],D(11,20,8,7,.8));
 legs(L,P,12,25,['pp.','nnn','nnn','nnn','nnn','nnnn'],['ww.','vvv','vvv','vvv','vvv','nnnn','nnnn']);
 near(L,P,'u','n');
 part(L,P,3,6,['..mmmmmmmmmmmm.','.mmmmmmmmmmmmmm','.mmmmmmmmmmmmmm','.mmmmmmmmmmmmmm','mmmm..........m','mmmb..........b','mmmb..........b','mmmb..........b','mmbb..........b','mmbb.........bb','.mbb.........b.'],D(11,10,9,8,.8));
 face(L,P,7,8);part(L,P,7,7,['mmmmmmmmmm','mmpmmmmpmm'],D(11,10,9,8,.8));
 part(L,P,1,0,['.......vvvvvv','.....vvvvvvvvvv','.....vvvvvvvvvv','.....vvvvvvvvvvv','....bbbbbbbbbbbb','..vvvvvvvvvvvvvvvv','.vvvvvvvvvvvvvvvvvv.','.nvvvvvvvvvvvvvvvvn.'].map((r,i)=>i===7?'.nn..............nn.':r),D(10,4,11,6,.8));out.p1=L}
// ---- P2 우비 소녀: 보글보글한 보라색 단발, 노란 우비, 분홍 소매단 (두 번째 그림의 팔레트)
{const P={h:'a08cc1',s:'766cc3',y:'f4d57a',a:'f3b96f',k:'f3a5b3',e:'f88497',w:'fdebe1',p:'f7c7c3',L:'393955',W:'ffffff',i:'5f55b4',j:'a99bea',r:'f88497',o:'f88497',l:'bebee4',c:'dae8e8'},L=new Layer('p2');
 nape(L,P,'s',4);far(L,P,'a','e');
 part(L,P,5,15,['....ppp....','..aayyyyaa.','.aayyccyyaa','.yyyyccyyyy','.yyyyyayyyy','.yyyyyayyyy','.yyyyyayyyyy','yyyyyyyyyyyyyy','yyyyyyyyyyyyyyy','kkkkkkkkkkkkkkk'],D(11,20,8,7,.8));
 legs(L,P,12,25,['pp.','pp.','sss','sss','sss','ssss'],['ww.','ww.','lll','lll','lll','llll','ssss']);
 near(L,P,'y','a','k');
 part(L,P,2,1,['......hhhhhh','....hhhhhhhhhh','...hhhhhhhhhhhh','..hhhhllhhllhhhh','.hhhhllhhhllhhhhh','.hhhhhhhhhhhhhhhh','hhhshhhhhhhhhhhhhh','hhhhhhhhhhhhhhhhhh','hhhhh..........hhh','hhhhh..........hhh','hhshs..........shh','hhshs..........shh','shhhs..........shh','.shhh.........hhs.','.sshhs.......shs..','...sss.......ss...'],D(10.5,8,10,9,.8));
 face(L,P,7,8);part(L,P,6,6,['hhshhhhhhshh','hhhhshhhhhhh','hphhhphhhhph'],D(10.5,8,10,9,.8));
 part(L,P,4,3,['.yy','yya','.a.'],D(5,4,2,2,.6));out.p2=L}
// ---- P3 겨울 낚시꾼: 남색 비니, 갈색 땋은 머리, 파란 스웨터 (네 번째 그림의 팔레트)
{const P={h:'cea285',s:'8e6758',q:'43578a',t:'6697bf',u:'39316c',n:'15183b',g:'714e55',d:'533746',w:'ffe3c5',p:'f0bfa2',L:'33203a',W:'f8f6e9',i:'9a5a3c',j:'e9a35c',r:'f2a393',o:'d98078',f:'f8f6e9',c:'c9ccd6'},L=new Layer('p3');
 nape(L,P,'s',3);far(L,P,'q');
 part(L,P,5,15,['....ppp....','...tttttt..','..ttqqqqtt.','.tttttttttt','.tttqttqttt','.tttttttttt','.tttttttttttt','qqqqqqqqqqqqq','dgggggddddddddd','dggggggdddddddd'],D(11,20,8,7,.8));
 legs(L,P,12,24,['ddd','ddd','ddd','ddd','uuu','nnn','nnnn'],['ggg','ggg','ggg','ggg','qqq','nnn','nnnn','cccc']);
 near(L,P,'t','q');
 part(L,P,3,6,['.hhhhhhhhhhhhhh.','.hhhhhhhhhhhhhhh','hhhhhhhhhhhhhhhh','hhhh..........hh','hhhh..........hh','hhhs..........sh','hhhs..........sh','.hhs..........sh','.hhs.........sh.','..hs............'],D(11,9,9,8,.8));
 face(L,P,7,8);part(L,P,6,7,['hhhhhhhhhhhh','hhhshhpphhsh'],D(11,9,9,8,.8));
 // 땋은 머리: 앞 어깨로 내려온다
 part(L,P,3,15,['hhh','hhs','shh','hhh','hhs','shh','ff.','hh.'],D(4.5,18,2.5,5,.7));
 part(L,P,3,0,['.......ff.......','......ffff......','.....qqqqqq.....','...qqqqqqqqqq...','..qqqqqqqqqqqq..','..qqqqqqqqqqqqq.','.uutuutuutuutuu.','.uutuutuutuutuu.'],D(11,5,9,6,.8));out.p3=L}
const b=union(...Object.values(out));for(const l of Object.values(out))save(l,{box:b});
fs.writeFileSync(`${OUT}/char.json`,JSON.stringify(where));console.log(b);
