import zlib from 'node:zlib';import fs from 'node:fs';
const T=new Int32Array(256).map((_,n)=>{for(let k=0;k<8;k++)n=n&1?0xedb88320^(n>>>1):n>>>1;return n});
const crc=b=>{let c=-1;for(const x of b)c=T[(c^x)&255]^(c>>>8);return(c^-1)>>>0};
const ch=(t,d)=>{const b=Buffer.concat([Buffer.from(t),d]),l=Buffer.alloc(4),c=Buffer.alloc(4);l.writeUInt32BE(d.length);c.writeUInt32BE(crc(b));return Buffer.concat([l,b,c])};
export function savePng(f,w,h,rgba){const r=Buffer.alloc((w*4+1)*h);for(let y=0;y<h;y++)Buffer.from(rgba.buffer,rgba.byteOffset+y*w*4,w*4).copy(r,y*(w*4+1)+1);
const i=Buffer.alloc(13);i.writeUInt32BE(w,0);i.writeUInt32BE(h,4);i[8]=8;i[9]=6;fs.writeFileSync(f,Buffer.concat([Buffer.from([137,80,78,71,13,10,26,10]),ch('IHDR',i),ch('IDAT',zlib.deflateSync(r)),ch('IEND',Buffer.alloc(0))]))}
export function savePb(f,pb){const o=new Uint8Array(pb.w*pb.h*4);for(let y=0;y<pb.h;y++)for(let x=0;x<pb.w;x++)if(pb.has(x,y)){const c=pb.colorAt(x,y),i=(y*pb.w+x)*4;o[i]=c>>16;o[i+1]=c>>8&255;o[i+2]=c&255;o[i+3]=255}savePng(f,pb.w,pb.h,o)}
