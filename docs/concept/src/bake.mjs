import {FISH,INFO} from './fishes.mjs';import {savePb} from './png.mjs';import fs from 'node:fs';fs.mkdirSync('out',{recursive:true});
const L={minnow:84,crucian:92,bluegill:88,carp:112,trout:112,catfish:118,mandarin:110,salmon:118,eel:128,sturgeon:128,goldkoi:112,moonwhale:140};
const S={minnow:20,crucian:26,bluegill:26,carp:36,trout:34,catfish:44,mandarin:34,salmon:42,eel:44,sturgeon:58,goldkoi:42,moonwhale:92};
for(const[k]of INFO){savePb(`out/${k}_L.png`,FISH[k](L[k]).pb);savePb(`out/${k}_S.png`,FISH[k](S[k]).pb)}
