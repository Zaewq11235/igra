using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Collections.Generic;
using V=System.Numerics.Vector3;

namespace Echo17
{
    // Private LAN only. A fixed-size snapshot is repeated, including pending handoffs.
    // No student credentials, names, source text or files are exchanged.
    public partial class Session
    {
        class Peer
        {
            public IPEndPoint end;
            public V pos;
            public float dir,last,motion;
            public int skin;
        }
        const int Port=42117,Magic=0x17964143;
        UdpClient net;
        readonly Peer[] peers=new Peer[4];
        IPEndPoint remote;
        int roomCode,myId,hand=-1;
        float lastRx,nextTx;
        bool started;
        string hostIPs;
        public bool Guest=>net!=null&&remote!=null;
        public bool Hosting=>net!=null&&remote==null;
        public int PartySize=>Array.FindAll(peers,x=>x!=null).Length;
        public int RoomCode=>roomCode;
        public void CloseNetwork()
        {
            net?.Close();net=null;remote=null;Array.Clear(peers,0,4);myId=0;started=false;hand=-1;
        }
        static bool Lan(IPAddress ip)
        {
            var a=ip.GetAddressBytes();
            return a.Length==4&&(a[0]==10||a[0]==127||a[0]==192&&a[1]==168||a[0]==172&&a[1]>=16&&a[1]<=31||a[0]==169&&a[1]==254);
        }
        public void Connect(string ip="",int code=0)
        {
            try
            {
                if(ip!="")
                {
                    if(!IPAddress.TryParse(ip,out var dest)||!Lan(dest)||code<1000||code>9999){error="Укажи локальный IPv4 и код комнаты из четырёх цифр.";return;}
                    net=new UdpClient(0);remote=new IPEndPoint(dest,Port);roomCode=code;myId=-1;
                }
                else
                {
                    net=new UdpClient(Port);roomCode=new Random().Next(1000,10000);
                    hostIPs="";foreach(var a in Dns.GetHostAddresses(Dns.GetHostName()))
                        if(Lan(a)&&!IPAddress.IsLoopback(a))hostIPs+=a+"    ";
                    if(hostIPs=="")hostIPs="IPv4 компьютера из ipconfig";
                    peers[0]=new Peer();
                }
                OpenTeamSlot();
                lastRx=clock;nextTx=0;error="";screen=View.Wait;
            }
            catch(Exception){CloseNetwork();error="Не удалось открыть UDP 42117. Проверь сеть и занятость порта.";}
        }
        void OpenTeamSlot()
        {
            tag="";hasSave=false;path=Profile("team");Reset();variant=32;
            if(Hosting){
                int skin=avatar;hasSave=File.Exists(path)&&Read();avatar=skin;
                if(finished)Reset();
                hasSave=true;
            }
        }
        public void Launch()
        {
            if(!Hosting||PartySize<2)return;
            started=true;screen=stage==0&&!learned?View.Intro:View.Explore;Save();
        }
        void WritePose(BinaryWriter w,Peer p)
        {
            w.Write(p!=null);
            if(p==null)return;
            w.Write(p.pos.X);w.Write(p.pos.Y);w.Write(p.pos.Z);
            w.Write(p.dir);w.Write((byte)p.skin);w.Write(p.motion);
        }
        Peer ReadPose(BinaryReader r)
        {
            if(!r.ReadBoolean())return null;
            var p=new Peer{pos=new V(r.ReadSingle(),r.ReadSingle(),r.ReadSingle()),dir=r.ReadSingle(),skin=r.ReadByte(),motion=r.ReadSingle(),last=clock};
            if(!(p.pos.Length()<90&&Math.Abs(p.dir)<100000&&p.skin<Skins.Length&&Math.Abs(p.motion)<2))throw new IOException();
            return p;
        }
        Peer Me()=>new Peer{pos=eye,dir=yaw,skin=avatar,motion=Swing,last=clock};
        void Send(IPEndPoint dest,int id)
        {
            using(var buf=new MemoryStream())using(var w=new BinaryWriter(buf)){
                w.Write(Magic);w.Write(roomCode);
                if(Hosting){
                    w.Write((byte)id);
                    if(id<4){
                        w.Write(started);w.Write((byte)stage);w.Write(learned);w.Write((byte)(level+1));w.Write(finished);w.Write(elapsed);w.Write((short)variant);
                        foreach(var p in peers)WritePose(w,p);
                        foreach(int v in mistakes)w.Write((ushort)Math.Min(50000,v));
                    }
                }
                else{WritePose(w,Me());w.Write((short)hand);}
                var a=buf.ToArray();net.Send(a,a.Length,dest);
            }
        }
        void ReadPacket(byte[] a,IPEndPoint from)
        {
            if(a.Length>600||!Lan(from.Address)||Guest&&!from.Equals(remote))return;
            using(var r=new BinaryReader(new MemoryStream(a))){
                if(r.ReadInt32()!=Magic||r.ReadInt32()!=roomCode)return;
                if(Hosting)
                {
                    var p=ReadPose(r);int sent=r.ReadInt16();if(p==null)return;
                    int i=Array.FindIndex(peers,1,q=>q!=null&&from.Equals(q.end));
                    if(i<0)i=Array.FindIndex(peers,1,q=>q==null);
                    if(i<0){Send(from,4);return;}
                    p.end=from;peers[i]=p;
                    if(started&&sent==stage&&NeedPage&&!LiftRequired&&(!Collect||V.Distance(p.pos,Target)<2.57f))
                    {
                        learned=true;Save();Play("paper");Notify("Читатель открыл лекцию. Нажми E у терминала.");
                    }
                }
                else
                {
                    int id=r.ReadByte();if(id==4){Home();screen=View.Party;error="Комната заполнена. Максимум четыре игрока.";return;}
                    bool live=r.ReadBoolean();int s=r.ReadByte();bool read=r.ReadBoolean();int floor=r.ReadByte()-1;
                    bool done=r.ReadBoolean();float time=r.ReadSingle();int v=r.ReadInt16();
                    if(id<1||id>3||floor>1||s>Total||v<0||v>=360||!(time>=0&&time<1e8))return;
                    var batch=new Peer[4];for(int j=0;j<4;j++)batch[j]=ReadPose(r);
                    var marks=new int[Total];for(int j=0;j<Total;j++)marks[j]=r.ReadUInt16();
                    if(batch[id]==null||batch[0]==null||started&&s<stage)return;
                    lastRx=clock;myId=id;elapsed=time;variant=v;batch.CopyTo(peers,0);mistakes=marks;
                    if(s!=stage||read)hand=-1;
                    if(s!=stage&&screen==View.Reader)screen=View.Explore;
                    stage=s;learned=read;
                    if(live&&(!started||floor!=level)){Place(floor);eye.X=(id-2)*.82f;screen=View.Explore;started=true;Play("gate");}
                    if(done&&s==Total){finished=true;screen=View.Result;}
                }
            }
        }
        void Pump(float dt)
        {
            if(net==null)return;
            try
            {
                for(int n=0;n<16&&net!=null&&net.Available>0;n++)
                {
                    IPEndPoint src=null;var packet=net.Receive(ref src);
                    try{ReadPacket(packet,src);}catch(IOException){}
                }
                if(net==null)return;
                if(Guest&&clock-lastRx>9){Home();screen=View.Party;error="Нет связи. Проверь адрес, код и доступ UDP 42117.";return;}
                if(clock<nextTx)return;
                nextTx=clock+.05f;
                if(Hosting){
                    peers[0]=Me();
                    for(int i=1;i<4;i++)if(peers[i]!=null){
                        if(clock-peers[i].last>5)peers[i]=null;
                        else Send(peers[i].end,i);
                    }
                }else Send(remote,0);
            }catch(SocketException){}
        }
        void Lobby()
        {
            Header("СОВМЕСТНАЯ СМЕНА    /    ЛОКАЛЬНАЯ СЕТЬ    •    2–4","Оператор и читатели");
            if(screen==View.Wait)
            {
                T(102,211,Hosting?"Код комнаты   "+roomCode:"Подключение   /   "+address,29,Gold,1);
                Para(102,270,1000,Hosting?"IPv4     "+hostIPs:"Дождись запуска у оператора. Разговаривайте в классе или по отдельной голосовой связи.",20);
                T(102,365,"Участников   "+PartySize+" / 4",24,Mint,1);
                for(int i=0;i<4;i++)if(peers[i]!=null)T(102+i*260,431,(i==0?"Оператор":"Читатель "+i)+"  /  "+Skins[peers[i].skin],16);
                if(Hosting&&PartySize>1&&Button(825,589,351,"Начать   /   "+stage+" из 200",true))Launch();
            }
            else
            {
                Para(102,199,474,"Оператор создаёт комнату, работает за терминалами и управляет лифтом. Читатели ищут листы, объясняют материал и передают их оператору. Общайтесь вслух. Продолжение хранится у оператора отдельно от личной оценки.",19);
                InputLine(0,653,196,483,"Локальный IPv4 оператора",address);
                InputLine(1,653,300,483,"Код комнаты",joinCode);
                if(Button(102,435,458,"Создать комнату",true))Connect();
                if(Button(652,435,485,"Стать читателем")){
                    if(address!=""&&int.TryParse(joinCode,out int value))Connect(address,value);else error="Введи адрес и код.";
                }
                T(102,528,error,18,Rust);
            }
            if(Button(102,589,253,"В меню"))Home();
        }
    }
}
