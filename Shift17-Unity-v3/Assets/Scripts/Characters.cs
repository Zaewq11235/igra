using System;
using System.IO;
using V=System.Numerics.Vector3;

namespace Echo17
{
    public partial class Session
    {
        public static readonly string[] Skins={"Лис","Пингвин","Карась","Панда","Шмель","Заяц",
            "Тостик","Искра","Бамбук","Кнопка","Пинч","Люмен",
            "Морошка","Клёпка","Патиссон","Риф","Нимб","Дымок"};
        static readonly int[] Coats={0xe95724,0x227985,0x168aac,0x975292,0xffac20,0x52a864,
            0xef614a,0x6451a5,0x14867e,0x179ba9,0x21508e,0x864ba6,
            0x4e8d55,0xef892b,0x28455a,0x6683cf,0x337999,0xb74349};
        readonly Geometry[] heads=new Geometry[6];
        readonly Geometry bodies=new Geometry();
        public void LoadHeads(byte[] bytes)
        {
            using(var r=new BinaryReader(new MemoryStream(bytes)))
            for(int k=0;k<6;k++)
            {
                var g=heads[k]=new Geometry();int count=r.ReadInt32();
                for(int i=0;i<count;i+=3)
                {
                    for(int t=0;t<3;t++)g.verts.Add(new Geometry.Vertex{
                        p=new V(r.ReadSingle(),r.ReadSingle()+1.29f,r.ReadSingle()),
                        rgb=r.ReadByte()*65536+r.ReadByte()*256+r.ReadByte(),glow=75,u=.06f,v=.06f});
                    int j=g.verts.Count-3;
                    V normal=V.Cross(g.verts[j+1].p-g.verts[j].p,g.verts[j+2].p-g.verts[j].p);
                    normal=normal.LengthSquared()<1e-12f?V.UnitY:V.Normalize(normal);
                    for(int t=0;t<3;t++){var a=g.verts[j+t];a.n=normal;g.verts[j+t]=a;}
                    g.verts.Add(g.verts[j+2]);
                }
            }
        }
        public bool Preview=>screen==View.Title||screen==View.Costume;
        public V CameraPos=>Preview?new V(0,1.31f,.92f):
            eye+new V(-right.Z,0,right.X)*Math.Min(.229f,Math.Max(0,(-pitch-.52f)*.265f));
        public V CameraLook=>Preview?V.Normalize(new V(0,-.116f,1)):forward;
        float Swing=>(float)Math.Sin(phase)*walk;
        public Geometry Actors()
        {
            bodies.verts.Clear();
            if(Preview)Actor(new V(1.014f,1.61f,3.43f),3.49f+turn+(float)Math.Sin(clock*.8f)*.26f,avatar,.12f*(float)Math.Sin(clock*2),false);
            else{
                Actor(eye,yaw,avatar,Swing,true);
                if(level==0&&eye.Z<11)Actor(eye,yaw,avatar,Swing,false,true);
                if(net!=null)for(int j=0;j<4;j++)if(j!=myId&&peers[j]!=null)
                {
                    Peer p=peers[j];if(Math.Abs(eye.Y-p.pos.Y)>3||V.Distance(eye,p.pos)<.5f)continue;
                    Actor(p.pos,p.dir,p.skin,p.motion,false);
                    if(level==0&&p.pos.Z<11&&eye.Z<11)Actor(p.pos,p.dir,p.skin,p.motion,false,true);
                }
            }
            return bodies;
        }
        void Actor(V position,float rot,int skin,float swing,bool first,bool mirror=false)
        {
            var g=bodies;int begin=g.verts.Count;
            int coat=Coats[skin],dark=0x203042,boot=0x382934,trim=0xffdf8f;
            float bob=(float)Math.Sin(clock*2)*.012f;
            if(!first)
            {
                if(skin<6){if(heads[skin]!=null)g.verts.AddRange(heads[skin].verts);}
                else Mask(g,skin,bob);
            }
            if(skin>=6)Outfit(g,skin,bob,first,ref dark,ref boot,ref trim);
            g.Box(0,1+bob,0,.446f,.61f,.32f,coat);
            g.Box(0,.697f,0,.43f,.2f,.307f,dark);
            g.Box(0,.811f,.012f,.46f,.065f,.339f,boot);
            g.Box(0,.81f,.19f,.108f,.082f,.025f,trim);
            if(skin<6)g.Box(0,1.08f+bob,.17f,.033f,.416f,.02f,trim);
            if(skin<6)g.Box(.115f,1.099f+bob,.182f,.137f,.14f,.032f,0xfff0cc,7,90);
            if(!first)g.Box(0,1.279f+bob,0,.486f,.105f,.384f,dark);
            if(!first)g.Box(0,1,-.21f,.377f,.53f,.184f,0x484248,1);
            for(int k=-1;k<=1;k+=2)
            {
                float x=.121f*k,z=swing*k*.24f,step=Math.Max(0,z*.52f);
                V knee=new V(x,.39f+step,.065f+z*.55f);
                g.Rod(new V(x,.68f,0),knee,.19f,dark);
                g.Rod(knee,new V(x,.127f+step,z),.177f,dark);
                g.Box(x,.1f+step,.054f+z,.207f,.183f,.36f,boot);
                g.Box(x,.032f+step,.054f+z,.215f,.058f,.367f,trim);
                x=.32f*k;
                float reach=(first?.32f:.16f)-swing*k*.155f;
                V elbow=new V(x*1.27f,.964f+bob,.046f+reach*.17f),palm=new V(x,.79f+bob,reach+.11f);
                g.Rod(new V(x*.84f,1.214f+bob,0),elbow,.179f,coat);
                g.Rod(elbow,palm,.164f,coat);
                g.Box(x,.80f+bob,reach+.092f,.183f,.163f,.103f,dark);
                int hand=skin<6?0xf2bb80:Gloves[skin-6];
                g.Box(x,.77f+bob,reach+.202f,.157f,.174f,.178f,hand);
                g.Box(x*.78f,.803f+bob,reach+.167f,.072f,.095f,.099f,skin<6?0xe89c68:hand);
                for(int i=0;i<3;i++)g.Box(x,.711f+i*.042f+bob,reach+.295f,.133f,.036f,.044f,skin<6?0xf5c18b:hand);
            }
            float ca=(float)Math.Cos(rot),sa=(float)Math.Sin(rot);
            var rightAxis=new V(ca,0,-sa);var dir=new V(sa,0,ca);
            V pivot=position-dir*(first?.125f:.085f)-V.UnitY*1.61f;
            float crouch=Preview?0:Math.Max(0,1.61f+14*level-position.Y);
            for(int j=begin;j<g.verts.Count;j++)
            {
                var a=g.verts[j];V p=a.p;
                a.p=pivot+rightAxis*p.X+dir*p.Z+V.UnitY*(p.Y+crouch*Math.Max(0,1-p.Y/1.26f));
                a.n=rightAxis*a.n.X+dir*a.n.Z+V.UnitY*a.n.Y;
                if(mirror){a.p.Z=.32f-a.p.Z;a.n.Z=-a.n.Z;}
                if(Preview)a.glow=154;
                g.verts[j]=a;
            }
        }
        float turn;
        void Costume()
        {
            Box(49,44,553,629,Ink,248);Box(49,44,6,629,Gold);
            T(90,76,"РАЗДЕВАЛКА   /   "+(avatar+1).ToString("00")+" ИЗ 18",16,Gold,2);
            T(88,111,"Выбор персонажа",35,Salt,1);
            int shelf=avatar/6;
            for(int j=0;j<3;j++)
                if(Button(90+j*160,183,150,j==0?"Звери":j==1?"Аркада":"Сказки",j==shelf,43,17))
                    {avatar=j*6;turn=0;}
            for(int j=0;j<6;j++){
                int x=90+(j%2)*241,y=249+j/2*69,id=avatar/6*6+j;
                if(Button(x,y,229,Skins[id],avatar==id,57,20)){avatar=id;turn=0;}
                Box(x,y,6,57,Coats[id]);
            }
            Para(91,475,469,Stories[avatar],18,Pale);
            if(Button(90,584,470,"Выбрать   /   "+Skins[avatar],true,53,20)){screen=costumeBack;turn=0;Save();}
            if(Button(700,585,75,"<",false,48,21))turn-=.72f;
            if(Button(1100,585,75,">",false,48,21))turn+=.72f;
            Box(785,585,305,48,Ink,215);Mid(937,596,Skins[avatar],20,Salt);
        }
    }
}
