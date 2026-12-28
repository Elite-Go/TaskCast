from PIL import Image,ImageEnhance
def dim(im,k):
    o=Image.new('RGB',im.size,(0x14,0x14,0x26));return Image.blend(im,o,k)
S=Image.open('scene.png').convert('RGB').resize((384,216),0);A=Image.open('aqua.png').convert('RGB')
def go(i,bg):
    u=Image.open(f'ui/{i}.png');b=bg.copy();b.paste(u,(0,0),u);b.save(f'ui/s{i}.png');b.resize((1536,864),0).save(f'ui/x{i}.png');return b
go(1,S);go(2,dim(S,.5));go(3,A);go(4,dim(S,.45));go(5,dim(S,.45))
