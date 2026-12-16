from PIL import Image, ImageDraw
from pathlib import Path
Path("Assets").mkdir(exist_ok=True)
S=256
im=Image.new("RGBA",(S,S),(18,20,28,255))
d=ImageDraw.Draw(im)
p=[(128,24),(211,70),(211,174),(128,230),(45,174),(45,70)]
d.line(p+[p[0]],fill=(245,245,250,255),width=13,joint="curve")
d.line([(128,24),(128,126),(211,174)],fill=(245,245,250,255),width=12,joint="curve")
d.line([(128,126),(45,174)],fill=(245,245,250,255),width=12,joint="curve")
d.line([(45,70),(128,126),(211,70)],fill=(154,132,255,255),width=10,joint="curve")
im.save("Assets/ward.ico",format="ICO",sizes=[(16,16),(24,24),(32,32),(48,48),(64,64),(128,128),(256,256)])
