using System;
using System.Collections.Generic;
using V = System.Numerics.Vector3;

namespace Echo17
{
    // Metres. The forward axis points along the main hall.
    public sealed class Geometry
    {
        public struct Vertex
        {
            public V p,n;
            public float u,v;
            public int rgb,glow;
        }
        public List<Vertex> verts = new List<Vertex>();
        static readonly V X=V.UnitX,Y=V.UnitY,Z=V.UnitZ;
        void Face(V p,V r,V up,int color,int tile,int glow)
        {
            V n=V.Normalize(V.Cross(r,up));
            Vertex vert=new Vertex{n=n,rgb=color,glow=glow};
            float u=(tile%8+.009f)/8,v=(tile/8+.009f)/8;
            const float size=.982f/8;
            vert.p=p-r+up;vert.u=u;vert.v=v;verts.Add(vert);
            vert.p=p+r+up;vert.u=u+size;verts.Add(vert);
            vert.p=p+r-up;vert.v=v+size;verts.Add(vert);
            vert.p=p-r-up;vert.u=u;verts.Add(vert);
        }
        public void Box(float x,float y,float z,float w,float h,float d,int c,int t=0,int glow=0,float angle=0)
        {
            float s=(float)Math.Sin(angle),a=(float)Math.Cos(angle);
            V r=new V(a,0,-s)*(w/2), f=new V(s,0,a)*(d/2);
            Cuboid(new V(x,y,z),r,Y*(h/2),f,c,t,glow);
        }
        void Cuboid(V p,V r,V up,V f,int c,int tile,int glow)
        {
            Face(p-f,r,up,c,tile,glow);Face(p+f,-r,up,c,tile,glow);
            Face(p+r,f,up,c,tile,glow);Face(p-r,-f,up,c,tile,glow);
            Face(p+up,r,f,c,tile,glow);Face(p-up,r,-f,c,tile,glow);
        }
        public void Rod(V a,V b,float size,int c,int tile=0)
        {
            V dir=b-a;
            V r=V.Normalize(V.Cross(dir,Math.Abs(dir.Y)>.95*dir.Length()?X:Y))*(size/2);
            V up=V.Normalize(V.Cross(dir,r))*(size/2);
            Cuboid((a+b)/2,r,up,dir/2,c,tile,0);
        }
    }

    public sealed partial class Campus
    {
        public struct Obstacle
        {
            public float x,z,dx,dz;
            public int door,floor;
            public bool Blocks(float a,float b,float margin,int open,int level=0)
                => floor==level&&(door==0||door>open)&&Math.Abs(a-x)<dx+margin&&Math.Abs(b-z)<dz+margin;
        }
        public readonly List<Obstacle> walls=new List<Obstacle>();
        public readonly Geometry shell=new Geometry();
        public readonly V[] paper=new V[24],pc=new V[13],gate=new V[7];
        static readonly int[] paint={0x437577,0x646e81,0x8c5349,0x547362};
        const int Iron=0x344446,Black=0x172327,White=0xffffff,Oak=0xae7951,Clay=0xd86a32,Cream=0xd3c6a5,Gold=0xffac41;
        readonly Random rand=new Random(1221);
        float R(float min,float max)=>(float)rand.NextDouble()*(max-min)+min;
        void B(float x,float y,float z,float w,float h,float d,int c,int t=0,int glow=0,float angle=0)
            =>shell.Box(x,y+offset,z,w,h,d,c,t,glow,angle);
        void Solid(float x,float z,float w,float d,int door=0)
            =>walls.Add(new Obstacle{floor=floor,x=x,z=z,dx=w/2,dz=d/2,door=door});
        void Rod(float x,float y,float z,float x2,float y2,float z2,float size,int c)
            =>shell.Rod(new V(x,y+offset,z),new V(x2,y2+offset,z2),size,c,1);
        public Campus()
        {
            Wing(0);Mirror();
            for(int i=1;i<4;i++)Wing(i);
            FinalRoom();Lift(-2.44f,55.6f);
            Annex(1);Annex(-1);floor=0;
        }
        void Lamp(float x,float z,bool amber=false)
        {
            for(int j=-1;j<=1;j+=2) B(x+j*.57f,3.8f,z,.026f,.4f,.03f,Black);
            B(x,3.56f,z,1.64f,.14f,.46f,Iron,1);
            for(int j=-1;j<=1;j+=2)B(x,3.47f,z+j*.106f,1.48f,.05f,.077f,amber?0xffbe77:0xbffff7,0,250);
            for(int j=-1;j<=1;j+=2)B(x+j*.83f,3.54f,z,.045f,.2f,.47f,Black);
        }
        void Surface(float x,float z,float w,float d,int c)
        {
            B(x,-.06f,z,w,.12f,d,c,3);
            B(x,4.08f,z,w,.16f,d,0x888d86,2);
        }
        void Wing(int i)
        {
            float z=i*13+6.5f;
            int color=paint[i];
            for(int j=-1;j<=1;j+=2)
            {
                Surface(0,z+j*3.25f,5,6.5f,0xaaaa99);
                B(j*1.72f,.007f,z,.09f,.012f,13,Clay);
                B(j*1.58f,.007f,z,.033f,.012f,13,0xeccd8c);
                for(int k=-1;k<=1;k+=2)
                {
                    float a=z+k*4;
                    B(j*2.52f,2,a,.24f,4,5,White,38+(i+(k==j?0:1))%4);Solid(j*2.52f,a,.24f,5);
                    B(j*2.39f,.79f,a,.04f,1.58f,5,color,5);
                    B(j*2.347f,1.61f,a,.09f,.09f,5,0xa89576,1);
                    B(j*2.34f,.09f,a,.12f,.18f,5,Iron);
                    B(j*2.34f,3.55f,a,.17f,.10f,5,Black);
                    B(j*2.32f,2.23f,a+k*.94f,.05f,1.04f,.78f,White,26+(i+(k==j?0:1))%3);
                    B(j*2.25f,1.98f,z+k*1.54f,.4f,3.96f,.23f,Iron,1);
                    B(j*2.22f,1.36f,z+k*1.54f,.45f,2.72f,.11f,0xba7748,1);
                    Solid(j*2.26f,z+k*1.54f,.43f,.24f);
                }
                int room=i*2+(j==1?1:0);
                B(j*2.5f,3.4f,z,.4f,1.2f,3,Iron,1);
                B(j*2.27f,3.25f,z,.09f,.64f,1.85f,White,8+room,125);
                B(j*1.95f,2.4f,z-1.68f,.93f,.66f,.12f,Black);
                B(j*1.95f,2.4f,z-1.75f,.93f,.66f,.035f,White,8+room,125);
                B(j*2.19f,3.71f,z,.12f,.14f,13,0x95614a,1);
                for(int v=0;v<4;v++)
                {
                    float a=z-4.27f+j*.52f+i*.17f;
                    float h=3.8f-.42f*v;
                    Rod(j*2.285f,h,a,j*2.285f,h-.27f,a-.26f,.021f,Iron);
                    Rod(j*2.285f,h-.27f,a-.26f,j*2.285f,h-.42f,a,.021f,Iron);
                    Rod(j*2.285f,h-.27f,a-.26f,j*2.285f,h-.34f,a-.54f,.013f,Iron);
                }
                for(int n=0;n<6;n++)B(j*2.19f,3.71f,z-6+n*2.2f,.19f,.20f,.1f,Black);
                for(int n=0;n<3;n++)Locker(j*2.02f,z+2.35f+.66f*n,j);
                Room(room,j,z,color);
            }
            Lamp(0,z-3.85f,i%2==1);Lamp(0,z+2.35f,i%2==0);
            for(int j=0;j<3;j++)
            {
                float x=-1.42f+.18f*j;
                B(x,3.83f,z,.105f,.11f,13,j==0?Clay:Iron,1);
                for(int k=0;k<8;k++)
                {
                    float a=k/8f,b=(k+1)/8f;
                    Rod(x,3.8f-(.53f+.18f*j)*(float)Math.Sin(a*Math.PI),z-4+a*5,x,3.8f-(.53f+.18f*j)*(float)Math.Sin(b*Math.PI),z-4+b*5,.033f,Black);
                }
            }
            float end=z+6.5f;
            for(int s=-1;s<=1;s+=2)
            {
                B(s*1.92f,2,end,1.16f,4,.36f,color,5);Solid(s*1.92f,end,1.16f,.36f);
                B(s*1.33f,1.47f,end,.18f,2.94f,.44f,Iron,1);
                B(s*1.37f,1.39f,end-.235f,.16f,2.72f,.04f,White,30,40);
            }
            B(0,3.4f,end,2.7f,1.2f,.4f,0x33474a,1);
            B(0,3.32f,end-.225f,1.52f,.97f,.05f,White,16+i,130);
            B(0,.035f,end,2.64f,.07f,.52f,White,30);
            gate[i]=new V(0,1.46f,end-.25f);Solid(0,end,2.85f,.29f,i+1);
            Debris(0,z,2.25f,5.9f,44);
            for(int k=0;k<4;k++)
            {
                float x=R(-1.5f,1.1f),z1=R(z-5,z+4);
                Rod(x,.017f,z1,x+.32f,.017f,z1+.35f,.012f,Iron);
                Rod(x+.32f,.017f,z1+.35f,x+.65f,.017f,z1+.39f,.012f,Iron);
            }
        }
        void Locker(float x,float z,int s)
        {
            B(x,1.03f,z,.59f,2.06f,.64f,0x526061,1);Solid(x,z,.59f,.64f);
            B(x-s*.304f,1.04f,z,.04f,1.9f,.56f,0x768681,1);
            for(int n=0;n<4;n++)B(x-s*.33f,1.58f+n*.062f,z,.018f,.029f,.31f,Black);
            B(x-s*.352f,.99f,z-.19f,.05f,.15f,.037f,Black);
        }
        void Room(int room,int s,float z,int color)
        {
            float mid=s*6.79f;
            for(int j=-1;j<=1;j+=2)
            {
                Surface(mid+s*j*2.12f,z,4.24f,11.6f,room%2==0?0xb1a78e:0x8c9892);
                B(mid,2,z+j*5.7f,8.48f,4,.2f,White,38+(room+1+j)%4);Solid(mid,z+j*5.7f,8.48f,.2f);
                B(mid,.79f,z+j*5.58f,8.48f,1.58f,.06f,color,5);
                B(mid,1.61f,z+j*5.54f,8.48f,.08f,.1f,Oak,4);
                B(mid,3.72f,z+j*4.86f,8.48f,.54f,.22f,Iron,1);
                Lamp(mid,z+j*2.56f,(room+j+1)%3==0);
            }
            B(s*11,2,z,.24f,4,11.6f,0xbaae94,2);Solid(s*11,z,.24f,11.6f);
            for(int i=-1;i<=1;i++)
            {
                float a=z+i*3.42f;
                B(s*10.86f,2.26f,a,.06f,2.56f,2.74f,White,i==0&&s<0?6:i>0?36:35,197);
                for(int k=-1;k<=1;k++)
                {
                    B(s*10.8f,2.26f,a+k*1.39f,.15f,2.66f,.077f,Iron);
                    B(s*10.8f,2.26f+k*1.3f,a,.16f,.067f,2.88f,Iron);
                }
                B(s*10.72f,.92f,a,.43f,.11f,3,0xbaac8a,1);
                for(int j=-5;j<=5;j++)B(s*10.69f,.5f,a+j*.19f,.18f,.61f,.135f,0x87938b,1);
                Solid(s*10.74f,a,.42f,3);
                if((room+i)%3==0)for(int j=0;j<3;j++)
                    Rod(s*10.62f,1+j*.74f,a-1.5f,s*10.62f,2+j*.64f,a+1.4f,.16f,Oak);
            }
            B(mid,2.25f,z+5.47f,3.96f,1.72f,.15f,Oak,4);
            B(mid,2.25f,z+5.374f,3.81f,1.57f,.055f,White,room==1||room==3?29:room==4?23:room==6?33:25,35);
            B(s*3.75f,2.25f,z+5.45f,1.11f,1.51f,.044f,White,26+room%3);
            B(s*9.63f,2.61f,z+5.43f,.85f,.85f,.11f,Iron,1);
            B(s*9.63f,2.61f,z+5.35f,.78f,.78f,.063f,White,37,48);
            Desk(s*5,z-2.85f);Desk(s*8.46f,z+3.33f);
            paper[room*2]=new V(s*5,.932f,z-2.85f);
            paper[room*2+1]=new V(s*8.46f,.932f,z+3.33f);
            Desk(s*5.09f,z+2.03f);
            pc[room]=new V(s*5.09f,1.32f,z+1.79f);Computer(s*5.09f,z+2.03f,true);
            for(int k=0;k<3;k++)
            {
                float x=s*(4.05f+2.3f*k);
                if(room==0||room==2||room==7)Shelf(x,z-5.01f,room==2);
                else if(room==1||room==3){Desk(x,z-4.77f);Chair(x,z-3.91f);if(room==3)Computer(x,z-4.77f,false);}
                else Rack(x,z-5,room==6);
            }
            switch(room)
            {
                case 0:
                    Desk(-8,z-.08f);Chair(-8,z-1.23f);
                    for(int i=0;i<7;i++)B(-8+i*.014f,.932f+i*.049f,z,.54f,.047f,.38f,i%2==0?Cream:Clay,4,0,i*.16f);
                    break;
                case 1:case 3:
                    for(int j=0;j<2;j++)
                    { Desk(8.43f,z-2.3f+j*2.43f); Chair(8.43f,z-3.25f+j*2.43f);if(room==3)Computer(8.43f,z-2.3f+j*2.43f,false); }
                    break;
                case 2:case 7:
                    Shelf(s*7.5f,z-1.14f,room==2); Shelf(s*8.74f,z+1.16f,false);break;
                case 4:case 6:
                    for(int k=0;k<3;k++)Rack(s*8.55f,z-2.46f+k*1.56f,room==6);
                    Rod(s*8.96f,1.32f,z+3.6f,s*9.41f,3.19f,z+3.6f,.027f,Iron);
                    break;
                case 5:
                    Desk(s*8.49f,z-.6f);
                    for(int k=0;k<4;k++)B(8.15f+k*.09f,1.07f,z-.64f,.53f,.31f,.4f,k%2==0?Clay:Iron,1);
                    for(int j=0;j<6;j++)Rod(7+j*.38f,.06f,z-2.56f,7.88f+j*.38f,.06f,z-1.62f,.117f,Iron);
                    break;
            }
            // Alternate placements require searching both ends of a room.
            if(room==1)paper[room*2]=new V(8.43f,.932f,z+.13f);
            if(room==2)paper[room*2]=new V(-5.44f,.932f,z-2.85f);
            if(room==3)paper[room*2+1]=new V(7.7f,.932f,z+.13f);
            if(room==4)paper[room*2]=new V(-4.44f,.932f,z-2.85f);
            if(room==5)paper[room*2+1]=new V(7.8f,.932f,z-.6f);
            if(room==6)paper[room*2+1]=new V(-8.98f,.932f,z+3.33f);
            if(room==7)paper[room*2]=new V(4.44f,.932f,z-2.85f);
            for(int j=0;j<4;j++)
            {
                float u=R(3.2f,9.3f)*s;
                for(int k=0;k<6;k++)
                {
                    float d=R(.05f,.24f);
                    B(u+R(-.12f,.12f),3.89f-d*.5f,z-5.587f,.027f,d,.016f,Iron);
                }
            }
            Debris(mid,z,3.75f,5.25f,51);
        }
        void Chair(float x,float z)
        {
            B(x,.49f,z,.54f,.09f,.56f,0x986842,4);B(x,.9f,z-.26f,.54f,.26f,.07f,Oak,4);
            for(int j=-1;j<=1;j+=2){B(x+.2f*j,.49f,z-.25f,.044f,.98f,.043f,Black);B(x+.2f*j,.24f,z+.24f,.043f,.48f,.043f,Black);}
            Solid(x,z,.51f,.52f);
        }
        void Shelf(float x,float z,bool files)
        {
            B(x,1.32f,z,1.85f,2.64f,.61f,files?Iron:0x694934,4);Solid(x,z,1.88f,.8f);
            for(int j=0;j<5;j++)
            {
                float y=.29f+j*.506f;
                B(x,y-.22f,z+.32f,1.88f,.055f,.24f,Iron);
                if(files)for(int n=-1;n<=1;n++)
                {
                    B(x+n*.58f,y,z+.32f,.56f,.43f,.1f,0x849086,1);
                    B(x+n*.58f,y,z+.384f,.19f,.07f,.036f,Cream);
                }
                else for(int n=0;n<13;n++)
                {
                    float h=R(.21f,.4f);B(x-.79f+n*.126f,y-.18f+h*.5f,z+.313f,.11f,h,.16f,n%4==0?Cream:n%3==0?Clay:paint[(j+n)%4],1);
                }
            }
        }
        void Rack(float x,float z,bool server)
        {
            B(x,1.27f,z,1.27f,2.54f,.82f,Iron,1);Solid(x,z,1.28f,.91f);
            for(int i=0;i<8;i++)
            {
                float y=.24f+i*.29f;
                B(x,y,z+.42f,1.16f,.265f,.055f,server?Black:0x707973,1);
                for(int n=0;n<4;n++)B(x-.46f+n*.1f,y,z+.46f,.053f,.048f,.025f,(i+n)%3==0?0x48ffd2:Gold,0,182);
                B(x+.23f,y,z+.46f,.43f,.076f,.04f,Iron,1);
            }
            if(!server)B(x,1.63f,z+.47f,.88f,.79f,.04f,White,33);
        }
        void Desk(float x,float z)
        {
            B(x,.843f,z,2.15f,.12f,1.02f,Oak,4);Solid(x,z,2.15f,1.02f);
            for(int j=-1;j<=1;j+=2)
            {
                B(x+j*.91f,.394f,z,.088f,.788f,.8f,Iron,1);
                B(x+j*.91f,.059f,z,.164f,.12f,.98f,Black);
            }
            B(x,.61f,z+.34f,1.82f,.34f,.07f,0x77523c,4);
            B(x-.86f,.92f,z+.12f,.24f,.012f,.43f,0xe5e2c4,31,0,.24f);
        }
        void Computer(float x,float z,bool live)
        {
            B(x,1.03f,z+.02f,1.13f,.24f,.72f,0x999780,1);
            B(x,1.477f,z+.04f,.86f,.69f,.61f,Cream,1);
            B(x,1.491f,z-.27f,.747f,.564f,.06f,Black);
            B(x,1.49f,z-.326f,.681f,.499f,.033f,live?White:0x263230,live?20:1,live?241:0);
            B(x,1.028f,z-.36f,.42f,.079f,.045f,Iron);
            B(x,.949f,z-.438f,.73f,.075f,.2f,Cream,1);
            for(int i=0;i<10;i++)B(x-.3f+i*.067f,.994f,z-.438f,.048f,.017f,.16f,Iron);
            if(live)B(x+.47f,1.05f,z-.363f,.062f,.055f,.015f,0x71ffc2,0,247);
        }
        void Debris(float x,float z,float dx,float dz,int n)
        {
            for(int k=0;k<n;k++)
            {
                float a=x+R(-dx,dx),b=z+R(-dz,dz);
                if(k%4==0)B(a,.026f+k*.00015f,b,.28f,.004f,.39f,Cream,31,0,R(-3,3));
                else B(a,.018f,b,R(.03f,.16f),R(.012f,.056f),R(.032f,.13f),k%3==0?0x736956:0x908570,1,0,R(-3,3));
            }
        }
        void FinalRoom()
        {
            for(int j=-1;j<=1;j+=2)
            {
                Surface(2.84f*j,57.5f,5.68f,11,0xaaa998);
                B(5.68f*j,2,57.5f,.24f,4,11,0x345151,5);Solid(5.68f*j,57.5f,.24f,11);
                B(4.05f*j,2,52,3.26f,4,.29f,Iron,1);Solid(4.05f*j,52,3.26f,.29f);
                B(3.55f*j,2,63,4.34f,4,.3f,Cream,2);Solid(3.55f*j,63,4.34f,.3f);
                B(3.46f*j,2.13f,62.77f,2.34f,2.4f,.07f,White,23,110);
                for(int i=0;i<4;i++)
                {
                    float a=54.1f+i*2.24f;
                    Rack(j*4.3f,a,true);
                    for(int v=0;v<6;v++)
                    {
                        B(j*4.3f,.3f+v*.39f,a-.43f,1.11f,.312f,.075f,Black);
                        B(j*4.3f,.3f+v*.39f,a-.483f,.65f,.056f,.032f,Iron);
                        B(j*4.71f,.3f+v*.39f,a-.483f,.05f,.06f,.04f,(v+i)%3==0?Gold:0x33ff93,0,234);
                    }
                }
                Lamp(j*2,56.9f);
            }
            Desk(0,58);Computer(0,58,true);pc[12]=new V(0,1.45f,57.68f);
            gate[6]=new V(0,1.4f,62.8f);Solid(0,63,2.84f,.22f,7);
            B(0,3.4f,63,2.9f,1.2f,.32f,Iron);B(0,3.4f,62.8f,1.76f,.7f,.1f,White,22,242);
            B(0,1.46f,66,9,5,.13f,White,34,255);B(0,-.08f,65,13,.16f,4,0xc3bb91,3);
            Debris(0,57.5f,5,5,73);
        }
        public Geometry Items(int stage)
        {
            var g=new Geometry();
            for(int i=0;i<7;i++)
            {
                var p=gate[i];float h=i==4?14:i==5?-14:0;bool open=stage>=(i==6?Seminar.Total:Seminar.Checks*(i+1));
                for(int j=-1;j<=1;j+=2)
                {
                    float x=j*(open?2.12f:.69f);
                    g.Box(x,h+1.42f,p.Z+(open?.074f:.14f),1.37f,2.84f,.18f,0x824e38,1);
                    for(int n=0;n<5;n++)g.Box(x,h+.29f+n*.54f,p.Z+(open?-.039f:.027f),1.26f,.052f,.055f,Iron,1);
                    g.Box(j*1.26f,h+2.51f,p.Z,.087f,.35f,.056f,open?0x47ffc9:0xff6937,0,250);
                }
                if(!open)g.Box(0,h+1.49f,p.Z-.053f,.75f,.54f,.137f,White,stage==Seminar.Checks*i+32?24:21,240);
            }
            for(int i=0;i<24;i++)
            {
                int at=i/4*Seminar.Checks+(i%4)*8;
                if(stage>at)continue;
                V q=paper[i];
                bool live=stage==at;
                g.Box(q.X,q.Y,q.Z,.51f,.04f,.61f,live?0xffeb9a:0x776b5a,4,live?230:0,.14f);
                g.Box(q.X,q.Y+.025f,q.Z,.425f,.01f,.56f,White,7,live?189:0,.14f);
                if(live)
                {
                    g.Box(q.X,q.Y+.22f,q.Z+.21f,.42f,.54f,.018f,White,7,206);
                    g.Box(q.X,q.Y+.575f,q.Z+.21f,.18f,.04f,.06f,Gold,0,248);
                }
            }
            return g;
        }
    }
}
