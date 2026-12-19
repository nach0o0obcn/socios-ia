import * as THREE from 'three';

// Texturas deterministas que se crean una sola vez, sin descargar imágenes.
let seed = 375;
const rand = () => (seed = Math.imul(1664525, seed) + 1013904223 >>> 0) / 4294967296;
function texture(w,h,draw) {
  const c=document.createElement('canvas'); c.width=w; c.height=h;
  draw(c.getContext('2d'), w, h);
  const t=new THREE.CanvasTexture(c);
  t.colorSpace=THREE.SRGBColorSpace; t.anisotropy=4;
  return t;
}
export function wood(planks) {
  return texture(1024,1024,(ctx,w,h)=>{
    const step=h/planks;
    for(let i=0;i<planks;i++) {
      const y=i*step;
      ctx.fillStyle=planks===1?'#e4ad79':['#995f45','#ac7356','#ad7456','#b97e5b'][i%4];
      ctx.fillRect(0,y,w,step);
      for(let j=0;j<step*2;j++) {
        const y0=y+rand()*step, x=rand()*w-w*.6;
        ctx.strokeStyle=rand()<.5?'rgba(75,31,8,.09)':'rgba(255,230,180,.12)';
        ctx.lineWidth=.2+rand()*1.4;
        ctx.beginPath(); ctx.moveTo(x,y0);
        ctx.bezierCurveTo(x+260,y0+rand()*9,x+380,y0-rand()*11,x+w,y0); ctx.stroke();
      }
      if(planks>1) {
        ctx.fillStyle='#522d2588'; ctx.fillRect(0,y,w,1.8);
        ctx.fillRect(rand()*w,y,1.5,step);
      }
    }
  });
}

function skyline() {
  return texture(1600,900,(g,w,h)=>{
    const sky=g.createLinearGradient(0,0,0,h);
    ['#4563a2','#a3aade','#ffaf9c','#ffda9d','#ac8190'].forEach((col,i)=>sky.addColorStop(i*.21,col));
    g.fillStyle=sky; g.fillRect(0,0,w,h);
    const sx=560, sy=368;
    const sun=g.createRadialGradient(sx,sy,45,sx,sy,400);
    sun.addColorStop(0,'#ffe9b8');sun.addColorStop(1,'#ffb3a000');
    g.fillStyle=sun; g.fillRect(0,0,w,h);
    g.fillStyle='#fffee0';g.beginPath();g.arc(sx,sy,64,0,Math.PI*2);g.fill();
    for(let j=0;j<50;j++){
      g.fillStyle='rgba(255,232,218,.22)';g.beginPath();
      g.ellipse(rand()*w,rand()*430,rand()*165,1+rand()*6,-.04,0,Math.PI*2);g.fill();
    }
    for(let layer=0;layer<3;layer++){
      g.fillStyle=['#da918e','#aa7f96','#837493'][layer]; g.beginPath();g.moveTo(0,h);
      for(let x=0;x<=w;x+=8) g.lineTo(x,468+layer*55+Math.sin(x*.012+layer)*32+Math.cos(x*.023)*12+rand()*8);
      g.lineTo(w,h);g.fill();
    }
    for(let z=0;z<3;z++) {
      const k=z+1;
      for(let x=-15;x<w;) {
        const b=32+rand()*28*k, y=552+z*104-rand()*150-((x>760 && x<900 || x<200)&&z===1?150:0);
        g.fillStyle=['#746885','#494965','#283752'][z];
        g.fillRect(x,y,b,h-y);
        if(rand()<.4) { g.fillRect(x+b*.18,y-b*.14,b*.64,b*.15);g.fillRect(x+b/2,y-58,3,58); }
        g.fillStyle='#ffae774f';g.fillRect(x,y,b*.18,h-y);
        for(let i=x+6;i<x+b-7;i+=5*k) for(let j=y+10;j<h;j+=6*k) {
          if(rand()<.55) continue;
          g.fillStyle=rand()<.5?'#ffcf91':'#a2bbd4';g.fillRect(i,j,2.7*k,2*k);
        }
        x+=b+rand()*24;
      }
    }
    const glow=g.createLinearGradient(0,560,0,h);glow.addColorStop(0,'#23345a00');glow.addColorStop(1,'#14283e99');
    g.fillStyle=glow;g.fillRect(0,560,w,340);
  });
}

const flat = color => new THREE.MeshBasicMaterial({color,toneMapped:false});
const brass = new THREE.MeshStandardMaterial({color:0xe6a66b,roughness:.36,metalness:.24});
const trim = flat(0xffda98);
const aqua = flat(0x84f6df);
const ink = new THREE.MeshStandardMaterial({color:0x18283c,roughness:.45});
const fade = texture(128,128,g=>{
  const grad=g.createRadialGradient(64,64,0,64,64,64);
  grad.addColorStop(0,'white');grad.addColorStop(.42,'#ffffffaa');grad.addColorStop(1,'#ffffff00');
  g.fillStyle=grad;g.fillRect(0,0,128,128);
});
export function shade(parent,x,y,z,w,d,opacity=.55) {
  const mesh=new THREE.Mesh(new THREE.PlaneGeometry(w,d),new THREE.MeshBasicMaterial({
    map:fade,color:0x080919,transparent:true,opacity,depthWrite:false
  }));
  mesh.rotation.x=-Math.PI/2;mesh.position.set(x,y,z);parent.add(mesh);
  return mesh;
}
export function disc(parent,y,r0,r1,material) {
  const ring=new THREE.Mesh(new THREE.RingGeometry(r0,r1,96),material);
  ring.rotation.x=-Math.PI/2;ring.position.y=y;parent.add(ring);
  return ring;
}
export function interior(scene,box,mat,S,T,H,w0,w1,wt) {
  const span=w1-w0, center=(w1+w0)/2;
  const panorama=new THREE.Mesh(new THREE.PlaneGeometry(span+.03,wt),
    new THREE.MeshBasicMaterial({map:skyline(),toneMapped:false}));
  panorama.rotation.y=Math.PI/2;panorama.position.set(-S-.02,wt/2,center);scene.add(panorama);
  for(let i=0;i<=4;i++) box(.115,wt,.055,ink,-S+.02,wt/2,w0+i*span/4);
  box(.14,.07,span,ink,-S+.02,wt-.02,center);
  box(.09,.034,span,ink,-S+.02,wt-.41,center);
  box(.26,.12,span+.1,ink,-S+.09,.12,center);
  box(.028,.022,span,trim,-S+.223,.143,center,scene,false);
  // Zócalo de tres capas con una línea luminosa.
  box(7.18,.05,7.18,brass,-.08,-.05,-.08);
  box(7.17,.03,7.17,aqua,-.08,-.305,-.08,scene,false);
  box(7.06,.1,7.06,ink,-.08,-.43,-.08);
  box(.185,.055,7.17,brass,-S-T/2,H,-.08);
  box(7.17,.055,.185,brass,-.08,H,-S-T/2);
  box(7,.09,.08,ink,0,.05,-S+.04);
  box(5.2,.022,.03,trim,.88,H-.12,-S+.09,scene,false);
  // Biblioteca empotrada con libros agrupados, jarrón y escultura.
  const x0=-1.98;
  box(1.52,2.48,.06,ink,x0,1.54,-S+.05);
  for (const x of [x0-.75,x0+.75]) box(.055,2.55,.37,brass,x,1.54,-S+.19);
  const shelf=mat(0x956246);
  for(let i=0;i<5;i++){
    const y=.3+i*.62;
    box(1.52,.052,.4,shelf,x0,y,-S+.2);
    if(i>0) box(1.43,.017,.025,trim,x0,y-.035,-S+.365,scene,false);
    if(i===4) continue;
    const cols=[0xd6ac78,0x337f83,0xeee1c9,0x98615b,0x627797].map(c=>mat(c));
    for(let j=0;j<6;j++){
      const x=x0+(i%2===0?-.63:.1)+j*.094,h=.24+rand()*.21;
      box(.083,h,.19,cols[(i+j)%5],x,y+.026+h/2,-S+.245);
      box(.074,.018,.012,brass,x,y+.095,-S+.343,scene,false);
    }
    if(i%2===0){
      const vase=new THREE.Mesh(new THREE.SphereGeometry(.158,20,16),cols[i+1]);
      vase.scale.y=1.2;vase.position.set(x0+.33,y+.21,-S+.22);scene.add(vase);
      box(.095,.12,.1,brass,x0+.33,y+.39,-S+.22);
    } else {
      const art=new THREE.Mesh(new THREE.TorusGeometry(.181,.032,12,32),brass);
      art.position.set(x0-.32,y+.26,-S+.22);scene.add(art);
      box(.33,.07,.17,cols[2],x0-.32,y+.061,-S+.23);
    }
  }
  // Lavado de luz cálida bajo el aparador y apliques junto a la pantalla.
  for (const x of [-.25,2.95]) {
    box(.11,1.18,.14,ink,x,1.97,-S+.16);
    box(.066,1.03,.024,trim,x,1.97,-S+.24,scene,false);
    const glow=shade(scene,x,1.97,-S+.1,1.05,2.65,.53);
    glow.rotation.x=0; glow.material.color.setHex(0xff9a4e);glow.material.blending=THREE.AdditiveBlending;
  }
  box(2.94,.03,.31,trim,1.35,.55,-S+.25,scene,false);
  shade(scene,1.35,.009,-3.18,4,1.2);
  shade(scene,-2.85,.012,-2.85,1.23,1.23);
  const light=new THREE.PointLight(0xffb56e,2.1,4,2);
  light.position.set(1.3,1.85,-2.38);scene.add(light);
}

export function tableDetails(scene,box,TR,TH,people) {
  const y=TH+.032;
  disc(scene,y,TR-.065,TR-.048,brass);
  disc(scene,y,.5,.512,brass);
  const band=new THREE.Mesh(new THREE.CylinderGeometry(TR-.018,TR-.018,.065,96),ink);
  band.position.y=TH-.052;scene.add(band);
  const led=new THREE.Mesh(new THREE.CylinderGeometry(TR-.012,TR-.012,.016,96),trim);
  led.position.y=TH-.049;scene.add(led);
  shade(scene,0,.029,0,3.8,3.8,.72);
  for(let i=0;i<people.length;i++) {
    const a=Math.PI/4+i*2*Math.PI/people.length;
    const pad=new THREE.Group();pad.position.set(Math.cos(a)*(TR-.25),y,Math.sin(a)*(TR-.25));
    pad.lookAt(0,y,0);scene.add(pad);
    box(.333,.014,.225,ink,0,.009,0,pad);
    box(.28,.008,.024,flat(people[i].color),0,.017,-.08,pad,false);
    for(let j=0;j<3;j++) box(.23-j*.042,.006,.009,j===0?aqua:brass,-.02*j,.018,.04-j*.03,pad,false);
    shade(pad,0,.002,0,.55,.44,.49);
  }
  const hub=new THREE.Mesh(new THREE.CylinderGeometry(.235,.26,.055,48),ink);
  hub.position.set(.35,y+.028,-.15);scene.add(hub);
  disc(hub,.03,.184,.198,aqua);
  for(let i=-3;i<=3;i++) box(.017,.006,.05+.1*Math.abs(Math.sin(i*2+.6)),aqua,i*.034,.03,0,hub,false);
}
