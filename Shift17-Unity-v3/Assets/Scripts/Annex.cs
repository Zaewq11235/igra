using System;
using V=System.Numerics.Vector3;

namespace Echo17
{
    public sealed partial class Campus
    {
        int floor;
        float offset=>floor*14;
        public readonly V[] lifts=new V[3];
        void Mirror()
        {
            // Reflect the entire entrance wing behind an opaque frame at z=.16.
            int limit=shell.verts.Count;
            for(int i=0;i<limit;i++)
            {
                var a=shell.verts[i];a.p.Z=.32f-a.p.Z;a.n.Z=-a.n.Z;
                int c=a.rgb;a.rgb=(((c>>16)*68/100)<<16)|((((c>>8)&255)*84/100)<<8)|(c&255);
                shell.verts.Add(a);
            }
            Solid(0,.12f,5,.28f);
            for(int k=-1;k<=1;k+=2)
            {
                B(k*1.95f,2,.07f,1.13f,4,.22f,0x386760,5);
                B(k*1.4f,1.51f,.18f,.077f,2.95f,.102f,Gold,1,112);
            }
            B(0,3.52f,.07f,2.8f,1.08f,.22f,Iron,1);
            B(0,3.47f,.2f,1.76f,.81f,.046f,White,51,169);
            B(0,.06f,.18f,2.8f,.12f,.09f,Iron);
            B(0,3,.18f,2.8f,.06f,.08f,Gold,0,182);
            B(0,1.9f,-13,5,4,.1f,0x263e49,5);
        }
        void Lift(float x,float z)
        {
            lifts[floor+1]=new V(x,offset+1.39f,z-.39f);
            Solid(x,z,2.23f,.69f);
            B(x,1.75f,z,2.23f,3.5f,.66f,Iron,1);
            for(int k=-1;k<=1;k+=2)
            {
                B(x+.47f*k,1.43f,z-.35f,.92f,2.86f,.092f,0x688080,1);
                B(x+1.03f*k,1.46f,z-.38f,.072f,2.9f,.1f,0xffcb65,0,217);
            }
            B(x,1.5f,z-.43f,1.05f,.85f,.065f,White,48,210);
            B(x,3.14f,z-.38f,.89f,.15f,.1f,Gold,0,210);
        }
        void Annex(int level)
        {
            floor=level;bool studio=floor>0;
            int k=studio?4:5,col=studio?0x2a8581:0x9e4437;
            Surface(0,6.5f,5,13,studio?0xd4b48d:0x67848a);
            Surface(0,15,5,4,0x888a82);
            Lamp(0,2.65f);Lamp(0,8.85f,true);Lamp(0,14.7f);
            if(!studio){B(0,2,0,5,4,.27f,col,1);Solid(0,0,5,.22f);B(0,2,.17f,2.2f,1.6f,.06f,White,33);}
            else Terrace();
            B(0,2,17,5,4,.25f,Iron,1);Solid(0,17,5,.25f);Lift(0,16.3f);
            gate[k]=new V(0,1.46f+offset,12.75f);Solid(0,13,2.85f,.29f,k+1);
            B(0,3.44f,13,2.8f,1.12f,.37f,Iron);B(0,3.43f,12.75f,1.5f,1,.05f,White,42+k,170);
            for(int s=-1;s<=1;s+=2)
            {
                int room=2*k+(s+1)/2;
                B(1.94f*s,2,13,1.16f,4,.3f,col,5);Solid(1.94f*s,13,1.16f,.34f);
                B(2.5f*s,2,15,.25f,4,4,col,5);Solid(2.5f*s,15,.25f,4);
                B(1.74f*s,.008f,6.5f,.09f,.012f,13,Gold);
                B(2.5f*s,3.4f,6.5f,.32f,1.2f,3,Iron,1);
                B(2.29f*s,3.36f,6.5f,.1f,.76f,1.82f,White,34+room,162);
                B(1.84f*s,2.36f,4.92f,1.05f,.75f,.15f,White,34+room,160);
                for(int j=-1;j<=1;j+=2)
                {
                    float z=6.5f+j*4;
                    B(2.5f*s,2,z,.24f,4,5,0xdedbc8,2);Solid(2.5f*s,z,.26f,5);
                    B(2.5f*s,.85f,z,.3f,1.7f,5,col,5);
                    B(2.5f*s,1.75f,z,.34f,.1f,5,Gold,1);
                    B(6.7f*s,2,6.5f+j*6.5f,8.3f,4,.25f,col,5);Solid(6.7f*s,6.5f+j*6.5f,8.3f,.25f);
                    Lamp(6.8f*s,6.5f+2.56f*j,s==j);
                    for(int t=0;t<3;t++)
                        B(s*(1.9f-.24f*t),3.7f,z,.14f,.15f,8,t==1?Clay:Iron,1);
                }
                Surface(6.7f*s,6.5f,8.4f,13,studio?0xcebc9a:0x72838a);
                B(s*10.86f,2,6.5f,.26f,4,13,col,1);Solid(s*10.86f,6.5f,.26f,4+9);
                Desk(5*s,9.34f);Computer(5*s,9.34f,true);
                pc[room]=new V(5*s,offset+1.48f,9.02f);
                Desk(5*s,3.65f);Desk(8.43f*s,9.75f);
                paper[room*2]=new V(5*s,offset+.939f,3.64f);paper[room*2+1]=new V(8.43f*s,offset+.939f,9.67f);
                Debris(6.66f*s,6.5f,3.7f,5,48);
                if(studio&&s<0)
                {
                    for(int i=0;i<4;i++)Shelf(-4.3f-i*1.58f,1.3f,false);
                    Rod(-9,.93f,10,-9,2.38f,10,.065f,Iron);
                    for(int i=0;i<6;i++)Rod(-9,2.3f-i*.19f,9.85f,-9,2.3f-i*.19f,10.15f,.074f,Gold);
                    B(-7.3f,2.4f,12.84f,4,2,.06f,White,29);
                }
                else if(studio)
                {
                    B(6.6f,2.4f,.19f,3.36f,1.42f,.09f,White,50,175);
                    Desk(7.23f,3.65f);
                    for(int i=0;i<11;i++){
                        float x=6.39f+i*.17f;B(x,.93f,3.61f,.088f,.061f,.71f,Black);
                        B(x,.995f,3.37f+R(0,.49f),.13f,.069f,.12f,i%3==0?Gold:Cream);
                    }
                    for(int i=-1;i<=1;i+=2){
                        float x=8.38f+i*1.41f;B(x,1.1f,10.42f,1,2.2f,.74f,Black);Solid(x,10.42f,1,.74f);
                        for(int j=0;j<2;j++)B(x,.63f+j,10,.65f,.68f,.12f,0x75554a,37);
                    }
                }
                else if(s<0)
                {
                    for(int i=0;i<4;i++){
                        int x=-4-2*i;
                        B(x,1.8f,1.25f,.61f,3.6f,.63f,i%2==0?Clay:0x468f94,1);Solid(x,1.25f,.62f,.72f);
                        for(int t=0;t<3;t++)B(x,.32f+t*1.48f,1.25f,.73f,.16f,.76f,Iron);
                        B(x,1.53f,1.67f,.8f,.82f,.12f,0xff5031,37,85);
                        B(x,2.4f,12.77f,1.3f,1.3f,.26f,White,37,88);
                    }
                }
                else
                {
                    for(int i=0;i<4;i++)Rack(4.5f+i*1.55f,1.35f,true);
                    B(7.93f,2.1f,12.8f,4,2.5f,.1f,Iron);
                    for(int i=0;i<3;i++)for(int j=0;j<6;j++)
                        B(6.4f+j*.61f,1.4f+i*.68f,12.72f,.41f,.4f,.14f,(i+j)%3==0?Gold:0x40fbd7,0,205);
                }
                for(int n=0;n<5;n++){
                    float a=1.6f+n*2.47f;
                    if(studio){
                        B(s*10.67f,2.34f,a,.06f,2.44f,2.1f,0x93d9ed,0,205);
                        B(s*10.59f,1.13f,a,.33f,.1f,2.2f,Cream,1);
                        B(s*10.61f,2.34f,a,.08f,2.44f,.083f,Iron,1);
                        B(s*10.61f,2.57f,a,.08f,.1f,2.1f,Iron,1);
                    }else {
                        B(s*10.67f,2.34f,a,.06f,2.44f,2.1f,Iron,n%3==0?33:1,34);
                        for(int t=0;t<6;t++)B(s*10.56f,.92f+t*.3f,a,.12f,.09f,2.1f,0x683328,1);
                    }
                }
            }
        }
        void Terrace()
        {
            B(0,3.52f,0,5,.96f,.29f,Iron);
            B(0,3.52f,.18f,2,.84f,.07f,White,49,164);
            for(int i=0;i<18;i++)B(0,-.076f,-.2f-i*.4f,15,.15f,.386f,0xd79c69,4);
            for(int j=-1;j<=1;j+=2){
                Solid(j*5,0,5,.29f);Solid(j*7.42f,-3.6f,.18f,7.2f);
                B(j*7.42f,.93f,-3.6f,.15f,.11f,7.2f,Oak,4);
                for(int k=0;k<6;k++)B(j*7.42f,.48f,-.1f-k*1.4f,.14f,1,.14f,Iron);
            }
            Solid(0,-7.16f,15,.16f);
            B(0,.94f,-7.16f,15,.095f,.12f,Oak,4);
            for(int i=-5;i<=5;i++)B(i*1.48f,.48f,-7.16f,.15f,1,.15f,Iron);
            B(0,-2.16f,-19,76,.1f,38,0x36989d,0,252);
            B(0,6,-34,94,34,.5f,0xffce98,0,253);
            for(int i=0;i<17;i++){
                float x=-32+i*4,z=-32+R(0,2);
                B(x,-1.4f,z,8,R(6,14),4,i%2==0?0x86a8b2:0x98b5bd,0,140,R(-.23f,.23f));
            }
            for(int i=0;i<8;i++){
                float x=R(-24,24),y=R(8,15);
                for(int j=0;j<3;j++)B(x+j*1.6f,y+(j==1?.7f:0),-27,3,1.23f,1.9f,0xffedcd,0,230);
            }
            for(int j=-1;j<=1;j+=2)B(j*33,6,-13,.5f,29,53,0x9edce4,0,253);
            B(0,17,-16,74,.1f,45,0x90dafa,0,253);
            for(int i=0;i<170;i++){
                float x=R(-29,29),z=R(-32,-8);
                B(x,-2.09f+i*.0001f,z,R(.25f,2.15f),.016f,.085f,Math.Abs(x)<3?0xffdb96:0x68c9c4,0,211);
            }
            for(int i=0;i<36;i++){
                float x=R(-32,32),z=R(-30,-18),h=R(2,7);
                if(Math.Abs(x)<3)continue;
                B(x,-1.6f,z,5,R(1,3),5,0x618f83,0,0,R(-1,1));
                B(x,h/2-1.6f,z,.39f,h,.4f,0x6a483d);
                for(int j=0;j<3;j++)B(x,h-2.8f+j,z,2.6f-.59f*j,1.44f,2.6f-.59f*j,j==1?0x358675:0x236459,0,0,j*.57f);
            }
        }
    }
}
