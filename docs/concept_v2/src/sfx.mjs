// 효과음을 합성해 WAV로 쓴다: node sfx.mjs <출력 폴더>
import fs from 'node:fs';
const R=44100,out=process.argv[2];fs.mkdirSync(out,{recursive:true});
let seed=7;const rnd=()=>(seed=(seed*1103515245+12345)&0x7fffffff)/0x3fffffff-1;
const sine=p=>Math.sin(2*Math.PI*p),tri=p=>1-4*Math.abs((p%1)-.5);
/** at초부터 len초 동안 f0에서 f1로 가는 음 */
const tone=(at,len,f0,f1,vol,wave=tri)=>s=>{let p=0;for(let i=0;i<len*R;i++){const k=i/(len*R);p+=f0*(f1/f0)**k/R;s[Math.round(at*R)+i]+=wave(p)*vol*Math.min(1,i/90)*(1-k)**2.2}};
/** 물소리. cut이 낮을수록 먹먹하다 */
const water=(at,len,cut,vol)=>s=>{let a=0,b=0;for(let i=0;i<len*R;i++){const k=i/(len*R);a+=(rnd()-a)*cut*(1-.6*k);b+=(a-b)*cut;s[Math.round(at*R)+i]+=b*vol*Math.min(1,i/200)*(1-k)**2}};
const S={
 bite:[.42,water(0,.22,.25,.8),tone(.02,.14,880,900,.35),tone(.14,.24,1175,1180,.4)],
 good:[.2,tone(0,.12,620,440,.5),tone(0,.03,1600,900,.2),water(0,.16,.3,.4)],
 perfect:[.5,tone(0,.1,784,784,.35),tone(.05,.4,1568,1568,.35,sine),tone(.05,.3,2352,2352,.15,sine),water(0,.2,.35,.4)],
 miss:[.28,tone(0,.24,220,130,.55),tone(0,.05,160,90,.3,sine)],
 escape:[.75,water(0,.45,.2,1),tone(.05,.16,494,494,.3),tone(.2,.16,415,415,.3),tone(.35,.36,330,300,.35)],
 catch:[.95,water(0,.3,.3,.5),tone(.05,.16,523,523,.3),tone(.15,.16,659,659,.3),tone(.25,.16,784,784,.3),tone(.35,.55,1047,1047,.38),tone(.35,.5,1568,1568,.14,sine)],
 coin:[.32,tone(0,.08,1319,1319,.3),tone(.06,.25,1760,1760,.34)],
};
for(const[id,[len,...parts]]of Object.entries(S)){const s=new Float32Array(Math.ceil((len+.05)*R));for(const p of parts)p(s);
 const top=s.reduce((m,v)=>Math.max(m,Math.abs(v)),0),b=Buffer.alloc(44+s.length*2);b.write('RIFF',0);b.writeUInt32LE(36+s.length*2,4);b.write('WAVEfmt ',8);b.writeUInt32LE(16,16);b.writeUInt16LE(1,20);b.writeUInt16LE(1,22);b.writeUInt32LE(R,24);b.writeUInt32LE(R*2,28);b.writeUInt16LE(2,32);b.writeUInt16LE(16,34);b.write('data',36);b.writeUInt32LE(s.length*2,40);
 s.forEach((v,i)=>b.writeInt16LE(Math.round(v/top*.6*32767),44+i*2));fs.writeFileSync(`${out}/${id}.wav`,b)}
