using System;
using System.IO;
using System.Collections.Generic;
using Echo17;
using V=System.Numerics.Vector3;

class UiProbe:Canvas2
{
    public override float Width(string t,int size,int font)=>t.Length*.62f*size;
    public override void Fill(float x,float y,float w,float h,int c,int alpha=255){}
    public override void Text(float x,float y,string t,int size,int color,int font=0){}
}
class Verify
{
    static string code=@"int sum=0;
int count=0;
for(int i=0;i<data.Length;i++){
    int v=data[i];
    if(v>=limit && v<=9){
        sum+=v;
        count++;
    }
}
if(count<2) return 0;
return (sum*10+count)%97+1;";
    static string[] solutions={
        "return limit;","int sum=0;","sum += v;","int count=0;count++;","return data[0];","return data[data.Length-1];",
        "for(int i=0;i<data.Length;i++) count++;","int v=data[i];","v>=limit","v>=limit&&v<=9",
        "if(v>=limit&&v<=9){sum+=v;count++;}","for(int i=0;i<data.Length;i++){int v=data[i];if(v>=limit&&v<=9){sum+=v;count++;}}",
        "if(count<2)return 0;","int pair=sum*10+count;","return pair%97+1;",
        "if(count<2)return 0;return (sum*10+count)%97+1;",
        "int Scale(int x){return x*10;}","int Pack(int s,int n){return s*10+n;}","return Pack(sum,count);",
        "int Key(int s,int n){if(n<2)return 0;return(s*10+n)%97+1;}","return grid[1,0];","return grid[grid.GetLength(0)-1,grid.GetLength(1)-1];",
        "for(int r=0;r<grid.GetLength(0);r++)for(int c=0;c<grid.GetLength(1);c++)sum+=grid[r,c];",
        "for(int r=0;r<grid.GetLength(0);r++)for(int c=0;c<grid.GetLength(1);c++){int v=grid[r,c];if(v>=limit&&v<=9){sum+=v;count++;}}",
        code,""
    };
    static string[] bad={"return 3;","int sum=1;","sum=v;","int count=1;","return data[1];","return data[data.Length];",
        "for(int i=0;i<=data.Length;i++) count++;","int v=data[0];","v>limit","v>=limit||v<9",
        "if(v>=limit&&v<=9){sum+=v;}count++;","for(int i=0;i<data.Length;i++){sum+=data[i];count++;}",
        "if(count<=2)return 0;","int pair=(sum+count)*10;","return pair%97;","return (sum*10+count)%97+1;","return 17;"};
    static int checks=0;
    static void Assert(bool t,string why)
    {
        checks++;if(!t)throw new Exception(why);
    }
    static void Main()
    {
        solutions[25]=solutions[19]+"int sum=0,count=0;"+solutions[23]+"return Key(sum,count);";
        for(int id=0;id<360;id++){
            var p=new Ticket(id);
            string body=solutions[25].Replace("<2)","<"+p.min+")").Replace("%97","%"+p.mod).Replace("<=9","<="+p.cap);
            string tape=code.Replace("<2)","<"+p.min+")").Replace("%97","%"+p.mod).Replace("<=9","<="+p.cap);
            Assert(Exam.Check(24,tape,id)==null&&Exam.Check(25,body,id)==null,"Variant "+id);
            Assert(new Decoder(tape).Run(p.sample,1)==17,"Wrong proof "+id);
        }
        for(int i=0;i<26;i++)
        {
            string e=Exam.Check(i,solutions[i],32);Assert(e==null,"Task "+i+": "+e);
            Assert(Exam.Check(i,i>=16?"return 17;":bad[i],32)!=null,"Invalid answer passed for task "+i);
        }
        foreach(string mutation in new[]{"v>limit","v<=8","v>=limit || v<=9","v>=limit","false","true"})
            Assert(Exam.Check(24,code.Replace("v>=limit && v<=9",mutation),32)!=null,"Filter mutation passed: "+mutation);
        foreach(string failure in new[]{"while(true){int x=data[0];}","while(true){if(false)return data[0];}","return System.IO.File.Delete();",
            "int x=1/0;return x;", "return "+new string('(',120)+"17;",new string('i',4000)})
            Assert(Exam.Check(0,failure)!=null,"Unsafe code passed");
        string other="int i=data.Length,s=0,n=0;while(i>0){--i;if(!(data[i]<limit || data[i]>9)){++n;s=s+data[i];}}if(n>=2){return 1+(10*s+n)%97;}else return 0;";
        Assert(Exam.Check(24,other,32)==null,Exam.Check(24,other,32));
        Assert(Exam.Key(new[]{3,0,4,12,4,-1},3)==17,"Wrong story sector");
        Assert(Exam.Grade(97)=="5+"&&Exam.Grade(96)=="5"&&Exam.Grade(85)=="5"&&Exam.Grade(84)=="4"&&Exam.Grade(70)=="4"&&Exam.Grade(69)=="3"&&Exam.Grade(0)=="3","Wrong grade");
        var folder=Path.Combine(Path.GetTempPath(),"Shift17Tests-"+Guid.NewGuid());
        var sim=new Session(folder);sim.Begin();sim.screen=Session.View.Explore;
        sim.LoadHeads(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"../../../../../Assets/Resources/Heads.bytes")));
        sim.screen=Session.View.Costume;
        void Hit(int x,int y)=>sim.Draw(new UiProbe(),new Buttons{click=true,mx=x,my=y});
        for(int i=0;i<18;i++){
            int seat=i%6;
            Hit(119+160*(i/6),200);Hit(112+241*(seat%2),263+69*(seat/2));
            Assert(sim.avatar==i,"Costume selection "+i);
            var vertices=sim.Actors().verts;
            Assert(vertices.Count>800&&vertices.TrueForAll(a=>float.IsFinite(a.p.Length())&&float.IsFinite(a.n.Length())),"Costume mesh "+i);
            V first=vertices[0].p;Hit(1134,608);
            Assert(V.Distance(sim.Actors().verts[0].p,first)>.01f,"Turn");
        }
        Hit(188,601);Assert(new Session(folder).avatar==17,"Saved dragon");
        sim.screen=Session.View.Explore;
        Console.WriteLine("Static mesh: "+sim.world.shell.verts.Count/2+" triangles. Collision volumes: "+sim.world.walls.Count);
        foreach(var v in sim.world.shell.verts)if(float.IsNaN(v.n.X)||v.u>1||v.v>1)throw new Exception("Invalid vertex");
        for(int i=0;i<96;i++){
            var p=Seminar.Topic(i);
            Assert(p.answer>=0&&p.answer<p.options.Length&&p.options.Length==3&&p.note.Length>0&&p.job.Length>0,"Incomplete lecture");
            if(i%4==0)continue;
            string right=ExtraAnswers.All[Seminar.Index(i)];
            foreach(int id in new[]{0,32,89,222,359}){
                string e=Practice.Check(i,right,id);
                Assert(e==null,"New lab "+(i+1)+" "+e);
            }
            Assert(Practice.Check(i,"return 0;",32)!=null,"Stub passed "+i);
            Assert(Practice.Check(i,"while(true){}return 1;",32)!=null,"Hang "+i);
        }
        for(int s=0;s<200;s++)
        {
            Assert(s==sim.stage,"Invalid stage");
            if(sim.LiftRequired){
                MoveTo(sim);sim.Tick(.02f,new Buttons{e=true});
                Assert(sim.screen==Session.View.Travel,"Lift not triggered");
                for(int j=0;j<20;j++)sim.Tick(.1f,new Buttons());
                Assert(!sim.LiftRequired&&sim.screen==Session.View.Explore,"Wrong floor");
            }
            if(sim.NeedPage)
            {
                MoveTo(sim);sim.Tick(.02f,new Buttons{e=true});
                Assert(sim.screen==Session.View.Sheet&&sim.Narration==Seminar.Tape(sim.Lesson),"Paper missing");sim.TakePaper();Assert(sim.Narration==-1,"Voice not stopped");
                var saved=new Session(folder);Assert(saved.learned&&saved.stage==s&&saved.Seen==sim.Seen,"Lost sheet");
            }
            if(sim.Free){
                MoveTo(sim);
                sim.Tick(.02f,new Buttons{e=true});
            }
            Assert(sim.screen==(sim.IsLab?Session.View.Code:Session.View.Question),"Unexpected view");
            if(sim.IsLab)
            {
                int t=s>=198?s-174:sim.Folder;
                string right=s>=198||sim.Lesson%4==0?solutions[t]:ExtraAnswers.All[Seminar.Index(sim.Lesson)];
                sim.Tick(.01f,new Buttons{block=true,typed="return 42;"});
                sim.Tick(.01f,new Buttons{submit=true});
                Assert(sim.stage==s&&sim.mistakes[s]==0,"Empty or pasted input");
                if(s==198)
                {
                    sim.Submit(-1,"return 17;");Assert(sim.stage==198,"Premature exit");
                    sim.Tick(.01f,new Buttons{typed=code.Substring(0,20)});sim.Save();
                    sim=new Session(folder);sim.screen=Session.View.Explore;sim.Interact();
                    sim.Tick(.01f,new Buttons{typed=code.Substring(20)});
                }
                else sim.Tick(.01f,new Buttons{typed=right});
                sim.Tick(.01f,new Buttons{submit=true});
            }
            else
            {
                if(s==0)
                {
                    sim.Submit((sim.Current.answer+1)%3,"");Assert(sim.mistakes[s]==1&&sim.stage==0,"Wrong guess was accepted");
                }
                sim.Submit(sim.Current.answer,"");
            }
            Assert(sim.stage==s+1,"Did not pass "+s);
            Assert(sim.screen==(s==199?Session.View.Escape:Session.View.Passed),"Unexpected feedback");
            if(s==9){
                sim.screen=Session.View.Explore;
                sim.Tick(.01f,new Buttons{j=true});
                sim.Draw(new UiProbe(),new Buttons{click=true,mx=722,my=621});
                Assert(sim.screen==Session.View.Drill,"Drill blocked");
                int wrongBefore=sim.Errors;
                sim.Tick(.02f,new Buttons{typed="return 42;"});
                sim.Tick(.02f,new Buttons{submit=true});
                Assert(sim.stage==s+1&&sim.Errors==wrongBefore,"Drill changed marks");
                sim.Tick(.01f,new Buttons{esc=true});
                sim.Draw(new UiProbe(),new Buttons{click=true,mx=552,my=621});
                Assert(sim.screen==Session.View.Contents,"No index");
                sim.Draw(new UiProbe(),new Buttons{click=true,mx=136,my=255});
                Assert(sim.screen==Session.View.Journal&&sim.Narration==0,"Journal tape missing");
            }
            if(s==197)
            {
                sim.Draw(new UiProbe(),new Buttons{click=true,mx=939,my=602});
                Assert(sim.screen==Session.View.Explore,"Final must require physical access to PC");
            }
            sim.screen=Session.View.Explore;
            Assert(sim.Open==(s+1==200?7:(s+1)/33),"Door state");
            Assert(new Session(folder).stage==s+1,"Persistence");
        }
        MoveTo(sim,true);
        Assert(sim.screen==Session.View.Result,"No end");
        Assert(sim.Seen==96&&sim.Errors==2&&sim.Grade=="5+"&&sim.Score==99&&sim.Mean=="4,98","Grade calculation");
        Assert(Directory.GetFiles(folder,"Result-*.txt",SearchOption.AllDirectories).Length==1,"Report missing");
        Assert(sim.Access("ИС1","Лис","12345",true)=="","Create profile");
        sim.Begin();sim.stage=4;sim.Save();
        int id0=sim.variant;
        Assert(sim.Access("ИС1","Лис","9999",false)!="","PIN");
        Assert(sim.Access("ИС1","Лис","12345",false)==""&&sim.stage==4&&sim.variant==id0,"Profile load");
        Assert(sim.Access("ИС1","Лиса","22345",true)==""&&sim.variant!=id0&&sim.Table()==2,"Group");
        sim.Export();Assert(File.Exists(Path.Combine(folder,"Shift17-Course96","Exchange","Group.csv")),"CSV");
        Network(folder);
        Console.WriteLine("PASS: "+checks+" checks, 96 lessons, 200 graded steps and exit. Two errors in the full campaign = 99%, grade 5+.");
    }
    static void Network(string dir)
    {
        Session New()=>new Session(Path.Combine(dir,Guid.NewGuid().ToString()));
        var host=New();host.Connect();
        Assert(host.Hosting,"Host failed");var guests=new[]{New(),New(),New(),New()};
        void Frame(){host.Tick(.06f,new Buttons());foreach(var g in guests)g.Tick(.06f,new Buttons());}
        for(int k=0;k<4;k++){
            guests[k].avatar=17-k;guests[k].Connect("127.0.0.1",host.RoomCode);
            for(int i=0;i<20;i++)Frame();
        }
        Assert(host.PartySize==4&&!guests[3].Guest,"Limit");
        host.Launch();host.screen=Session.View.Explore;
        Frame();Frame();var reader=guests[0];
        Assert(reader.PartySize==4&&reader.Free,"Guest start");MoveTo(reader,false,Frame);
        reader.Tick(.02f,new Buttons{e=true});
        Assert(reader.screen==Session.View.Reader&&reader.Narration==0,"Reader UI");
        reader.Draw(new UiProbe(),new Buttons{click=true,mx=801,my=620});
        for(int i=0;i<20;i++)Frame();
        Assert(host.learned&&guests[2].learned,"Hand off");
        host.Interact();host.Submit(host.Current.answer,"");
        for(int i=0;i<20;i++)Frame();Assert(guests[1].stage==1,"Host sync");
        host.Draw(new UiProbe(),new Buttons{click=true,mx=939,my=602});
        host.Submit(-1,solutions[0]);
        for(int i=0;i<10;i++)Frame();
        Assert(reader.stage==2&&reader.NeedPage&&!reader.Collect,"Next lecture sync");
        reader.Tick(.02f,new Buttons{j=true});
        Assert(reader.screen==Session.View.Reader&&reader.Narration<0,"Text-only lecture");
        reader.Draw(new UiProbe(),new Buttons{click=true,mx=801,my=620});
        for(int i=0;i<12;i++)Frame();
        Assert(host.learned&&guests[1].learned,"New lecture handoff");
        host.stage=132;host.Place(1);for(int i=0;i<20;i++)Frame();
        Assert(guests[0].level==1&&guests[1].stage==132,"Floor sync");
        host.stage=198;host.Place(0);for(int i=0;i<6;i++)Frame();
        reader.Tick(.06f,new Buttons{j=true});reader.Draw(new UiProbe(),new Buttons());
        Assert(reader.screen==Session.View.Reader&&reader.Narration<0,"Exam reader");
        foreach(var g in guests)g.CloseNetwork();host.CloseNetwork();
        Console.WriteLine("LAN loopback: 4 players, full rejection, paper and lift OK");
    }
    // Flood-fill on the walkable surface and actually traverse the path via game controls.
    static void MoveTo(Session s,bool exit=false,Action sync=null)
    {
        var prev=new Dictionary<(int x,int z),(int x,int z)>();var q=new Queue<(int x,int z)>();
        var start=((int)Math.Round(s.eye.X*5),(int)Math.Round(s.eye.Z*5));q.Enqueue(start);prev[start]=start;
        var origin=s.eye;var finish=start;bool ok=false;
        while(q.Count>0)
        {
            var a=q.Dequeue();
            s.eye=new V(a.x/5f,1.61f+14*s.level,a.z/5f);Aim(s);
            if(exit?s.eye.Z>63.5f:s.InReach){finish=a;ok=true;break;}
            foreach(var b in new[]{(a.x+1,a.z),(a.x-1,a.z),(a.x,a.z+1),(a.x,a.z-1)})
            {
                if(prev.ContainsKey(b))continue;
                float x=b.Item1/5f,z=b.Item2/5f;
                if(z<=.4f||z>64.6f||Math.Abs(x)>10.4f||s.world.walls.Exists(w=>w.Blocks(x,z,.29f,s.Open,s.level)))continue;
                prev[b]=a;q.Enqueue(b);
            }
        }
        Assert(ok,"Unreachable "+s.Objective);
        var path=new Stack<(int x,int z)>();
        while(finish!=start){path.Push(finish);finish=prev[finish];}
        s.eye=origin;
        while(path.Count>0&&s.screen==Session.View.Explore)
        {
            sync?.Invoke();var p=path.Pop();var d=new V(p.x/5f-s.eye.X,0,p.z/5f-s.eye.Z);
            s.yaw=(float)Math.Atan2(d.X,d.Z);
            for(int i=0;i<16;i++){
                d=new V(p.x/5f-s.eye.X,0,p.z/5f-s.eye.Z);
                if(d.Length()<.0002f)break;
                s.yaw=(float)Math.Atan2(d.X,d.Z);
                s.Tick(.06f,new Buttons{move=d.Length()/(.06f*5.55f),fast=true});
            }
            for(int i=0;i<6;i++)s.Tick(.06f,new Buttons());
            if(exit&&s.screen==Session.View.Result)break;
            Assert(Math.Abs(s.eye.Z-p.z/5f)<.002f&&Math.Abs(s.eye.X-p.x/5f)<.002f,"Path blocked at "+s.eye);
        }
        Aim(s);Assert(exit||s.InReach,"Out of range "+s.stage);
    }
    static void Aim(Session s)
    {
        var d=V.Normalize(s.Target-s.eye);s.yaw=(float)Math.Atan2(d.X,d.Z);s.pitch=(float)Math.Asin(d.Y);
    }
}
