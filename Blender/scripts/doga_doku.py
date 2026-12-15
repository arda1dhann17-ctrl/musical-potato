"""Orman ve zemin dokulari. Calistir: py -3.13 doga_doku.py  -> Assets/_Proje/Models/Harita/"""
import os,sys
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
SEC=sys.argv[1:]
exec(compile(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'dokular.py'),encoding='utf-8').read().split("if __name__")[0],'dokular.py','exec'))
D=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','Assets','_Proje','Models','Harita'); os.makedirs(D,exist_ok=True)
import random; R=random.Random(5)
def bitir(im,ad,n):
    """kenar rengini saydam yere yay (beyaz/siyah cerceve olmasin), kucult"""
    im=im.resize((n,n),Image.LANCZOS); a=np.asarray(im).astype(float); al=a[...,3:]/255; rgb=a[...,:3]
    acc=rgb*al; w=al.copy()
    for r in(1,2,4,8,16,32):
        k=ImageFilter.GaussianBlur(r); b=np.dstack([np.asarray(Image.fromarray((acc[...,i]).clip(0,255).astype('uint8')).filter(k)).astype(float) for i in range(3)]); wb=np.asarray(Image.fromarray((w[...,0]*255).astype('uint8')).filter(k)).astype(float)[...,None]/255
        m=(w<.5); acc=np.where(m,b/np.maximum(wb,.02),acc); w=np.where(m&(wb>.02),1,w)
    out=np.dstack([np.where(al>.6,rgb,acc).clip(0,255),a[...,3]]).astype('uint8'); Image.fromarray(out,'RGBA').save(f'{D}/{ad}.png'); print(ad)
def cam_dali(n=1024,s=2):
    """dal: solda govde, saga dogru uzar; surgunlerin arasi bos kalir"""
    N=n*s; im=Image.new('RGBA',(N,N),(0,0,0,0)); d=ImageDraw.Draw(im)
    def igneli(x0,y0,ang,L,w,boy,koyu):
        st=max(6,int(L/(N*.0035))); ey=R.uniform(-.25,.25); pts=[]; x,y=x0,y0
        for i in range(st+1): pts.append((x,y,ang+ey*i/st)); x+=math.cos(ang+ey*i/st)*L/st; y+=math.sin(ang+ey*i/st)*L/st
        for kat in(0,1):   # once koyu alt igneler, sonra acik ust igneler
            for i,(x,y,a0) in enumerate(pts):
                t=i/st
                for sd in(-1,1):
                    for _ in range(2):
                        a=a0+sd*R.uniform(.35,.95); l=N*boy*R.uniform(.6,1.15)*(1-.5*t)*(1 if not kat else .8); g=(R.uniform(.22,.5) if not kat else R.uniform(.5,1.05))*koyu
                        d.line([(x,y),(x+math.cos(a)*l,y+math.sin(a)*l)],fill=(int(112*g),int(150*g),int(88*g),255),width=max(2,int(N*.0021)))
        d.line([(p[0],p[1]) for p in pts],fill=(70,52,38,255),width=int(w))
    c=N*.5
    for i in range(12):
        t=.05+i*.071
        for sd in(-1,1):
            tt=t+(.04 if sd>0 else 0)+R.uniform(-.012,.012); L=N*(.34-.27*tt)*R.uniform(.75,1.15); a=sd*R.uniform(.6,.95); x0=N*tt; igneli(x0,c,a,L,N*.0035,.030,.85)
            for q in(.4,.7):   # yan surgunler
                if L>N*.12: igneli(x0+math.cos(a)*L*q,c+math.sin(a)*L*q,a-sd*R.uniform(.45,.75),L*R.uniform(.28,.42),N*.0025,.024,1.)
    igneli(N*.01,c,0,N*.94,N*.009,.032,.8); bitir(im,'Cam_Dal',n)
import math
def yaprak_dali(n=512,s=3):
    N=n*s; im=Image.new('RGBA',(N,N),(0,0,0,0)); d=ImageDraw.Draw(im); tips=[]
    def dal(x,y,a,l,w,k):
        x1=x+math.cos(a)*l; y1=y+math.sin(a)*l; d.line([(x,y),(x1,y1)],fill=(92,72,54,255),width=max(3,int(w))); tips.append((x,y)); tips.append(((x+x1)/2,(y+y1)/2)); tips.append((x1,y1))
        if k:
            for q in range(3): dal(x1,y1,a+R.uniform(-.95,.95),l*R.uniform(.6,.85),w*.6,k-1)
    for a in(-2.5,-1.9,-1.57,-1.2,-.65): dal(N*.5,N*.9,a,N*.2,N*.012,3)
    R.shuffle(tips)
    for q in range(1300):
        x,y=R.choice(tips); x+=R.gauss(0,.028)*N; y+=R.gauss(0,.028)*N; a=R.uniform(0,6.28); l=N*R.uniform(.016,.028); w=l*.5; g=R.uniform(.45,1.05); br=R.random()
        c=(int(150*g),int(160*g),int(92*g),255) if br<.7 else (int(180*g),int(128*g),int(70*g),255)
        dx,dy=math.cos(a),math.sin(a); d.polygon([(x-dx*l,y-dy*l),(x-dy*w,y+dx*w),(x+dx*l*.4-dy*w*.7,y+dy*l*.4+dx*w*.7),(x+dx*l*1.2,y+dy*l*1.2),(x+dx*l*.4+dy*w*.7,y+dy*l*.4-dx*w*.7),(x+dy*w,y-dx*w)],fill=c)
    bitir(im,'Yaprak_Dal',n)
def ot(n=256,s=4):
    N=n*s; im=Image.new('RGBA',(N,N),(0,0,0,0)); d=ImageDraw.Draw(im)
    for i in range(95):
        x=N*R.gauss(.5,.17); h=N*R.uniform(.35,.93)*(1-abs(x/N-.5)*.8); b=R.uniform(-.25,.25)*N+(x-N/2)*.5; g=R.uniform(.5,1.05); w=N*R.uniform(.006,.012)
        c=(int(150*g),int(160*g),int(96*g),255) if R.random()<.65 else (int(190*g),int(168*g),int(112*g),255); L=[];Q=[]
        for k in range(8): t=k/7; q=x+b*t*t; y=N-h*t; ww=w*(1-t**1.5); L.append((q-ww,y)); Q.append((q+ww,y))
        d.polygon(L+Q[::-1],fill=c)
    bitir(im,'Ot',n)
def zemin(ad,col,h,k,tone,spec=.05):
    col=np.clip(col,0,None); col=np.clip(col*np.array(tone)/col.mean((0,1)),0,1); a=np.full(h.shape,spec)
    Image.fromarray((np.dstack([col,a])*255).astype('uint8'),'RGBA').save(f'{D}/Zemin_{ad}.png'); Image.fromarray(((normal(h,k)*.5+.5)*255).astype('uint8')).save(f'{D}/Zemin_{ad}_N.png'); print('Zemin',ad)
def serp(n,h,col,count,fn):
    """tekrar eden kucuk seyler (yaprak, cop, ot) ciz"""
    im=Image.fromarray((np.clip(col,0,1)*255).astype('uint8')); hm=Image.fromarray((np.clip((h+4)/8,0,1)*255).astype('uint8')); d=ImageDraw.Draw(im); e=ImageDraw.Draw(hm)
    for i in range(count):
        x,y=R.uniform(0,n),R.uniform(0,n); P,c,z=fn()
        for ox in(-n,0,n):
            for oy in(-n,0,n):
                if -60<x+ox<n+60 and -60<y+oy<n+60: Q=[(x+ox+a,y+oy+b) for a,b in P]; d.polygon(Q,fill=c); e.polygon(Q,fill=int(z))
    return np.asarray(hm).astype(float)/255*8-4,np.asarray(im).astype(float)/255
def cizgi(l,w,c,z):
    a=R.uniform(0,6.28); b=R.uniform(-.4,.4); dx,dy=math.cos(a),math.sin(a); x2,y2=dx*l+math.cos(a+b)*l,dy*l+math.sin(a+b)*l; return [(-dy*w,dx*w),(dx*l-dy*w,dy*l+dx*w),(x2,y2),(dx*l+dy*w,dy*l-dx*w),(dy*w,-dx*w)],c,z
def yaprak(l,c,z):
    a=R.uniform(0,6.28); dx,dy=math.cos(a),math.sin(a); w=l*.45; return [(-dx*l,-dy*l),(-dy*w,dx*w),(dx*l*1.1,dy*l*1.1),(dy*w,-dx*w)],c,z
def zeminler(n=1024):
    g=lambda a,b:R.uniform(a,b); rgb=lambda c,k:tuple(int(min(255,v*k)) for v in c)
    h=noise(n,2,lo=4)*.5+noise(n,1.2,lo=30)*.3; col=tint(.35+noise(n,2,lo=3)*.05+noise(n,1.2,lo=30)*.04,[.95,1,.68])
    h,col=serp(n,h,col,17000,lambda:cizgi(g(7,16),g(.9,1.7),rgb((118,128,72) if R.random()<.7 else (150,132,84),g(.55,1.15)),g(120,225))); zemin('Cimen',col,blur(h,.6),1.1,(.125,.135,.078))
    h=noise(n,2.2,lo=3)*.7+noise(n,1.2,lo=25)*.35; e,ids=voronoi(n,rng.random((420,2))); rr=rng.random(420)[ids]; st=ss(.002,.012,e)*(rr>.72); h=h*(1-st*.5)+st*(1.2+noise(n,1.5,lo=12)*.2)
    col=mix(tint(.5+h*.05+noise(n,1,lo=60)*.03,[1,.8,.6]),tint(.62+rr*.2+noise(n,1.4,lo=20)*.05,[1,.95,.88]),st); zemin('Yol',col,h,1.3,(.215,.165,.12))
    h=noise(n,2,lo=4)*.5+noise(n,1.2,lo=30)*.3; col=tint(.3+noise(n,2,lo=4)*.05,[1,.8,.58])
    h,col=serp(n,h,col,9000,lambda:cizgi(g(8,20),g(.7,1.3),rgb((120,86,52),g(.5,1.2)),g(120,190))); h,col=serp(n,h,col,2600,lambda:yaprak(g(7,15),rgb(R.choice([(132,92,50),(112,66,38),(96,88,50),(150,116,66)]),g(.5,1.1)),g(150,240))); zemin('Orman',col,blur(h,.6),1.2,(.115,.092,.06))
    h=noise(n,2.4,lo=2)*1.2+noise(n,1.6,lo=12)*.5; e,_=voronoi(n,rng.random((40,2))); cr=ss(.006,.0015,np.abs(e+noise(n,2,lo=5)*.006)); h-=cr*1.5; col=tint(.5+h*.07,[1,.98,.93])*(1-.4*cr)[...,None]; zemin('Kaya',col,h,1.6,(.25,.245,.23))
for f in SEC or ['cam_dali','yaprak_dali','ot','zeminler']: globals()[f]()
