# Blender icinde calistirilir: istenen parca dosyalari PARCALAR listesine yazilir
import bpy
D=globals().get('PROJE') or bpy.path.abspath('//..')
g={'__name__':'kit','__file__':D+'/Blender/scripts/kit.py'}
for f in ['kit.py']+list(globals().get('PARCALAR',['ev_parcalari.py'])): exec(compile(open(D+'/Blender/scripts/'+f,encoding='utf-8').read(),f,'exec'),g)
