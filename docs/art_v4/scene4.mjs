// 낚시터 부품을 굽는다: node scene4.mjs <출력 폴더>. A2 시안의 가로등부터 오른쪽까지를 따른다. 빛은 넣지 않는다.
import fs from 'node:fs';
import {W,H,Layer,save,union,where,OUT,noise,hash,flat,dome,colV,colH,shapePoly,shapeCurve,shapeEllipse,shapeRect,WOOD,GRASS,SOIL,DEEP,BLUE,MINT,PURP,SKIN,IRON,WARM} from './kit4.mjs';
const G=37,WL=38; // 풀 윗줄, 수면
// 연못 단면의 왼쪽과 오른쪽 벽
const wallL=y=>{const t=(y-WL)/21;return 38+Math.round(27*t**1.55+(hash(0,y>>1,3)-.5)*1.4)},wallR=y=>{const t=(y-WL)/21;return 123-Math.round(25*t**1.6+(hash(1,y>>1,4)-.5)*1.4)},inPond=(x,y)=>y>=WL&&y<59&&x>=wallL(y)&&x<=wallR(y);
// ---- 땅
{const L=new Layer('ground');
 L.fill(shapeRect(0,G,W,64-G),(x,y)=>{if(inPond(x,y)||(y<WL&&x>37&&x<124))return null;const g=y-G,deep=2+Math.round(noise(x/2.3,1,5)*2.4);
  if(g<=deep)return GRASS[g===0?(hash(x,1,8)>.35?3:4):g===1?(hash(x,2,8)>.3?3:2):g===deep?1:2];
  if(y>58)return DEEP;if(y>47)return((x>>1)+(y>>1))&1?SOIL[1]:SOIL[y>54?1:2]===SOIL[1]?0x64434a:SOIL[2];
  const c=noise(x/2.2,y/1.6,11);return c>.7?SOIL[3]:c>.62?SOIL[4]:c<.2?SOIL[1]:SOIL[2]},
  // 흙덩이마다 살짝 솟은 노멀
  {kind:'soil',at(x,y,F){const e=.9,a=noise((x+e)/2.2,y/1.6,11)-noise((x-e)/2.2,y/1.6,11),b=noise(x/2.2,(y+e)/1.6,11)-noise(x/2.2,(y-e)/1.6,11),g=y-G,q=y>47&&y<59?.12:.55;F.u=x;F.v=y;F.du=F.dv=F.k=1;F.dz=0;F.nx=g<2?(hash(x,3,2)-.5)*.7:-a*q;F.ny=g===0?-.85:g===1?-.5:g<5?.15:-b*q;return true}});
 L.fill(shapeRect(0,0,1,1),()=>null);
 // 벽의 안쪽 면은 물 쪽을 본다
 for(let y=WL;y<59;y++){L.pb.setNormal(wallL(y)-1,y+4,.6,-.35);L.pb.setNormal(wallR(y)+1,y+4,-.6,-.35)}
 // 풀잎과 조약돌
 for(const[x,h,s]of[[1,3,0],[4,2,1],[9,3,0],[12,2,1],[31,3,1],[33,4,0],[35,2,1],[126,3,0],[129,4,1],[132,3,0],[135,2,1],[138,3,0]])for(let k=1;k<=h;k++)L.px(x+(k===h?(s?1:-1):0),G-k,GRASS[k===h?4:3],s?.5:-.5,-.5);
 for(const[x,y,w]of[[5,43,3],[20,45,2],[29,42,2],[128,44,3],[134,42,2]])for(let i=0;i<w;i++){L.px(x+i,y,IRON[3],i===0?-.5:i===w-1?.5:0,-.6);L.px(x+i,y+1,IRON[2],0,.4)}
 save(L)}
// ---- 연못: 뒤쪽(불투명), 물풀, 앞쪽 물(반투명), 수면
{const L=new Layer('pond_back');L.fill(shapeRect(36,WL,90,21),(x,y)=>{if(!inPond(x,y))return null;const d=(y-WL)+Math.round((noise(x/9,2,6)-.5)*5);return d>14?BLUE[0]:d>7?BLUE[1]:BLUE[2]});
 for(const[x,y,rx,ry]of[[64,57,4,2],[101,55,5,3],[91,58,3,1.6]])L.fill(shapeEllipse(x,y,rx,ry),(a,b)=>!inPond(a,b)?null:b<y?0x5a678e:0x424c78,dome(x,y,rx,ry));save(L)}
const weeds=t=>{const L=new Layer('weeds');for(const[x,h,s]of[[55,6,0],[59,9,1],[84,5,2],[106,9,3],[110,6,4]])for(let k=0;k<h;k++){const y=57-k-(x<57?6:x>108?7:x>104?4:0),q=x+Math.round(Math.sin(k/2.2+s+t)*1.1);if(!inPond(q,y))continue;L.px(q,y,k>h-3?0x5fae8c:0x3f8272,.2,-.2);if(k%3===1&&inPond(q+1,y))L.px(q+1,y,0x4f9a7e,.5,0)}return L};
{const f=[0,1,2,3].map(i=>weeds(i/4*2*Math.PI)),b=union(...f);f.forEach((l,i)=>save(l,{id:'weeds_'+i,box:b}))}
{const L=new Layer('pond_front');L.fill(shapeRect(36,WL+1,90,20),(x,y)=>inPond(x,y)?(y-WL+Math.round((noise(x/8,4,9)-.5)*4)>9?BLUE[1]:BLUE[2]):null);save(L,{alpha:(x,y)=>y<WL+4?90:115})}
const surf=i=>{const L=new Layer('surface'),t=i/4*2*Math.PI;for(let x=wallL(WL);x<=wallR(WL);x++){const w=Math.sin(x*.42+t)+Math.sin(x*.19-t+1);L.px(x,WL,w>.9?BLUE[5]:w>-.4?BLUE[4]:BLUE[3],w*.35,-.75)}
 // 빛을 받으면 반짝이는 잔물결. 색은 게임의 조명이 정한다
 for(const[x,y,w,s]of[[60,1,5,0],[72,1,8,1],[82,1,6,2],[67,2,6,3],[78,2,7,0],[90,1,5,3],[73,3,5,2],[84,3,4,1],[96,2,3,0],[79,5,3,3],[52,1,4,2],[104,1,4,1]]){if((s+i)%4===3)continue;const o=((s+i)%4)-1;for(let k=0;k<w-(s+i)%2;k++)L.px(x+k+o,WL+y,BLUE[(s+i)%4===1?5:4],0,-.9)}return L};
{const f=[0,1,2,3].map(surf),b=union(...f);f.forEach((l,i)=>save(l,{id:'surface_'+i,box:b}))}
// ---- 선착장. 나뭇결은 가로로 흐른다
const plank=(L,x,y,w,h,s=1,dark=0)=>L.fill(shapeRect(x,y,w,h),(a,b)=>{const r=b-y,n=noise(a/4.5,b*1.7+s*9,s);return WOOD[Math.max(0,(r===0?4:n>.68?4:n<.3?2:3)-dark)]},h>1?{kind:'plank',at(a,b,F){F.u=a;F.v=b;F.du=F.dv=F.k=1;F.dz=0;F.nx=a===x?-.5:a===x+w-1?.5:0;F.ny=b===y?-.85:b===y+h-1?.6:0;return true}}:colH(y+1,1));
const post=(L,x,y,w,h,s=1,dark=0)=>L.fill(shapeRect(x,y,w,h),(a,b)=>{const n=noise(a*1.4+s*7,b/4,s);return WOOD[Math.max(0,(b===y?4:n>.7?4:n<.28?2:3)-dark)]},{kind:'post',at(a,b,F){F.u=a;F.v=b;F.du=F.dv=F.k=1;F.dz=0;F.nx=w<2?0:((a-x)/(w-1)*2-1)*.75;F.ny=b===y?-.7:0;return true}});
{const L=new Layer('dock_back');post(L,48,27,3,29,5,2);post(L,28,27,3,10,6,2);post(L,33,27,2,10,7,2);post(L,60,27,3,29,8,2);save(L)}
{const L=new Layer('dock');
 // 계단 옆판
 L.fill(shapePoly([[33,28],[37,28],[29,37],[24,37]]),(x,y)=>noise(x/3,y/3,4)>.6?WOOD[3]:WOOD[2],{kind:'side',at(x,y,F){F.u=x;F.v=y;F.du=F.dv=F.k=1;F.dz=0;F.nx=.35;F.ny=.35;return true}});
 plank(L,12,34,20,1,3);plank(L,15,31,20,1,4);plank(L,18,28,20,1,5);for(const[x,y]of[[13,35],[16,32],[19,29]]){L.fill(shapeRect(x,y,8,2),(a,b)=>WOOD[1],colH(y-1,3,.6))}
 plank(L,21,25,45,3,1);for(const x of[27,34,46,53,60])for(let y=26;y<28;y++)L.px(x,y,WOOD[1]);for(const x of[24,31,38,50,57,64])L.px(x,26,WOOD[1]);
 post(L,41,21,3,24,2);post(L,60,21,3,4,3);
 // 이끼
 for(const x of[22,23,37,38,39,55,56])L.px(x,25,GRASS[2],0,-.8);for(const x of[38,55])L.px(x,26,GRASS[1],0,.2);
 save(L)}
// ---- 가로등
{const L=new Layer('lamp_post');post(L,24,-3,3,28,9);plank(L,27,-2,9,2,7);L.fill(shapeCurve([[27,5],[30,3],[32,0]],{width:1.2}),WOOD[3],dome(28,5,5,5,.6));L.px(26,-3,WOOD[5],.4,-.8);save(L)}
const GLASS=[5,6,7,8].flatMap(y=>[32,33,34].map(x=>[x,y]));
{const L=new Layer('lantern');L.px(33,0,IRON[2],0,0);L.px(33,1,IRON[1]);L.px(33,2,IRON[2]);
 L.text(30,3,['..###..','.#####.','.#ggg#.','.#ggg#.','.#ggg#.','.#ggg#.','#######'].map((r,i)=>r),{'#':[(x,y)=>y<5||y===9?IRON[2]:IRON[1],dome(33,6,4,4,.8)],g:[0x8f7f6a,flat]});save(L)
 // 켜졌을 때만 위에 얹는 유리. 조명을 받지 않고 스스로 밝다
 const E=new Layer('lantern_lit');for(const[x,y]of GLASS)E.px(x,y,x===33?(y===6||y===7?WARM[3]:WARM[2]):y===8?WARM[1]:WARM[2]);save(E,{normal:false})}
// ---- 양동이: 빈 것, 물고기가 든 것, 가득 찬 것
const bucket=n=>{const L=new Layer('bucket');const X=30,Y=17;L.fill(shapeCurve([[X,Y+1],[X+1,Y-2],[X+4,Y-3],[X+7,Y-2],[X+8,Y+1]],{width:1}),IRON[1],flat);
 if(n)for(const[x,h,c,d]of[[X+2,3,0x6fa58f,0x9fd0b0],[X+5,4,0xde7f4c,0xf4b070],...(n>1?[[X+6,2,0x6c8db4,0xa9c6dc]]:[])]){L.px(x,Y-h,c,-.4,-.5);L.px(x+(x&1?1:-1),Y-h-1,d,-.4,-.6);L.px(x+1,Y-h-1+(x&1),d,.4,-.6);for(let k=0;k<h;k++)L.px(x,Y-k,c,0,-.2)}
 L.text(X,Y,['#########','#=======#','.#######.','.ooooooo.','.#######.','.#######.','.ooooooo.','..#####..'],{'#':[(x,y)=>y===Y?IRON[4]:IRON[3],colV(X+4,4.4,.9)],'=':[n?0x3f6d92:IRON[1],flat],o:[IRON[2],colV(X+4,4.4,.9)]});return L};
{const f=[0,1,2].map(bucket),b=union(...f);f.forEach((l,i)=>save(l,{id:'bucket_'+i,box:b}))}
// ---- 갈대
const reeds=t=>{const L=new Layer('reeds');for(const[x,h,s,c]of[[107,24,0,1],[111,28,1,0],[114,25,2,1],[117,30,3,1],[120,22,4,0],[104,17,5,0],[109,14,6,0],[122,15,7,0]]){let q=x,y=51;for(let k=0;k<h;k++){y=51-k;q=x+Math.round((k/h)**2*((s&1?-2:2)+Math.sin(t+s)*.9));L.px(q,y,k<14?(k<12?0x3a6a5c:GRASS[1]):k%5===2?GRASS[3]:GRASS[2],s&1?-.45:.45,-.2)}
  if(c)for(let k=0;k<5;k++)for(let i=0;i<2;i++)L.px(q+i-(s&1),y-k-1,k===4?WOOD[4]:hash(i,k,s)>.6?WOOD[3]:WOOD[2],i?.6:-.6,k===4?-.6:0);else L.px(q+(s&1?-1:1),y,GRASS[4],0,-.6)}return L};
{const f=[0,1,2,3].map(i=>reeds(i/4*2*Math.PI)),b=union(...f);f.forEach((l,i)=>save(l,{id:'reeds_'+i,box:b}))}
// ---- 고양이 귀 소녀. 민트색 긴 머리, 꼬리, 보라색 옷
const girl=(id,{lean=0,eyes='o',arm=0,tail=0,mouth=0})=>{const L=new Layer(id),X=43,Y=6;const hm={m:[(x,y)=>hash(x>>1,y,6)>.72?MINT[3]:MINT[2],dome(X+9-lean,Y+7,7,7,.8)],d:[MINT[1],dome(X+9-lean,Y+7,7,7,.8)],l:[MINT[3],dome(X+9-lean,Y+7,7,7,.7)],p:[0xf0a9a0,flat]};
 // 꼬리
 const T=tail?[[X+4,Y+17],[X+1,Y+18],[X-1,Y+16],[X-1,Y+13]]:[[X+4,Y+18],[X+1,Y+19],[X-1,Y+22],[X-3,Y+23],[X-4,Y+21]];L.fill(shapeCurve(T,{width:2.2}),(x,y)=>hash(x,y,3)>.7?MINT[3]:MINT[2],dome(X,Y+19,5,5,.7));{const[a,b]=T.at(-1);L.px(a,b,MINT[4],-.4,-.6)}
 // 등으로 내려온 머리
 L.text(X+1-lean,Y+9,['..mmm.....','.mmmmm....','.mmdmm....','mmmdmmm...','mmmdmmm...','mmdmmmm...','mmdmmdm...','mmdmmdm...','.mmmmd....','.mmdm.....','..md......'],{m:[(x,y)=>(x*3+(y>>2))%5===0?MINT[3]:MINT[2],colV(X+5-lean,4.5,.8)],d:[MINT[1],colV(X+5-lean,4.5,.8)]});
 // 다리: 무릎이 난간 밖으로 나오고 발은 물 위에 걸친다
 L.text(X+8,Y+18,['sss....','sssss..','.ssws..','...sw..','...ss..','...vv..','...vvv.'],{s:[SKIN[1],colV(X+12,2.5,.6)],w:[SKIN[2],flat],v:[PURP[0],dome(X+12,Y+24,3,2,.6)]});
 // 옷
 L.text(X+5-Math.round(lean/2),Y+12,['..vvvv...','.vvvvvv..','.vvVvvv..','.vvVvvvv.','.vVvvvvv.','vvvvvvvvv','vvvVvvVvv','.uuuuuuu.'],{v:[(x,y)=>hash(x>>1,y>>1,5)>.8?PURP[2]:0x7d469b,dome(X+9,Y+16,5.5,5,.8)],V:[PURP[1],dome(X+9,Y+16,5.5,5,.8)],u:[PURP[0],colH(Y+17,3,.7)]});
 // 얼굴과 앞머리
 L.text(X+3-lean,Y,['.m.......m..','.mm.....mm..','.mpm...mpm..','.mmmlllmmm..','mmmllllmmmm.','mmmmlllmmmmm','mmmmmmmmmdmm','mmmdmmsmmsdm','mmmdsssssssm','mmd.........','mmd.........','mdm.........','.dd.........'],{...hm,s:[SKIN[1],flat]});
 const f=eyes==='o'?['sesssse','sesssse','ssssssr','.sssss.']:eyes==='!'?['sesssse','sesssse','rssossr','.sssss.']:['sssssss','eessees','rssossr','.sssss.'];
 L.text(X+7-lean,Y+9,f.map(r=>r),{s:[SKIN[2],dome(X+10-lean,Y+9,6,6,.45)],e:[0x35284a,flat],r:[0xf2a493,flat],o:[0xb0505a,flat]});for(const y of[9,10,11])L.px(X+14-lean,Y+y,MINT[y===11?1:2],.7,0);
 // 팔과 손
 const a=arm?[[X+8,Y+15],[X+12,Y+14],[X+15,Y+11]]:[[X+9,Y+14],[X+12,Y+16],[X+15,Y+15]];L.fill(shapeCurve(a,{width:arm?2.1:2.6}),(x,y)=>PURP[2],dome(a[1][0],a[1][1],5,2.4,.7));const[hx,hy]=a[2];L.rect(hx,hy-1,2,2,SKIN[2],dome(hx+.5,hy-.5,1.5,1.5,.6));return L};
const girls=[girl('girl_idle',{}),girl('girl_pull',{lean:1,eyes:'!',arm:1,tail:1}),girl('girl_happy',{lean:1,eyes:'^',arm:1,tail:1})];
{const b=union(...girls);for(const l of girls)save(l,{box:b})}
// ---- 낚싯대 5종, 줄, 찌, 물 튐
const HAND=[[59,20],[59,16]],TIP=[[78,6],[72,3]],MID=[[69,13],[63,4]];
const RODS=[[WOOD[3],WOOD[4],WOOD[2]],[0xb8434f,0xe07a6c,0x6b4a5a],[0x4f9ab0,0x9adbd6,0x3f5890],[0xe6dcc0,0x9a7058,0x7a5144],[0xe0a63a,0xffe28a,0x8a4f9c]];
const rod=(i,pull)=>{const L=new Layer(`rod_${i}${pull?'_pull':''}`),h=HAND[pull],m=MID[pull],t=TIP[pull],[a,b,g]=RODS[i];let last='';for(let k=0;k<=80;k++){const u=k/80,x=Math.round((1-u)**2*h[0]+2*u*(1-u)*m[0]+u*u*t[0]),y=Math.round((1-u)**2*h[1]+2*u*(1-u)*m[1]+u*u*t[1]);if(last===x+','+y)continue;last=x+','+y;L.px(x,y,u<.2?g:(x+y)%5===0?b:a,-.4,-.6)}
 L.px(h[0]-1,h[1]+2,g,-.3,0);L.px(h[0]-1,h[1]+1,g,-.3,0);L.px(h[0]+1,h[1]+1,IRON[3],.2,-.5);L.px(h[0]+2,h[1]+1,IRON[2],.6,0);L.px(h[0]+1,h[1]+2,IRON[2],0,.5);return L};
{const f=[0,1,2,3,4].flatMap(i=>[rod(i,0),rod(i,1)]),b=union(...f);for(const l of f)save(l,{box:b})}
export const BOB=[86,WL];
for(const[id,p]of[['line',0],['line_pull',1]]){const L=new Layer(id),t=TIP[p];for(let k=0;k<=60;k++){const u=k/60;L.px(Math.round(t[0]+(BOB[0]-t[0])*u**(p?1:1.5)),Math.round(t[1]+1+(BOB[1]-3-t[1])*u),0xd9dbe8,0,-.2)}save(L)}
{const L=new Layer('bobber');L.text(BOB[0]-1,WL-3,['.i.','rrr','rrR','www','.w.'],{i:0x6a3f44,r:[0xd9534f,dome(BOB[0],WL-1,2,2,.8)],R:[0xb03c48,dome(BOB[0],WL-1,2,2,.8)],w:[0xf4ead6,dome(BOB[0],WL-1,2,2.4,.8)]});save(L)}
[[[-4,-2],[-3,-4],[3,-4],[5,-2],[0,-5]],[[-6,-2],[-5,-5],[5,-5],[7,-3],[-1,-7],[2,-6]],[[-7,0],[-6,-3],[7,-2],[8,0],[-2,-4]]].forEach((d,i)=>{const L=new Layer('splash_'+i);for(const[x,y]of d){L.px(BOB[0]+x,WL+y,BLUE[5],0,-.6);if(i<2)L.px(BOB[0]+x,WL+y+1,BLUE[4],0,0)}save(L)});
fs.writeFileSync(`${OUT}/scene.json`,JSON.stringify(where));
