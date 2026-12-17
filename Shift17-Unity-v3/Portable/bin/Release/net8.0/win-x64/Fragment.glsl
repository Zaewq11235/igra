#version 330
in vec3 pos;
in vec3 n;
in vec2 uv;
in vec4 tint;
uniform sampler2D texture0;
uniform vec3 eye;
uniform vec3 look;
uniform float now;
uniform float torch;
out vec4 finalColor;
void main(){
 vec3 p=pos;
 vec4 base=texture(texture0,uv)*tint;
 float glow=tint.a;

    vec3 delta = p - eye;
    float deck=smoothstep(7.,10.,eye.y);
    float cellar=1.-smoothstep(-10.,-7.,eye.y);
    p.y-=14.*(deck-cellar);
    float day=deck*(1.-smoothstep(-1.,7.,p.z));
    float depth = max(.001,length(delta));
    vec3 ray = delta / depth;
    float z = p.z - 13.0 * floor(p.z / 13.0);
    float side = abs(p.x);
    float a = smoothstep(1.7,3.8,side);
    float hall = 1.0-smoothstep(51.5,53.0,p.z);
    float dx = mix(side-2.,side,hall);
    float dz = mix(p.z-56.9,mix(min(abs(z-2.65),abs(z-8.85)),abs(abs(z-6.5)-2.56),a),hall);
    vec3 local = vec3(dx,p.y-3.49,dz);
    float dist2 = dot(local,local);
    float key = mix(1.0/(1.0+dist2*.26),1.0/(1.0+dot(vec3(side-6.79,p.y-3.49,dz),vec3(side-6.79,p.y-3.49,dz))*.26),a*hall);
    float warm = hall*abs(smoothstep(2.9,8.7,z) - (floor(p.z/13.)-floor(p.z/26.)*2.));
    float flick = .965 + .035*sin(now*5.1+p.z*.1) - .14*pow(max(0.,sin(now*1.77)),46.);
    vec3 light = vec3(.305,.35,.386);
    light += mix(vec3(.54,.91,.98),vec3(1.45,.85,.53),warm)*key*1.26*flick;
    light += vec3(.16,.42,.55)*smoothstep(6.6,11.,side);
    vec3 g = vec3(side,p.y-2.1,z-12.6);
    light+=vec3(.88,.21,.08)/(1.+dot(g,g)*.91);
    vec3 h=vec3(side-5.06,p.y-1.6,z-8.17);
    light+=vec3(.06,.68,.44)/(1.+dot(h,h)*1.7);
    float pattern = .5+.5*sin(p.z*2.1+p.x*.72);
    float forwardDot = dot(ray,look);
    float beam = smoothstep(.83,.982,forwardDot);
    float facing = abs(dot(ray,n));
    light += torch * vec3(1.15,1.06,.87)*(.27+.73*facing)*(.24+.87*beam)/(1.+.069*depth*depth);
    light+=deck*vec3(.15,.16,.17)+cellar*vec3(.03,.07,.17);
    light=mix(light,vec3(1.,.98,.86)*(.81+.35*abs(dot(n,vec3(.47,.79,.38)))),day);
    vec3 col = base.rgb * light;
    float floorMask = (1.-smoothstep(.0,.075,p.y)) * abs(n.y);
    float edge = min(abs(side-2.39),min(abs(p.z-13.*floor(p.z/13.+.5)),abs(side-10.86)));
    col*=.74+.26*smoothstep(.0,.54,p.y+edge);
    float shade = max(0.,1.-abs(side-5.06)*.57)*max(0.,1.-min(abs(z-8.52),abs(z-3.65))*.92);
    shade+=max(0.,1.-abs(side-8.46)*.57)*max(0.,1.-abs(z-9.83)*.92);
    col *= 1.-.53*floorMask*hall*shade;
    col+=floorMask * mix(vec3(.22,.41,.42),vec3(.46,.22,.11),warm)*.61*
            pow(max(0.,1.-abs(dx)*.56),2.)*(.44+pattern)*pow(1.-facing,2.);
    col*=.989+.012*sin(68.*p.x+92.*p.y+32.*p.z)*cos(51.*p.z-37.*p.y);
    col = mix(col,base.rgb*(1.+.09*glow),glow);
    col += vec3(.16,.2,.17)*exp(-dist2*3.1);
    float fog=1.-exp(-depth*depth*.00153);
    col=mix(col,mix(vec3(.088,.157,.181),vec3(.98,.81,.62),day),fog*(1.-.6*day));
    col+=.09*day*vec3(.5,.8,1.);
    col*=1.02;
    col += smoothstep(61.5,65.,p.z)*vec3(.43,.29,.12);
    col*=.76+.24*smoothstep(.49,.95,forwardDot);
    if(deck>.5 && abs(glow-253./255.)<.001) {
        vec3 sun=normalize(vec3(.04,.205,-1.));
        float hot=clamp(dot(ray,sun),0.,1.);
        col=mix(vec3(1.,.73,.46),vec3(.29,.73,.92),smoothstep(.0,.56,ray.y));
        col+=vec3(.36,.25,.13)*pow(hot,18.);
        col=mix(col,vec3(1.,1.,.87),smoothstep(.9966,.9968,hot));
    }
    if(deck>.5 && abs(glow-252./255.)<.001){
        float wave=sin(p.z*4.8+1.3*now+.6*sin(p.x*1.73-p.z*2.1))+sin(p.z*2.17-now+p.x*.87);
        float glint=1.-smoothstep(.01,.13,abs(ray.x-.04+wave*.044));
        col=mix(vec3(.045,.41,.53),vec3(.46,.79,.78),.39+wave*.076);
        col+=vec3(.68,.4,.18)*glint*(.62+wave*.2);
    }
    finalColor=vec4(col,1.);
}
