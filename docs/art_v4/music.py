# 배경음을 합성한다: python music.py <출력.wav>. numpy가 필요하다.
# 모든 소리를 72초짜리 고리 위에 얹고 잔향도 고리로 계산하므로, 끝과 처음이 이어진다.
import sys,wave,numpy as np
R=24000;BAR=6.0;rng=np.random.default_rng(12)
f=lambda m:440*2**((m-69)/12)
# D장조. 한 화음에 6초, 열두 화음
CH=[(38,[57,61,64,66]),(35,[57,59,62,66]),(43,[55,59,62,66]),(45,[57,59,62,64]),
    (38,[57,61,64,66]),(42,[57,61,64,66]),(43,[55,59,62,69]),(40,[55,59,62,66]),
    (35,[57,59,62,66]),(43,[55,59,62,66]),(40,[55,59,62,64]),(45,[57,59,64,66])]
N=int(len(CH)*BAR*R);out=np.zeros((2,N))
def add(at,s,pan,v):
    i=(int(at*R)+np.arange(len(s)))%N
    np.add.at(out[0],i,s*v*np.cos(pan*np.pi/2));np.add.at(out[1],i,s*v*np.sin(pan*np.pi/2))
# 천천히 부풀었다 가라앉는 화음
L=BAR+4;t=np.arange(int(L*R))/R;env=np.sin(np.clip(t/3.2,0,1)*np.pi/2)**2*np.cos(np.clip((t-BAR+.6)/4.4,0,1)*np.pi/2)**2
for k,(b,notes) in enumerate(CH):
    for j,m in enumerate(notes):
        s=sum(np.sin(2*np.pi*f(m)*d*t+rng.uniform(0,6.28))+.22*np.sin(4*np.pi*f(m)*d*t)+.06*np.sin(6*np.pi*f(m)*d*t) for d in(.9985,1.0015))
        add(k*BAR,s*env*(1+.12*np.sin(2*np.pi*.23*t+j)),.25+.17*j,.05)
    add(k*BAR,(np.sin(2*np.pi*f(b)*t)+.25*np.sin(4*np.pi*f(b)*t))*env,.5,.13)
# 드문드문 울리는 오르골. 같은 가락을 조금씩 바꿔 되풀이한다
MOTIF=[(0,78),(1.5,76),(3,73),(4.5,None),(0,74),(2.25,78),(3.75,None),(0,81),(1.5,78),(3,76),(0,73),(3,None)]
bars=[MOTIF[0:4],MOTIF[4:7],MOTIF[7:10],MOTIF[10:12]]
t=np.arange(int(3.5*R))/R
def pluck(m):
    q=f(m);return (np.sin(2*np.pi*q*t)*np.exp(-1.7*t)+.3*np.sin(4*np.pi*q*t)*np.exp(-3.2*t)+.08*np.sin(2*np.pi*5.4*q*t)*np.exp(-9*t))*np.minimum(1,t/.006)
scale=[69,71,73,74,76,78,81]
for k,(b,notes) in enumerate(CH):
    tones=[m for m in scale if m%12 in{n%12 for n in notes}]
    for at,m in bars[k%4]:
        if m is None or rng.random()<.15:continue
        m=min(tones,key=lambda x:abs(x-m))
        add(k*BAR+at+rng.normal(0,.02),pluck(m),rng.uniform(.3,.7),.085*rng.uniform(.7,1))
# 고리 잔향
n=int(3.6*R);e=np.exp(-np.arange(n)/R*1.9)
F=np.fft.rfft
for c in range(2):
    ir=np.convolve(rng.normal(size=n),np.ones(6)/6,'same')*e;ir[:int(.012*R)]=0;ir/=np.sqrt((ir**2).sum())
    out[c]=.72*out[c]+.5*np.fft.irfft(F(out[c])*F(ir,N),N)
# 멀리서 들리는 잔잔한 물소리
q=np.fft.rfftfreq(N,1/R);T=np.arange(N)/N
for c in range(2):
    z=np.exp(2j*np.pi*rng.random(len(q)))*(q/350)/(1+(q/350)**2)**1.4
    w=np.fft.irfft(z,N);out[c]+=w/w.std()*.0055*(1+.45*np.sin(2*np.pi*9*T+c)+.25*np.sin(2*np.pi*14*T+2*c))
out*=.5/np.abs(out).max()
with wave.open(sys.argv[1],'wb') as w:
    w.setnchannels(2);w.setsampwidth(2);w.setframerate(R);w.writeframes((out.T*32767).astype('<i2').tobytes())
