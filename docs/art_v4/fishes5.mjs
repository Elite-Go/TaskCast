// 월드 2~4의 물고기 15종. 그리는 법은 fishes.mjs와 같다: 등뼈(spine)를 따라 위(up)·아래(dn) 두께를 주고 지느러미를 붙인다.
import {fish,C,noise,rnd,scales} from './kit.mjs';
const R=(...a)=>a,box=(s,w,h)=>({size:s,W:Math.ceil(s*w),H:Math.ceil(s*h),cx:s*w/2,cy:s*h/2});
const WHITE=R(0x4a4458,0x9a94ac,0xb9bccb,0xd6dbe0,0xf0f3ee,0xfbfdf6,0xffffff);
const star=(F,x,y,c)=>{F.px(x,y,c)};
export const FISH2={
// ---- 산호 바다
clownfish(s){const A=R(0x4a1f2a,0x9c3f34,0xc9552c,0xe8762e,0xf79a3a,0xffbf5c,0xffe2a0);
 const F=fish({...box(s,1.2,.86),spine:[[.44,.03],[.24,.0],[0,-.01],[-.2,.0],[-.36,.02]],up:[.03,.17,.23,.17,.08],dn:[.03,.16,.21,.16,.07],ramp:A,pattern:(t,b)=>{const w=(a,k)=>Math.abs(t-a-.03*Math.cos(b*1.6))/k,m=Math.min(w(.27,.055),w(.58,.06),w(.92,.045));return m<1?WHITE[b<-.4?5:b<.5?4:3]:m<1.55?A[0]:null}});
 F.fin([[-.3,-.05],[-.48,-.17],[-.56,-.08],[-.57,.08],[-.48,.18],[-.3,.08]],[-.3,.01],A,{rays:12});F.fin([[.16,-.16],[.06,-.31],[-.08,-.26],[-.18,-.31],[-.28,-.17],[-.1,-.12]],[0,-.05],A,{rays:14});F.fin([[.02,.16],[-.06,.31],[-.2,.29],[-.24,.12]],[-.06,.06],A,{});
 F.body();F.edge();F.fin([[.14,.04],[.0,.16],[-.06,.08],[.04,.0]],[.16,.03],A,{rays:10});F.eye(.12,-.2,s*.035,{iris:0xf7c25c});F.curveOn(t=>.35+t,0,.05,A[0]);return F},
bluetang(s){const A=R(0x16184a,0x3a3f96,0x2a54b8,0x2f6fd8,0x4a92ee,0x86c0fa,0xd2ecff),Y=R(0x5a3a1c,0xb07a2a,0xd9a02c,0xf2c43a,0xffdf5c,0xfff09a,0xfffbd8);
 const F=fish({...box(s,1.22,.92),spine:[[.44,.06],[.26,.0],[0,-.02],[-.22,.0],[-.36,.02]],up:[.03,.21,.27,.17,.05],dn:[.03,.17,.25,.16,.05],ramp:A,pattern:(t,b)=>{const q=Math.abs(b+.28+.5*Math.sin(t*3.6-.3));if(t>.2&&t<.86&&q<.24&&!(t>.42&&t<.62&&b>-.25&&b<.1))return 0x1a1c4e;if(t>.88)return Y[4]}});
 F.fin([[-.3,-.03],[-.5,-.22],[-.56,-.19],[-.47,.02],[-.56,.23],[-.5,.25],[-.3,.07]],[-.3,.02],Y,{rays:12});F.fin([[.26,-.17],[.1,-.31],[-.14,-.31],[-.31,-.14],[-.28,-.06],[0,-.2]],[0,-.04],A,{rays:16});F.fin([[.1,.2],[-.04,.31],[-.2,.29],[-.31,.13],[-.1,.14]],[-.04,.06],A,{rays:14});
 F.body();F.edge();F.fin([[.17,.04],[.02,.12],[.0,.04],[.08,.0]],[.18,.03],Y,{rays:8});F.eye(.12,-.3,s*.03,{iris:0xf2e29a});return F},
puffer(s){const A=R(0x4a3528,0x9a7058,0xa8824a,0xc6a052,0xe0c06c,0xf2dc98,0xfff6d0);
 const F=fish({...box(s,1.2,1.0),spine:[[.4,.0],[.24,.0],[0,.02],[-.2,.0],[-.38,-.02]],up:[.05,.24,.31,.2,.05],dn:[.05,.27,.36,.23,.05],ramp:A,belly:WHITE,bellyAt:.12,bellyWob:.1,pattern:(t,b,x,y,i,m,B)=>{if(!B&&noise(x/s*13,y/s*13,5)>.66)return A[1]}});
 F.fin([[-.34,-.03],[-.5,-.13],[-.55,.0],[-.5,.11],[-.34,.02]],[-.34,0],A,{rays:9});F.fin([[-.16,-.2],[-.24,-.36],[-.33,-.3],[-.28,-.12]],[-.2,-.12],A,{});
 for(let i=0;i<17;i++){const t=.14+i*.047,k=s*.055;for(const b of[-1,1]){const[x,y]=F.at(t,b),q=F.S[Math.round(t*240)],z=b<0?-1:1;for(let j=0;j<=k;j+=.5)F.px(x+q.nx*z*j-q.tx*-.3*j,y+q.ny*z*j,j>k-1.2?A[0]:b<0?A[4]:WHITE[3])}}
 F.body();F.edge();for(let i=0;i<26;i++){const[x,y]=F.at(.2+rnd(i,1,7)*.62,-.7+rnd(i,2,7)*1.45);F.on(x,y,A[0]);F.on(x,y-1,0xffffff)}
 F.fin([[.06,.0],[-.09,.1],[-.12,-.02],[-.02,-.07]],[.08,.0],A,{rays:9});F.eye(.16,-.34,s*.045,{iris:0x7fd0c4});F.curveOn(()=>.2,0,.045,A[0]);return F},
lionfish(s){const A=R(0x3e1626,0x7c2c3c,0xa83a3c,0xc9574a,0xe08468,0xf2b898,0xfff0dc);
 const F=fish({...box(s,1.5,1.3),spine:[[.42,.08],[.22,.02],[0,.0],[-.2,.02],[-.38,.05]],up:[.03,.15,.17,.11,.05],dn:[.03,.13,.15,.1,.05],ramp:A,pattern:(t,b,x,y,i)=>Math.sin(t*46+b*1.2)>.1?WHITE[Math.max(2,i)]:null});
 const spike=(x,y,a,l,w)=>F.fin([[x-w,y],[x+Math.cos(a)*l*.5-w,y+Math.sin(a)*l*.5],[x+Math.cos(a)*l,y+Math.sin(a)*l],[x+Math.cos(a)*l*.5+w,y+Math.sin(a)*l*.5],[x+w,y]],[x,y],A,{rays:3,sharp:true,paint:(X,Y,d)=>Math.floor(d*7)%2?WHITE[4]:A[3]});
 for(let i=0;i<9;i++)spike(.2-i*.055,-.1+i*.008,-1.15-i*.12,.42-Math.abs(i-3)*.03,.014);
 F.fin([[-.34,.02],[-.52,-.12],[-.64,-.06],[-.65,.14],[-.52,.22],[-.34,.1]],[-.32,.05],A,{rays:14,paint:(x,y,d)=>Math.floor(d*8)%2?WHITE[4]:null});for(let i=0;i<4;i++)spike(-.1-i*.05,.1,1.7+i*.16,.26,.014);
 F.body();F.edge();for(let i=0;i<7;i++)spike(.12-i*.01,.06,.9+i*.27,.44-Math.abs(i-3)*.025,.016);F.eye(.13,-.3,s*.024,{iris:0xf6d27a});F.curveOn(t=>.3+t*2,0,.06,A[0]);F.whisker([[.38,-.02],[.43,-.12],[.4,-.18]],A[4]);return F},
shark(s){const A=R(0x1e2836,0x5a5c7c,0x4a6078,0x64809a,0x86a2b6,0xb2c8d2,0xe6f0f0);
 const F=fish({...box(s,1.5,.92),rot:-.05,spine:[[.64,.0],[.42,-.02],[.12,-.03],[-.2,-.01],[-.44,.0],[-.56,-.02]],up:[.02,.1,.145,.09,.035,.02],dn:[.015,.1,.14,.08,.03,.02],ramp:A,belly:WHITE,bellyAt:.2,bellyWob:.04});
 F.fin([[-.5,-.02],[-.6,-.2],[-.74,-.36],[-.68,-.12],[-.62,.0],[-.68,.2],[-.56,.1],[-.48,.02]],[-.5,-.01],A,{rays:5,tension:.2});F.fin([[.14,-.14],[.06,-.28],[-.06,-.4],[-.05,-.24],[-.06,-.12]],[.03,-.08],A,{rays:4,tension:.2});F.fin([[-.26,-.07],[-.32,-.14],[-.34,-.05]],[-.28,-.04],A,{rays:3});F.fin([[-.2,.07],[-.28,.17],[-.3,.05]],[-.22,.04],A,{rays:3});
 F.body();F.edge();for(let i=0;i<5;i++)F.arcB(b=>.29+i*.018,-.45,.35,A[1]);F.fin([[.22,.06],[.1,.26],[-.04,.36],[.02,.18],[.08,.08]],[.2,.05],A,{rays:4,tension:.25});
 F.eye(.13,-.18,s*.013,{iris:0x1a1f2a});F.curveOn(t=>.52-t*.6,.05,.2,A[0]);for(let i=0;i<8;i++){const[x,y]=F.at(.06+i*.018,.56);F.on(x,y,0xffffff);F.on(x,y+1,0xffffff)}return F},
// ---- 얼음 바다
smelt(s){const A=R(0x3a4a66,0x7f86b0,0x86a8c4,0xa8c8d8,0xcbe2ea,0xe8f6f6,0xffffff);
 const F=fish({...box(s,1.36,.46),spine:[[.54,.01],[.28,-.01],[0,-.01],[-.26,.0],[-.46,.0]],up:[.01,.06,.075,.05,.022],dn:[.012,.065,.08,.05,.022],ramp:A,belly:WHITE,bellyAt:.3,pattern:(t,b)=>Math.abs(b+.12)<.17&&t>.2?0x5fd0e0:b<-.6&&t>.16?A[2]:null});
 F.fin([[-.43,-.02],[-.62,-.13],[-.54,.0],[-.62,.13],[-.43,.02]],[-.42,0],A,{rays:10});F.fin([[-.02,-.07],[-.08,-.18],[-.16,-.06]],[-.06,-.03],A,{});F.fin([[-.16,.05],[-.24,.13],[-.3,.04]],[-.2,.02],A,{});
 F.body();F.edge();F.eye(.09,-.1,s*.022,{iris:0xeaf6ff});F.curveOn(()=>.4,0,.06,A[0]);return F},
cod(s){const A=R(0x33301f,0x7a6a58,0x716b42,0x948a50,0xb7ab68,0xd8cd92,0xf4eecb);
 const F=fish({...box(s,1.42,.78),spine:[[.54,.04],[.3,.0],[.02,-.02],[-.24,.0],[-.46,.02]],up:[.02,.13,.155,.08,.028],dn:[.03,.14,.16,.075,.028],ramp:A,belly:WHITE,bellyAt:.42,pattern:(t,b,x,y,i,m,B)=>!B&&noise(x/s*20,y/s*20,3)>.67?Math.max(1,i-2):Math.abs(b+.1-.25*Math.sin(t*3))<.06&&t>.22?0xf4eecb:null});
 F.fin([[-.42,-.01],[-.58,-.14],[-.6,.0],[-.58,.17],[-.42,.05]],[-.42,.02],A,{rays:11});for(const[x,w,h]of[[.14,.15,.17],[-.06,.14,.14],[-.24,.13,.11]])F.fin([[x+.02,-.13+(.14-x)*.12],[x-.05,-.13-h+(.14-x)*.12],[x-w,-.1+(.14-x)*.14]],[x-.05,-.06],A,{rays:9});for(const[x,w]of[[.0,.15],[-.18,.14]])F.fin([[x,.12-(.0-x)*.3],[x-.07,.25-(.0-x)*.3],[x-w,.08-(.0-x)*.2]],[x-.04,.06],A,{rays:9});
 F.body();F.edge();F.arcB(b=>.25-.04*b*b,-.8,.8,A[0]);F.fin([[.22,.05],[.08,.14],[.06,.06],[.14,.02]],[.24,.04],A,{rays:9});F.eye(.11,-.34,s*.026,{iris:0xf0d890});F.curveOn(t=>.42-t,0,.1,A[0]);F.whisker([[.46,.13],[.45,.18],[.47,.21]],A[4]);return F},
char(s){const A=R(0x182a3e,0x4c4a7a,0x255a70,0x2f7c86,0x4fa39c,0x8ccfc0,0xd8f4e4),O=R(0x5a1c26,0xa83a3c,0xcc4a34,0xe8663a,0xf88c4c,0xffb880,0xffe4c0);
 const F=fish({...box(s,1.42,.72),rot:-.05,spine:[[.56,.03],[.3,.0],[.02,-.02],[-.24,.0],[-.46,.02]],up:[.015,.1,.135,.085,.045],dn:[.02,.1,.14,.085,.045],ramp:A,belly:O,bellyAt:.12,bellyWob:.12});
 F.fin([[-.42,-.03],[-.63,-.18],[-.56,.02],[-.63,.21],[-.42,.07]],[-.42,.02],A,{rays:12});F.fin([[.06,-.12],[-.02,-.27],[-.17,-.24],[-.16,-.1]],[-.02,-.06],A,{});F.fin([[-.3,-.06],[-.36,-.13],[-.38,-.05]],[-.32,-.03],A,{rays:3});F.fin([[-.12,.1],[-.2,.24],[-.31,.2],[-.28,.07]],[-.16,.05],O,{});
 F.body();F.edge();for(let i=0;i<24;i++){const[x,y]=F.at(.26+rnd(i,5,3)*.62,-.72+rnd(i,6,3)*.8);F.on(x,y,0xf6e6b8);if(s>60)F.on(x+1,y,0xf6e6b8)}F.arcB(b=>.23-.03*b*b,-.8,.8,A[0]);F.fin([[.24,.07],[.1,.19],[.07,.11],[.16,.04]],[.26,.05],O,{rays:9});F.eye(.1,-.22,s*.02,{iris:0xffe9a0});F.curveOn(t=>.35+t,0,.1,A[0]);return F},
icedragon(s){const A=R(0x1c3a66,0x6a78b8,0x5a9cd0,0x86c4e4,0xb4e2f2,0xdcf6fa,0xffffff);
 const F=fish({...box(s,1.5,1.02),spine:[[.58,.05],[.34,.02],[.06,-.03],[-.22,-.03],[-.44,.05],[-.58,-.02]],up:[.025,.1,.1,.06,.035,.015],dn:[.03,.09,.09,.055,.03,.015],ramp:A,belly:WHITE,bellyAt:.5,pattern:(t,b,x,y,i)=>Math.sin(t*38)>.72&&b<.4?Math.max(1,i-2):null});
 const shard=(x,y,a,l,w)=>F.fin([[x-w,y],[x+Math.cos(a)*l,y+Math.sin(a)*l],[x+w,y]],[x,y],A,{rays:3,sharp:true});for(let i=0;i<8;i++)shard(.24-i*.075,-.08-(i>2&&i<6?.02:0)+(i>5?.05:0),-1.25-i*.13,.27-i*.017,.035);
 F.fin([[-.54,-.02],[-.72,-.17],[-.64,-.02],[-.74,.1],[-.54,.02]],[-.52,0],A,{rays:7,sharp:true});
 F.body();F.edge();for(const[a,l]of[[1.2,.3],[1.55,.36],[1.9,.38],[2.25,.34],[2.6,.27]])shard(.24,.06,a,l,.03);for(const[a,l]of[[-2.5,.16],[-2.85,.2]])shard(.38,-.05,a,l,.022);F.eye(.13,-.2,s*.02,{iris:0x3fe0f0});F.curveOn(t=>.4-t*.8,0,.13,A[0]);return F},
narwhal(s){const A=R(0x2a3048,0x74789c,0x7288a2,0x94aabc,0xb8cad4,0xdae6e8,0xffffff);
 const F=fish({...box(s,1.9,.86),rot:.03,spine:[[.4,.04],[.24,.0],[0,-.02],[-.26,-.02],[-.46,-.05],[-.58,-.13]],up:[.09,.17,.175,.12,.05,.02],dn:[.07,.15,.175,.11,.045,.02],ramp:A,belly:WHITE,bellyAt:.3,bellyWob:.08,pattern:(t,b,x,y,i,m,B)=>{const n=noise(x/s*17,y/s*17,6);if(!B&&n>.62)return 0x56607e;if(!B&&n<.2)return A[5]}});
 F.fin([[-.54,-.1],[-.6,-.26],[-.74,-.3],[-.68,-.18],[-.66,-.13],[-.8,-.1],[-.78,-.01],[-.62,-.06]],[-.54,-.11],A,{rays:7,tension:.3});
 for(const[w,c]of[[Math.max(1,s*.018),A[0]],[Math.max(.5,s*.007),0xf6e8c4]])for(let k=0;k<=1;k+=.004){const[a,b]=F.P(.3+.62*k,.03-.16*k);for(let d=-w*(1-k*.5);d<=w*(1-k*.5);d+=.5)F.px(a,b+d,c===A[0]?c:Math.floor(k*14)%2?c:0xd8bf8c)}
 F.body();F.edge();F.fin([[.16,.12],[.1,.29],[-.02,.33],[.02,.14]],[.12,.1],A,{rays:5});F.eye(.13,.02,s*.014,{iris:0x1a2030});F.curveOn(t=>.4-t*.4,.0,.12,A[0]);return F},
// ---- 별빛 심해
lanternfish(s){const A=R(0x12122e,0x4a3c7c,0x2a2f66,0x3b478a,0x5667ac,0x8a9cd4,0xcfdaff);
 const F=fish({...box(s,1.28,.68),spine:[[.48,.02],[.26,.0],[0,-.01],[-.22,.0],[-.42,.0]],up:[.04,.13,.14,.075,.03],dn:[.05,.135,.145,.075,.03],ramp:A});
 F.fin([[-.38,-.02],[-.58,-.17],[-.5,.0],[-.58,.17],[-.38,.02]],[-.38,0],A,{rays:10});F.fin([[.04,-.12],[-.04,-.25],[-.16,-.2],[-.16,-.08]],[-.04,-.06],A,{});F.fin([[-.08,.12],[-.16,.23],[-.26,.17],[-.24,.06]],[-.12,.05],A,{});
 F.body();F.edge();for(let i=0;i<9;i++){const[x,y]=F.at(.2+i*.08,.62-.02*i);F.on(x,y,0x7ff6e4);if(s>40){F.on(x+1,y,0x7ff6e4);F.on(x,y-1,0xe6fffa)}}for(let i=0;i<5;i++){const[x,y]=F.at(.32+i*.11,.05);F.on(x,y,0xa6d8ff)}F.eye(.14,-.15,s*.05,{iris:0x9ff0e8});F.curveOn(t=>.5-t,0,.16,A[0]);return F},
hatchetfish(s){const A=R(0x1c2348,0x6a66a0,0x6f86b4,0x9ab0d0,0xc4d4e6,0xe6f0f8,0xffffff);
 const F=fish({...box(s,1.16,1.0),spine:[[.36,-.06],[.2,-.08],[.02,-.08],[-.2,-.05],[-.42,-.03]],up:[.03,.13,.16,.07,.025],dn:[.06,.4,.38,.1,.025],ramp:A,pattern:(t,b,x,y,i)=>b<-.35?0x2e3a70:t<.62&&b>.1&&Math.abs(Math.sin(t*36))<.2?A[2]:null});
 F.fin([[-.38,-.04],[-.56,-.18],[-.49,-.03],[-.56,.12],[-.38,-.01]],[-.38,-.03],A,{rays:9});F.fin([[.0,-.22],[-.05,-.36],[-.13,-.2]],[-.04,-.16],A,{});F.fin([[-.12,.06],[-.24,.14],[-.32,.02]],[-.16,.02],A,{});
 F.body();F.edge();for(let i=0;i<8;i++){const[x,y]=F.at(.14+i*.058,.88);F.on(x,y,0x7ff6e4);F.on(x,y-1,0xd8fff8)}F.eye(.16,-.35,s*.055,{iris:0xffe27a});F.curveOn(t=>.3+t,.0,.07,A[0]);return F},
anglerfish(s){const A=R(0x160f22,0x5a3560,0x40284e,0x5c3a66,0x7a5080,0xa67ea4,0xdcc0d4);
 const F=fish({...box(s,1.4,1.24),spine:[[.38,.08],[.22,.04],[0,.04],[-.2,.04],[-.38,.05]],up:[.16,.29,.3,.18,.06],dn:[.16,.27,.29,.17,.06],ramp:A,pattern:(t,b,x,y,i)=>noise(x/s*15,y/s*15,9)>.7?Math.max(1,i-1):null});
 F.fin([[-.33,.01],[-.52,-.13],[-.6,.0],[-.58,.14],[-.5,.21],[-.33,.1]],[-.33,.05],A,{rays:11});F.fin([[-.14,-.18],[-.2,-.31],[-.31,-.22],[-.28,-.08]],[-.2,-.1],A,{});F.fin([[-.12,.26],[-.2,.37],[-.3,.29],[-.26,.16]],[-.18,.18],A,{});
 F.stroke([[.1,-.22],[.16,-.44],[.32,-.5],[.44,-.38]],A[0],Math.max(1,s*.03));F.stroke([[.1,-.22],[.16,-.44],[.32,-.5],[.44,-.38]],A[4],1);
 F.body();F.edge();
 {const[a,b]=F.P(.3,.16),w=s*.2,h=s*.12;for(let y=-h;y<=h;y++)for(let x=-w;x<=w;x++)if((x/w)**2+(y/h)**2<1)F.on(a+x,b+y,0x2a0f22);for(let i=-3;i<=3;i++){const x=a+i*w*.27,l=s*(i%2?.07:.05);for(let k=0;k<l;k++){F.on(x,b-h*.9+k,0xf6f0dc);F.on(x+s*.02,b+h*.9-k,0xf6f0dc);if(s>50&&k<l*.5){F.on(x+1,b-h*.9+k,0xf6f0dc);F.on(x+s*.02+1,b+h*.9-k,0xf6f0dc)}}}}
 {const[a,b]=F.P(.46,-.35),r=Math.max(1.2,s*.05);for(let y=-r-1;y<=r+1;y++)for(let x=-r-1;x<=r+1;x++){const d=Math.hypot(x,y);if(d<=r+.6)F.px(a+x,b+y,d>r-.4?0x3fc8c0:d>r*.5?0x9ffff0:0xffffff)}}
 F.eye(.2,-.5,s*.034,{iris:0xf0ff9a});F.fin([[-.02,.08],[-.16,.18],[-.2,.08],[-.1,.02]],[0,.07],A,{rays:8});return F},
oarfish(s){const A=R(0x26304e,0x7c7cae,0x7f98bc,0xa6bfd6,0xcedfeb,0xeaf5fa,0xffffff),O=R(0x5a1426,0xa82a3c,0xd23c44,0xee5a50,0xff8468,0xffb494,0xffe2cc);
 const n=9,sp=[];for(let i=0;i<n;i++){const t=i/(n-1);sp.push([.68-1.36*t,.13*Math.sin(t*8.2+.6)*(.35+t*.75)])}
 const F=fish({...box(s,1.62,.86),spine:sp,up:[.02,.055,.06,.056,.05,.044,.036,.026,.01],dn:[.025,.055,.06,.056,.05,.044,.036,.026,.01],ramp:A,pattern:(t,b,x,y,i)=>Math.sin(t*70+b*2)>.86?0x5a70a0:null});
 for(let i=0;i<=200;i++){const t=.1+.88*i/200,q=F.S[Math.round(t*240)],h=s*.05*(1+.3*Math.sin(t*60))*Math.min(1,(1-t)*6);for(let k=0;k<=h;k+=.5)F.px(q.x-q.nx*(q.u+k),q.y-q.ny*(q.u+k),k>h-1?O[1]:Math.floor(t*80)%3?O[4]:O[2])}
 for(const[a,l]of[[-1.2,.24],[-1.5,.3],[-1.85,.26]])F.stroke([[.6,.04],[.6+Math.cos(a)*l*.6,.04+Math.sin(a)*l*.7],[.6+Math.cos(a)*l-.03,.04+Math.sin(a)*l]],O[3],s>60?2:1);
 F.body();F.edge();F.stroke([[.52,.12],[.42,.27],[.32,.31]],O[3],1);F.eye(.045,-.1,s*.017,{iris:0xffe9a0});F.curveOn(t=>.5-t,0,.03,A[0]);return F},
abyssdragon(s){const A=R(0x130f30,0x5a3c94,0x35286e,0x4c3c98,0x6e5cc4,0xa292ea,0xe0d8ff),T=R(0x0e2c48,0x2c6c94,0x2a94a4,0x3fc4c0,0x7ff0dc,0xc2fff2,0xffffff);
 const F=fish({...box(s,1.6,1.24),spine:[[.56,-.2],[.4,-.24],[.22,-.06],[.1,.18],[-.1,.24],[-.24,.02],[-.36,-.18],[-.54,-.12],[-.66,.08]],up:[.05,.1,.1,.105,.1,.09,.07,.05,.015],dn:[.05,.09,.1,.105,.1,.09,.07,.05,.015],ramp:A,belly:T,bellyAt:.5,bellyWob:.05,pattern:(t,b,x,y,i,m,B)=>{const q=scales(t,b,34,6);return!B&&q.edge&&t>.14?Math.max(1,i-1):null}});
 const n=22;for(let i=0;i<n;i++){const t=.14+.78*i/n,q=F.S[Math.round(t*240)],h=s*.075*(1-t*.5);for(let k=0;k<=h;k+=.5){const w=(1-k/h)*s*.022;for(let z=-w;z<=w;z+=.7)F.px(q.x-q.nx*(q.u+k)+q.tx*z,q.y-q.ny*(q.u+k)+q.ty*z,k>h*.6?T[4]:T[2])}}
 F.fin([[-.62,.02],[-.78,.02],[-.74,.14],[-.78,.28],[-.66,.22],[-.6,.1]],[-.64,.06],T,{rays:7,sharp:true});F.fin([[.16,.08],[.3,.26],[.24,.38],[.12,.32],[.06,.18]],[.14,.12],T,{rays:7});
 F.body();F.edge();for(const[a,b,c,d]of[[.44,-.32,.34,-.5],[.38,-.32,.24,-.44]]){F.stroke([[a,b],[(a+c)/2+.02,(b+d)/2-.03],[c,d]],A[0],Math.max(1,s*.036));F.stroke([[a,b],[(a+c)/2+.02,(b+d)/2-.03],[c,d]],0xf2e6b8,Math.max(1,s*.016))}
 for(let i=0;i<13;i++){const[x,y]=F.at(.16+i*.062,0);F.on(x,y,0x9ffff0);if(s>60){F.on(x+1,y,0x9ffff0);F.on(x,y+1,0x3fc4c0)}}F.eye(.075,-.2,s*.02,{iris:0xffe27a});F.curveOn(t=>.45-t*.6,0,.1,A[0]);F.whisker([[.58,-.15],[.68,-.1],[.72,.02]],T[4]);F.whisker([[.54,-.13],[.6,-.03],[.58,.06]],T[4]);return F}};
