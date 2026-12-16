"""Evler ve koy esyalari icin kenarlari birlesen (tekrar eden) dokular.
Calistir: py -3.13 dokular.py   -> Assets/_Proje/Models/Evler/Doku_*.png"""
import numpy as np, os, sys
from PIL import Image
OUT=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','Assets','_Proje','Models','Evler')
rng=np.random.default_rng(7)
def noise(n,beta=2.0,ax=1.0,ay=1.0,lo=1,hi=None):
    """periyodik gurultu; ax/ay buyudukce o yonde uzar"""
    fy=np.fft.fftfreq(n)*n; fx=np.fft.rfftfreq(n)*n
    f=np.sqrt((fx[None,:]*ax)**2+(fy[:,None]*ay)**2); f[0,0]=1
    a=f**(-beta/2); a[f<lo]=0
    if hi: a*=np.exp(-(f/hi)**2)
    a[0,0]=0
    s=np.fft.irfft2(a*np.exp(2j*np.pi*rng.random(a.shape)),s=(n,n))
    return (s-s.mean())/s.std()
def blur(h,r):
    n=h.shape[0]; fy=np.fft.fftfreq(n); fx=np.fft.rfftfreq(n)
    g=np.exp(-2*(np.pi*r)**2*(fx[None,:]**2+fy[:,None]**2))
    return np.fft.irfft2(np.fft.rfft2(h)*g,s=h.shape)
def ss(a,b,x): t=np.clip((x-a)/(b-a),0,1); return t*t*(3-2*t)
def normal(h,k):
    dx=(np.roll(h,-1,1)-np.roll(h,1,1))*k; dy=(np.roll(h,-1,0)-np.roll(h,1,0))*k
    v=np.dstack([-dx,dy,np.ones_like(h)]); v/=np.linalg.norm(v,axis=2,keepdims=True)
    return v
def voronoi(n,pts,sx=1,sy=1):
    """periyodik: en yakin iki nokta (d1,d2,kimlik)"""
    P=np.concatenate([pts+[i,j] for i in(-1,0,1) for j in(-1,0,1)])
    ids=np.tile(np.arange(len(pts)),9); sc=np.array([sx,sy])
    y,x=np.mgrid[0:n,0:n]/n; q=np.stack([x.ravel(),y.ravel()],1)*sc
    ok=((P>-.35)&(P<1.35)).all(1); P=P[ok]; ids=ids[ok]; i=np.empty((n*n,2),int)
    for a in range(0,n*n,16384):
        D=((q[a:a+16384,None]-(P*sc)[None])**2).sum(2); j=np.argpartition(D,1,axis=1)[:,:2]
        d=np.take_along_axis(D,j,1); i[a:a+16384]=np.take_along_axis(j,np.argsort(d,1),1)
    p1=P[i[:,0]]*sc; p2=P[i[:,1]]*sc
    e=np.abs((((p1+p2)/2-q)*((p2-p1)/np.linalg.norm(p2-p1,axis=1,keepdims=True))).sum(1))
    return e.reshape(n,n),ids[i[:,0]].reshape(n,n)
def save(name,col,h,k,target=0.62):
    col=np.clip(col,0,None); col=np.clip(col*(target/col.mean()),0,1)
    Image.fromarray((col*255).astype('uint8')).save(f'{OUT}/Doku_{name}.png')
    Image.fromarray(((normal(h,k)*.5+.5)*255).astype('uint8')).save(f'{OUT}/Doku_{name}_N.png')
    print(name,round(col.mean(),3),round(col.std(),3))
def tint(g,c): return g[...,None]*np.array(c)
def mix(a,b,t): return a*(1-t[...,None])+b*t[...,None]

def siva(n=1024):  # 3.2 m; alt kenar = duvarin dibi
    y,x=np.mgrid[0:n,0:n]/n; up=1-y
    h=noise(n,2.4,lo=3)*.5+noise(n,1.2,lo=40)*.18
    g=1+noise(n,2.6)*.05+noise(n,1.4,lo=20)*.03
    col=tint(g,[1,.97,.9])
    # catlaklar
    e,_=voronoi(n,rng.random((26,2))); w=noise(n,2,lo=6)*.006; e=np.abs(e+w)
    cr=ss(.0035,.0008,e)*ss(.1,.9,noise(n,2.5)); h-=cr*1.6; col*= (1-.6*cr)[...,None]
    # dokulmus siva: altindan tugla/cita
    m=noise(n,2.8,lo=2)+noise(n,1.6,lo=25)*.16+ss(.45,0,up)*.5
    f=ss(1.72,1.78,m); rim=ss(1.6,1.75,m)-f
    by=(up*26); row=np.floor(by); bx=x*13+(row%2)*.5
    mort=np.minimum(np.abs(by-np.round(by))/26,np.abs(bx-np.round(bx))/13)
    brick=ss(.002,.006,mort); rid=(np.floor(bx)%13*7.3+row*3.7)%1
    bc=mix(tint(np.full((n,n),.5),[1,.95,.85]),tint(.62+.22*rid+noise(n,1.6,lo=10)*.06,[1,.62,.46]),brick)
    col=mix(col,bc*.8,f); h=h*(1-f)+f*(-2.2+brick*.9+noise(n,1.2,lo=30)*.15); col*=(1-.25*rim)[...,None]
    # dipte rutubet ve yosun, ustten akan lekeler
    d=ss(.34,.0,up+noise(n,2.4,lo=2)*.05); col=mix(col,col*np.array([.46,.47,.38]),d*.9)
    st=noise(n,1.8,ax=.0+1,ay=.06,lo=4).T; s=ss(.4,1.8,st)*ss(.35,1,up); col=mix(col,col*np.array([.62,.57,.5]),s*.8)
    save('Siva',col,h,2.2)
def tas(n=1024):  # 2 m
    pts=[]; rows=9
    for r in range(rows):
        k=int(rng.integers(5,8)); off=rng.random()
        for i in range(k): pts.append([((i+off+rng.uniform(-.22,.22))/k)%1,(r+.5+rng.uniform(-.18,.18))/rows])
    e,i=voronoi(n,np.array(pts),1,1.35); e=e+noise(n,2,lo=8)*.0022
    b=ss(.003,.02,e); t=rng.random(len(pts)); t2=rng.random(len(pts)); tilt=rng.uniform(-1,1,(len(pts),2))
    y,x=np.mgrid[0:n,0:n]/n; dx=(x-np.array(pts)[i][...,0]+.5)%1-.5; dy=(y-np.array(pts)[i][...,1]+.5)%1-.5
    rough=noise(n,2,lo=10)*.22+noise(n,1.2,lo=50)*.1
    h=b*(2.4+t[i]*.8+(dx*tilt[i][...,0]+dy*tilt[i][...,1])*9)+rough*(.5+.5*b)
    g=.72+.26*t[i]+rough*.12; warm=t2[i]
    st=np.stack([g*(1+.05*warm),g*(1+.01*warm),g*(1-.07*warm)],2)
    col=mix(tint(.4+noise(n,1.4,lo=20)*.04,[1,.95,.86]),st,b)
    mo=ss(.9,1.8,noise(n,2.4,lo=2)+(1-b)*.7+noise(n,1.3,lo=20)*.2); col=mix(col,col*np.array([.55,.62,.4]),mo*.75)
    save('Tas',col,h,2.4)
def ahsap(n=1024):  # 1.6 m, 8 tahta, damar yatay
    rows=8; y,x=np.mgrid[0:n,0:n]/n; r=np.floor(y*rows).astype(int); fy=y*rows-r
    g=np.zeros((n,n)); h=np.zeros((n,n)); hue=np.zeros((n,n))
    for k in range(rows):
        w=noise(n,2.6,ax=1,ay=.35,lo=2)*.05
        yy=fy*3.2+w*6+rng.random()*9
        kx,ky=rng.random(),rng.uniform(.25,.75)
        ddx=((x-kx+.5)%1-.5)*8; ddy=(fy-ky)*1.6; kd=np.sqrt((ddx*.9)**2+(ddy*2.2)**2)
        yy=yy+np.exp(-kd*3)*1.8*np.sign(ddy+1e-6)
        ring=.5+.5*np.sin(yy*9+noise(n,2,ax=.5,ay=1.2,lo=3)*.5)
        fine=noise(n,1.2,ax=1,ay=.05,lo=14)
        knot=ss(.2,.08,kd)
        gg=.82+rng.uniform(-.2,.2)+ring**2*.2+fine*.08-knot*.45
        crack=ss(1.9,2.6,noise(n,1.7,ax=1,ay=.04,lo=9))
        hh=ring*.35+fine*.16-crack*1.2-knot*.4
        m=r==k; g[m]=(gg-crack*.35)[m]; h[m]=hh[m]; hue[m]=rng.uniform(-.05,.05)
    ed=np.minimum(fy,1-fy)*200/1000*8  # plank kenari
    ew=np.minimum(fy,1-fy)+noise(n,2,ax=1,ay=.5,lo=4)*.004
    seam=ss(.004,.05,ew); h=h*seam+(seam-1)*3.2; g=g*(.22+.78*ss(.0,.045,ew))
    g*=1+noise(n,2.5)*.07
    col=np.stack([g*(1+hue),g*.97,g*(.92-hue)],2)
    gr=ss(.6,2,noise(n,2.3,lo=2)); col=mix(col,(col.mean(2)[...,None])*np.array([.9,.95,.95]),gr*.7)
    save('Ahsap',col,h,1.7)
def cati(n=1024):  # 2 m, 8 sira ahsap pul
    rows=8; y,x=np.mgrid[0:n,0:n]/n; r=np.floor(y*rows).astype(int); fy=y*rows-r # fy=1 alt uc
    g=np.zeros((n,n)); h=np.zeros((n,n)); mo=noise(n,2.4,lo=2)+noise(n,1.3,lo=20)*.25
    grain=noise(n,1.4,ax=.07,ay=1,lo=10)
    for k in range(rows):
        c=[0.]
        while c[-1]<1: c.append(c[-1]+rng.uniform(.045,.1))
        c=np.array(c)/c[-1]; o=rng.random(); xx=(x+o)%1; i=np.searchsorted(c,xx,side='right')-1; i=np.clip(i,0,len(c)-2)
        t=rng.random(len(c)); lw=rng.uniform(.82,1,len(c)); lw[rng.random(len(c))<.08]=.55
        dd=np.minimum(xx-c[i],c[i+1]-xx); s=ss(.0006,.004,dd); end=ss(lw[i]+.01,lw[i]-.03,fy+grain*.006)
        hh=s*(1.2+t[i]*.8)+fy*2.2; hh=np.where(end>.5,hh,-.8)+grain*.18
        gg=(.7+.34*t[i])*(.35+.65*s)*(.4+.6*end)*(.72+.28*ss(0,.3,fy))+grain*.04
        m=r==k; g[m]=gg[m]; h[m]=hh[m]
    col=tint(g,[1,.97,.93]); col=mix(col,col*np.array([.6,.7,.42]),ss(.5,1.8,mo)*.85)
    save('Cati',col,h,2.0)
def kiremit(n=1024):  # 2 m, 8 sira, 10 sutun oluklu kiremit
    rows,cols=8,10; y,x=np.mgrid[0:n,0:n]/n; r=np.floor(y*rows).astype(int); fy=y*rows-r
    xx=x*cols; i=np.floor(xx).astype(int); fx=xx-i; t=rng.random((rows,cols))[r,i]; sh=rng.uniform(-.06,.06,(rows,cols))[r,i]
    prof=np.sqrt(np.clip(1-((fx-.5)*2.1)**2,0,1)); ruf=noise(n,1.6,lo=12)
    end=ss(.0,.03,.97+sh*.5-fy); h=prof*9+fy*3*end+ruf*.22-(1-end)*4
    g=(.74+.24*t)*(.4+.6*prof**.7)*(.35+.65*end)*(.75+.25*ss(0,.3,fy))+ruf*.035
    col=np.stack([g*1.06,g*(.96+.05*t),g*(.92+.06*t)],2)
    mo=ss(.8,1.8,noise(n,2.4,lo=2)+(1-prof)*.8); col=mix(col,col*np.array([.5,.6,.4]),mo*.8)
    save('Kiremit',col,h,.8)
def saman(n=512):  # 1.2 m, teller dikey
    a=noise(n,1.5,ax=.06,ay=1,lo=10); b=noise(n,1.4,ax=.1,ay=1,lo=24)
    # ax buyuk = x'te hizli degisir
    h=a*.6+b*.4; g=.8+a*.13+b*.08+noise(n,2.4)*.07
    col=tint(g,[1,.96,.84]); d=ss(.7,2,noise(n,2.3,lo=2)); col=mix(col,col*np.array([.6,.6,.5]),d*.7)
    save('Saman',col,h,1.4)
def kumas(n=512):  # 0.5 m
    y,x=np.mgrid[0:n,0:n]/n; k=64
    u=np.sin(x*k*np.pi*2)*.5+.5; v=np.sin(y*k*np.pi*2)*.5+.5; c=((np.floor(x*k*2)+np.floor(y*k*2))%2)
    h=np.where(c>0,u,v)*.9+noise(n,2,lo=3)*.5; g=.8+.2*np.where(c>0,u,v)+noise(n,1.5,ax=1,ay=.2,lo=8)*.04+noise(n,2.4)*.06
    col=tint(g,[1,.97,.92]); st=ss(.9,1.9,noise(n,2.6)); col=mix(col,col*np.array([.6,.53,.45]),st*.8)
    save('Kumas',col,h,.9)
def kabuk(n=512):  # 1 m, catlaklar dikey
    e,i=voronoi(n,rng.random((150,2)),3.6,1); e=e+noise(n,1.8,ax=.4,ay=1,lo=6)*.014
    b=ss(-.01,.06,e); ruf=noise(n,1.5,ax=.3,ay=1,lo=8); h=b*3+ruf*.5; g=.35+.6*b+ruf*.08+rng.random(150)[i]*.15
    col=tint(g,[1,.95,.88]); mo=ss(.8,1.8,noise(n,2.3,lo=2)); col=mix(col,col*np.array([.62,.72,.45]),mo*.6)
    save('Kabuk',col,h,1.3)
if __name__=='__main__':
    for f in (sys.argv[1:] or ['siva','tas','ahsap','cati','kiremit','saman','kumas','kabuk']): globals()[f]()
