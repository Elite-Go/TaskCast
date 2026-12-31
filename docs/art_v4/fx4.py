# 월드에 떠다니는 것의 작은 그림: python fx4.py <출력 폴더>
import sys,os,zlib,struct
C={'g':(0xb4,0xdc,0x50,255),'G':(0xf6,0xff,0xb4,255),'h':(0xc0,0xec,0x5a,220),'f':(0x9c,0xd0,0x46,110),
   'b':(0x9c,0xdc,0xee,255),'B':(0xf4,0xfd,0xff,255),
   'w':(0xff,0xff,0xff,255),'s':(0xd4,0xe8,0xf8,255),
   'p':(0xc8,0xb4,0xff,255),'P':(0xff,0xff,0xff,255),'q':(0xa0,0xf0,0xf0,170),'.':(0,0,0,0)}
S={'firefly_0':['.....','.....','..g..','.....','.....'],'firefly_1':['.....','..h..','.hGh.','..h..','.....'],'firefly_2':['..f..','.hGh.','fGGGf','.hGh.','..f..'],
   'bubble_0':['b'],'bubble_1':['Bb','bb'],'bubble_2':['.b.','B.b','.b.'],
   'snow_0':['w'],'snow_1':['w'],'snow_2':['ww','ws'],
   'spark_0':['.....','.....','..p..','.....','.....'],'spark_1':['.....','..q..','.qPq.','..q..','.....'],'spark_2':['..q..','..p..','qpPpq','..p..','..q..']}
for n,r in S.items():
    raw=b''.join(b'\0'+b''.join(bytes(C[k]) for k in l) for l in r)
    ch=lambda t,d:struct.pack('>I',len(d))+t+d+struct.pack('>I',zlib.crc32(t+d))
    open(os.path.join(sys.argv[1],f'fx_{n}.png'),'wb').write(b'\x89PNG\r\n\x1a\n'+ch(b'IHDR',struct.pack('>IIBBBBB',len(r[0]),len(r),8,6,0,0,0))+ch(b'IDAT',zlib.compress(raw))+ch(b'IEND',b''))
