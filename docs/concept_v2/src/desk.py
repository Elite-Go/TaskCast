from PIL import Image,ImageDraw,ImageFont,ImageFilter
import numpy as np,math
def ft(n,s): return ImageFont.truetype(f'/usr/share/fonts/{n}',s)
import subprocess
KR=subprocess.run("fc-list :lang=ko file | head -1 | cut -d: -f1",shell=True,capture_output=True,text=True).stdout.strip() or '/home/claude/art/package/dist/Galmuri11.ttf'
print(KR)
def wall(night):
    W,H=1920,1080;top,bot=((24,28,58),(92,74,120)) if night else ((112,172,220),(232,226,208))
    t=np.linspace(0,1,H)[:,None,None];a=np.array(top)*(1-t)+np.array(bot)*t;im=Image.fromarray(np.repeat(a,W,1).astype('uint8'));d=ImageDraw.Draw(im)
    cols=[(70,64,108),(52,50,92),(38,38,74)] if night else [(170,196,196),(134,174,164),(98,146,132)]
    for i,c in enumerate(cols):
        pts=[(0,H)]+[(x,620+i*110+60*math.sin(x/(260-i*40)+i*2)+34*math.sin(x/97+i)) for x in range(0,W+9,8)]+[(W,H)];d.polygon(pts,fill=c)
    return im
def win(im,x,y,w,h,title,dark):
    s=Image.new('RGBA',im.size,(0,0,0,0));ImageDraw.Draw(s).rounded_rectangle((x+2,y+12,x+w+2,y+h+16),12,fill=(0,0,0,90));im.paste(Image.new('RGB',im.size,(0,0,0)),(0,0),s.filter(ImageFilter.GaussianBlur(14)).split()[3])
    d=ImageDraw.Draw(im);bg,bar,tx,ln=((40,42,54),(52,54,68),(210,212,224),(74,77,94)) if dark else ((252,252,252),(238,240,244),(60,64,72),(218,222,228))
    d.rounded_rectangle((x,y,x+w,y+h),12,fill=bg);d.rounded_rectangle((x,y,x+w,y+40),12,fill=bar);d.rectangle((x,y+28,x+w,y+40),fill=bar);d.text((x+20,y+9),title,font=ImageFont.truetype(KR,17),fill=tx)
    d.rounded_rectangle((x+60,y+84,x+420,y+108),5,fill=tx)
    import random;r=random.Random(4);yy=y+144
    while yy<y+h-40:
        d.rounded_rectangle((x+60,yy,x+60+int((w-140)*r.uniform(.55,1)),yy+11),5,fill=ln);yy+=28 if r.random()<.82 else 58
def bar(im,clock,dark):
    d=ImageDraw.Draw(im);d.rectangle((0,1032,1920,1080),fill=(28,30,42) if dark else (236,240,246));c=[(106,140,220),(240,186,84),(112,190,150),(214,112,120),(150,126,206)]
    for i,q in enumerate(c): d.rounded_rectangle((834+i*50,1042,862+i*50,1070),7,fill=q)
    d.rounded_rectangle((834+4*50+8,1073,834+4*50+20,1076),2,fill=(219,136,92));d.text((1900,1044),clock,font=ImageFont.truetype(KR,17),fill=(230,232,240) if dark else (50,54,62),anchor='ra')
for n,night in(('mA',False),('mB',True)):
    im=wall(night);win(im,150,90,1010,760,'기획안 초안' if not night else '주간 보고',night)
    o=Image.open(f'ui/{n}.png');o=o.resize((1920,1032),0);im.paste(o,(0,0),o);bar(im,'오후 2:14' if not night else '오후 9:47',night);im.save(f'ui/{n}_desk.png')
