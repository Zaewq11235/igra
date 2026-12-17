using System;
using System.IO;
using System.Text;
using System.Globalization;
using V=System.Numerics.Vector3;

namespace Echo17
{
    public sealed class Buttons
    {
        public float strafe,move,dx,dy,mx,my;
        public bool jump,crouch,fast,e,f,j,esc,click,block,left,right,up,down,back,delete,home,end,enter,tab,submit;
        public string typed="";
    }
    public abstract class Canvas2
    {
        public abstract void Fill(float x,float y,float w,float h,int color,int alpha=255);
        public abstract float Width(string t,int size,int font);
        public abstract void Text(float x,float y,string t,int size,int color,int font=0);
    }
    public partial class Session
    {
        public enum View {Title,Intro,Replace,Explore,Pause,Sheet,Journal,Question,Code,Passed,Escape,Result,Help,Login,Office,Register,Teacher,Gradebook,Party,Wait,Travel,Reader,Costume,Contents,Drill}
        public View screen=View.Title;
        public Campus world=new Campus();
        public V eye=new V(.3f,1.61f,1.05f);
        public float yaw=-.058f,pitch=-.038f;
        public V forward => new V((float)(Math.Sin(yaw)*Math.Cos(pitch)),(float)Math.Sin(pitch),(float)(Math.Cos(yaw)*Math.Cos(pitch)));
        public V right => new V((float)Math.Cos(yaw),0,-(float)Math.Sin(yaw));
        public int stage;
        public bool learned,light=true,audio=true,quit;
        public Action<string> sound;
        public int Visible => stage+(learned?1:0);
        public bool Free => screen==View.Explore;
        public const int Final=Seminar.ExamStart,Total=Seminar.Total,Span=Seminar.Checks;
        public int Lesson=>Seminar.PageAt(stage);
        public int Folder=>Lesson/4;
        public bool IsGate=>stage<Final&&stage%Span==32;
        public bool IsLab=>stage>=Final||stage%Span%2==1;
        public bool NeedPage=>stage<Final&&!IsGate&&!IsLab&&!learned;
        public bool Collect=>NeedPage&&Lesson%4==0;
        public int Open=>stage==Total?7:stage/Span;
        public int Seen=>stage>=Final?96:IsGate?(stage/Span+1)*16:Lesson+(NeedPage?0:1);
        public int level,variant=32,avatar=6;
        public int Destination=>stage<4*Span||stage>=Final?0:stage<5*Span?1:-1;
        public bool LiftRequired=>level!=Destination;
        public V Target=>LiftRequired?world.lifts[level+1]:stage==Total?world.gate[6]:stage>=Final?world.pc[12]:
            IsGate?world.gate[stage/Span]:Collect?world.paper[Folder]:world.pc[Folder/2];
        public int[] mistakes=new int[Total];
        public int Errors { get {int n=0;foreach(int v in mistakes)n+=v;return n;} }
        public int Score=>stage+Errors==0?100:100*stage/(stage+Errors);
        public string Grade=>Exam.Grade(Score);
        public string Mean => (stage+Errors==0)?"—":(3.0+2.0*stage/(stage+Errors)).ToString("F2",inv).Replace('.',',');
        int sector;
        public float clock,elapsed;
        float stride,saveTimer,noticeTime;
        public float sensitivity=1;
        string notice="",feedback="",draft="",path,saveError="",lastWhy="";
        bool hasSave,hint,wrong,finished,guide=true;
        int cursor,rowStart,colStart,book,selected=-1,lastStage;
        View back=View.Explore;
        public Session(string folder)
        {
            root=Path.Combine(folder,"Shift17-Course96");path=Path.Combine(root,"guest.sav");
            hasSave=File.Exists(path)&&Read();
        }
        static readonly CultureInfo inv=CultureInfo.InvariantCulture;
        public void Play(string id){ if(audio)sound?.Invoke(id); }
        public void Notify(string msg){ notice=msg;noticeTime=2.8f; }
        public void Save()
        {
            if(!hasSave||Guest)return;
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                string tmp=path+".tmp";
                File.WriteAllLines(tmp,new[]{"SHIFT17-96",stage.ToString(),learned?"1":"0",string.Join(",",mistakes),
                    elapsed.ToString(inv),eye.X.ToString(inv),eye.Z.ToString(inv),yaw.ToString(inv),pitch.ToString(inv),
                    Convert.ToBase64String(Encoding.UTF8.GetBytes(screen==View.Drill?storedCode:draft)),finished?"1":"0",sensitivity.ToString(inv),audio?"1":"0",level.ToString(),variant.ToString(),avatar.ToString(),voice?"1":"0"});
                if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);
                saveError="";UpdateRecord();
            }
            catch(Exception){saveError="Сохранение недоступно. Проверь права на папку игры.";}
        }
        bool Read()
        {
            try
            {
                var a=File.ReadAllLines(path);
                if(a.Length<17||a[0]!="SHIFT17-96")throw new FormatException();
                stage=int.Parse(a[1]);learned=a[2]=="1";mistakes=Array.ConvertAll(a[3].Split(','),int.Parse);
                if(stage<0||stage>Total||mistakes.Length!=Total||Array.Exists(mistakes,n=>n<0||n>50000))throw new FormatException();
                elapsed=float.Parse(a[4],inv);eye=new V(float.Parse(a[5],inv),1.61f,float.Parse(a[6],inv));
                yaw=float.Parse(a[7],inv);pitch=float.Parse(a[8],inv);
                draft=Encoding.UTF8.GetString(Convert.FromBase64String(a[9]));cursor=draft.Length;
                finished=stage==Total&&a[10]=="1";sensitivity=float.Parse(a[11],inv);audio=a[12]=="1";
                level=int.Parse(a[13]);variant=int.Parse(a[14]);avatar=int.Parse(a[15]);voice=a[16]=="1";eye.Y+=level*14;
                if(level<-1||level>1||variant<0||variant>=360||avatar<0||avatar>=Skins.Length)throw new FormatException();
                if(!(Math.Abs(eye.X)<11&&eye.Z>(level==1?-7.2f:0)&&eye.Z<65&&Math.Abs(yaw)<100000&&Math.Abs(pitch)<1.6f&&elapsed>=0&&sensitivity>0&&sensitivity<3)||draft.Length>2400)throw new FormatException();
                return true;
            }
            catch(Exception){Reset();avatar=6;variant=32;sensitivity=1;saveError="Сохранение повреждено. Можно начать новую смену.";return false;}
        }
        void Reset()
        {
            eye=new V(.3f,1.61f,1.05f);yaw=-.058f;pitch=-.038f;
            level=0;velocity=V.Zero;hop=rise=duck=0;stage=0;elapsed=0;mistakes=new int[Total];learned=false;finished=false;light=true;
            feedback=draft="";cursor=0;hint=false;selected=-1;
        }
        public void Begin()
        {
            Reset();hasSave=true;screen=View.Intro;
            Save();
        }
        public string Objective
        {
            get
            {
                if(LiftRequired)return "Лифт   /   "+FloorName(Destination);
                if(stage==Total)return "Пройди через открытый выход";
                if(stage>=Final)return "Запусти главный терминал";
                if(IsGate)return "Пройди проверку у ворот 0"+(stage/Span+1);
                string room=RoomNo(Folder/2)+"  /  "+Course.rooms[Folder/2];
                return room+(Collect?"  •  Папка "+(Folder+1).ToString("00"):NeedPage?"  •  Урок "+(Lesson+1):"  •  Терминал");
            }
        }
        bool Blocked(float x,float z,float r)
        {
            if(z<(level==1?-7:.3f)||z>(level==0?65:16.84f)||Math.Abs(x)>10.68f)return true;
            foreach(var wall in world.walls) if(wall.Blocks(x,z,r,Open,level))return true;
            return false;
        }
        public bool InReach
        {
            get
            {
                V d=Target-eye;
                float dist=d.Length();
                if(dist>2.42f||V.Dot(d,forward)<dist*.61f)return false;
                for(int j=1;j<=6;j++)
                {
                    var q=eye+d*(j/10f);
                    if(Blocked(q.X,q.Z,0))return false;
                }
                return true;
            }
        }
        public string RoomNo(int id)=>id<8?(101+id).ToString():id<10?(193+id).ToString():"Б0"+(id-9);
        public string FloorName(int id)=>id==1?"Второй этаж":id==0?"Первый этаж":"Подвал";
        float liftTime,hop,rise,duck,walk,phase;
        V velocity;
        public bool voice=true;
        public int replay;
        public int Narration=>!audio||!voice?-1:screen==View.Intro?24:screen==View.Escape?25:
            (screen==View.Sheet||screen==View.Reader)&&stage<Final?Seminar.Tape(Lesson):screen==View.Journal&&Seen>0?Seminar.Tape(book):-1;
        public void Place(int floor)
        {
            level=floor;velocity=V.Zero;hop=rise=duck=0;
            eye=new V(0,1.61f+level*14,level==0?Math.Min(4,stage/Span)*13+1.25f:1.55f);
            yaw=pitch=0;
        }
        public void FocusLost(){ if(Free)screen=View.Pause;Save(); }
        public void Tick(float dt,Buttons b)
        {
            dt=Math.Min(.1f,dt);clock+=dt;noticeTime-=dt;
            Pump(dt);
            if(screen==View.Travel)
            {
                if((liftTime-=dt)<=0){Place(Destination);screen=View.Explore;Play("gate");Save();}
                return;
            }
            if(MenuInput(b))return;
            if(hasSave&&!Guest&&screen!=View.Help&&screen!=View.Title&&screen!=View.Pause&&screen!=View.Replace&&!finished)
            {elapsed+=dt;saveTimer+=dt;if(saveTimer>15){Save();saveTimer=0;}}
            if(screen==View.Drill){
                if(b.esc)EndDrill();else if(b.submit)CheckDrill();else Edit(b);
                return;
            }
            if(screen==View.Contents){
                if(b.esc)screen=View.Journal;
                return;
            }
            if(b.esc)
            {
                if(screen==View.Reader){screen=View.Explore;return;}
                if(Free){screen=View.Pause;Save();}
                else if(screen==View.Help||screen==View.Journal)screen=back;
                else if(screen==View.Replace||screen==View.Result)Home();
                else if(screen!=View.Title&&screen!=View.Escape&&screen!=View.Passed){screen=View.Explore;Save();}
                return;
            }
            if(screen==View.Code){Edit(b);return;}
            if(screen==View.Reader&&b.j){screen=View.Explore;return;}
            if(screen==View.Journal&&b.j){screen=back;return;}
            if(!Free)return;
            if(b.j){if(Guest&&stage<Total)screen=View.Reader;else if(!Hosting)Journal(View.Explore);else Notify("Листы открывает напарник.");return;}
            if(b.f){light=!light;Play("click");}
            yaw+=b.dx*sensitivity;
            pitch=Math.Max(-1.54f,Math.Min(1.39f,pitch+b.dy*sensitivity));
            var delta=right*b.strafe+new V(-right.Z,0,right.X)*b.move;
            if(delta.LengthSquared()>1)delta=V.Normalize(delta);
            float speed=b.crouch?1.66f:b.fast?5.55f:3.32f;
            velocity=V.Lerp(velocity,delta*speed,1-(float)Math.Exp(-dt*18));
            delta=velocity*Math.Min(dt,.062f);
            if(b.jump&&hop==0&&!b.crouch)rise=4.4f;
            rise-=dt*13.8f;hop=Math.Max(0,hop+dt*rise);
            if(hop==0)rise=0;
            duck+=((b.crouch?.45f:0)-duck)*Math.Min(1,dt*11);
            V start=eye;
            for(int i=0;i<3;i++)
            {
                if(!Blocked(eye.X+delta.X/3,eye.Z,.263f))eye.X+=delta.X/3;
                if(!Blocked(eye.X,eye.Z+delta.Z/3,.263f))eye.Z+=delta.Z/3;
            }
            float travel=V.Distance(start,eye);stride+=travel;phase+=travel*3.1f;walk=Math.Min(1,travel/Math.Max(.001f,dt*2));
            if(stride>.0f&&stride>=1.64f){stride-=1.64f;if(hop==0)Play("step");}
            eye.Y=1.61f+14*level+hop-duck+(float)Math.Sin(stride*3.831f)*Math.Min(.027f,travel);
            if(!Guest&&stage==Total&&eye.Z>63.38f)
            {
                screen=View.Result;finished=true;Play("end");Save();if(!Hosting)Report();return;
            }
            if(b.e&&stage!=Total)
            {
                if(InReach)Interact();
                else Notify("Подойди ближе и посмотри на цель.   J   Журнал");
            }
        }
        void Journal(View from)
        {
            back=from;book=Math.Max(0,Seen-1);screen=View.Journal;
        }
        public void Interact()
        {
            feedback="";selected=-1;hint=false;wrong=false;
            if(Guest){
                if(!LiftRequired)screen=View.Reader;
                else Notify("Терминал и лифт у оператора.   J   Читать лист");
                return;
            }
            if(Hosting&&PartySize<2){Notify("Нужен хотя бы один читатель.");return;}
            if(LiftRequired){screen=View.Travel;liftTime=1.75f;Play("gate");return;}
            if(Hosting&&NeedPage){Notify("Напарник должен взять лист и передать его.");return;}
            if(NeedPage){screen=View.Sheet;Play("paper");return;}
            screen=IsLab?View.Code:View.Question;
            cursor=draft.Length;Play("click");
        }
        public void TakePaper()
        {
            bool first=Collect;learned=true;screen=first?View.Explore:View.Question;Play("paper");Save();
            if(first)Notify("Папка в журнале. Перейди к зелёному терминалу.");
        }
        public Page Current => IsGate?Course.gates[stage/Span]:Seminar.Topic(Lesson);
        public void Submit(int choice,string source)
        {
            if(Guest||screen!=View.Question&&screen!=View.Code)return;
            if(Hosting&&PartySize<2){feedback="Ждём читателя.";return;}
            if(IsLab?string.IsNullOrWhiteSpace(source):choice<0){feedback=IsLab?"Сначала введи код.":"Выбери вариант ответа.";return;}
            var page=Current;
            string error=IsLab?(stage>=Final?Exam.Check(24+stage-Final,source,variant):Practice.Check(Lesson,source,variant)):choice==page.answer?null:"Ответ не подходит. "+page.why;
            if(error!=null)
            {
                mistakes[stage]++;wrong=true;feedback=error;selected=-1;Play("fail");Save();return;
            }
            if(stage==Final+1)
            {
                var a=new Ticket(variant).sample;var g=new int[3,3];
                for(int i=0;i<9;i++)g[i/3,i%3]=a[i];
                sector=new Decoder(source,true).Run(g,1);
            }
            lastStage=stage;lastWhy=IsLab?"Решение прошло все проверки.":page.why;
            stage++;draft=feedback="";cursor=rowStart=colStart=0;selected=-1;learned=false;
            screen=stage==Total?View.Escape:View.Passed;
            Play(stage%Span==0||stage==Total?"gate":"pass");Save();
        }
        void Edit(Buttons b)
        {
            if(b.block){Notify("Буфер обмена отключён. Введи код с клавиатуры.");return;}
            if(b.submit){Submit(-1,draft);return;}
            if(b.left)cursor=Math.Max(0,cursor-1);
            if(b.right)cursor=Math.Min(draft.Length,cursor+1);
            int start=cursor==0?0:draft.LastIndexOf('\n',cursor-1)+1;
            int end=draft.IndexOf('\n',cursor);if(end<0)end=draft.Length;
            if(b.home)cursor=start;else if(b.end)cursor=end;
            else if(b.up&&start>0)
            {
                int prev=start<2?0:draft.LastIndexOf('\n',start-2)+1;
                cursor=Math.Min(start-1,prev+cursor-start);
            }
            else if(b.down&&end<draft.Length)
            {
                int next=draft.IndexOf('\n',end+1);cursor=Math.Min(next<0?draft.Length:next,end+1+cursor-start);
            }
            if(b.back&&cursor>0){draft=draft.Remove(--cursor,1);}
            if(b.delete&&cursor<draft.Length)draft=draft.Remove(cursor,1);
            string input=b.enter?"\n":b.tab?"  ":b.typed;
            foreach(char c in input)
            {
                if(draft.Length>=2400){Notify("Достигнут лимит в 2400 знаков.");break;}
                if(c=='\n'||(c>=32&&c<=126)){draft=draft.Insert(cursor,c.ToString());cursor++;}
                else Notify("Для ввода кода включи английскую раскладку.");
            }
        }
        string storedCode,storedFeedback;
        bool storedHint,storedWrong,drillSolved;
        int storedCursor;
        void Drill()
        {
            storedCode=draft;storedCursor=cursor;storedFeedback=feedback;storedHint=hint;storedWrong=wrong;
            draft=feedback="";cursor=rowStart=colStart=0;hint=drillSolved=false;screen=View.Drill;
        }
        void EndDrill()
        {
            draft=storedCode;cursor=storedCursor;feedback=storedFeedback;hint=storedHint;wrong=storedWrong;
            screen=View.Journal;storedCode=null;
        }
        void CheckDrill()
        {
            string result=Practice.Check(book,draft,(variant+1+(int)clock)%360);
            drillSolved=result==null;feedback=result??"Верно! Тренировка не изменяет оценку.";
            Play(drillSolved?"pass":"fail");
        }
        void Report()
        {
            try
            {
                string file=Path.Combine(Path.GetDirectoryName(path),"Result-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".txt");
                var lines=new StringBuilder("СМЕНА 17  /  Основы алгоритмизации и программирования\n");
                lines.AppendLine("Средний балл за попытку "+Mean+" из 5 (верно 5, ошибка 3)");
                lines.AppendLine("Оценка "+Grade+"    Точность "+Score+"%    Верных 200    Ошибок "+Errors+"    Минут "+(int)(elapsed/60));
                for(int i=0;i<Final;i++)
                {
                    string name=Seminar.TopicAt(i)+(i%Span==32?" · ворота":i%Span%2==0?" · теория":" · код");
                    lines.AppendLine((i+1)+". "+name+"    Ошибок "+mistakes[i]);
                }
                lines.AppendLine("199. Лента    Ошибок "+mistakes[Final]);
                lines.AppendLine("200. Матрица    Ошибок "+mistakes[Final+1]);
                lines.AppendLine(group+" / "+user+" / Вариант "+(variant+1));
                File.WriteAllText(file,lines.ToString(),Encoding.UTF8);
            }
            catch(Exception){saveError="Не удалось записать отчёт.";}
        }
    }
}
