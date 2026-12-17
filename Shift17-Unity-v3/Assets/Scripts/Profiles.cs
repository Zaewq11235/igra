using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace Echo17
{
    public partial class Session
    {
        readonly string root;
        string user="",group="",pin="",tag="",error="",filter="",address="",joinCode="";
        int field,page;
        View costumeBack;
        readonly List<string[]> rows=new List<string[]>();
        string Exchange=>Path.Combine(root,"Exchange");
        string Profile(string key)=>Path.Combine(root,key+".sav");
        static string Hash(string s)
        {
            using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(Encoding.UTF8.GetBytes(s))).Replace("-","").ToLowerInvariant();
        }
        static string Derive(string code,byte[] salt)
        {
            using(var k=new Rfc2898DeriveBytes(code,salt,100000,HashAlgorithmName.SHA256))return Convert.ToBase64String(k.GetBytes(32));
        }
        public string Access(string school,string alias,string pass,bool create,bool teacher=false)
        {
            try
            {
                if(!teacher&&(school.Length<1||alias.Length<2))return "Укажи группу и псевдоним от двух знаков.";
                if(pass.Length<4||pass.Length>10||!Array.TrueForAll(pass.ToCharArray(),char.IsDigit))return "PIN должен содержать от 4 до 10 цифр.";
                string key=teacher?"teacher":Hash((school+"|"+alias).ToUpperInvariant());
                Directory.CreateDirectory(root);
                string auth=Path.Combine(root,key+".pin");
                if(create)
                {
                    if(File.Exists(auth))return "Такая запись уже есть. Используй вход.";
                    var salt=new byte[16];using(var rng=RandomNumberGenerator.Create())rng.GetBytes(salt);
                    using(var file=new StreamWriter(new FileStream(auth,FileMode.CreateNew,FileAccess.Write)))
                        file.WriteLine(Convert.ToBase64String(salt)+"|"+Derive(pass,salt));
                }
                else
                {
                    if(!File.Exists(auth))return "Запись не найдена на этом компьютере.";
                    var a=File.ReadAllText(auth).Trim().Split('|');
                    if(a[1]!=Derive(pass,Convert.FromBase64String(a[0])))return "Неверный PIN.";
                }
                pin="";error="";
                if(teacher){filter="";Table();screen=View.Gradebook;return "";}
                user=alias;group=school;tag=key;path=Profile(tag);
                Reset();variant=(int)(Convert.ToUInt32(key.Substring(0,8),16)%360);
                if(create){
                    Table();var taken=new HashSet<int>();
                    foreach(var row in rows)if(string.Equals(school,row[0],StringComparison.OrdinalIgnoreCase))taken.Add(int.Parse(row[2])-1);
                    for(int i=0;i<360&&taken.Contains(variant);i++)variant=(variant+1)%360;
                }
                hasSave=!create&&File.Exists(path)&&Read();
                if(!hasSave){hasSave=true;Save();}
                screen=View.Office;return "";
            }
            catch(Exception){return "Не удалось открыть кабинет. Проверь доступ к папке сохранений.";}
        }
        void UpdateRecord()
        {
            if(tag==""||net!=null)return;
            Directory.CreateDirectory(Exchange);
            string file=Path.Combine(Exchange,tag+".result");
            File.WriteAllText(file,string.Join("|",group,user,(variant+1).ToString(),stage.ToString(),Errors.ToString(),
                ((int)(elapsed/60)).ToString(),finished?"1":"0"),Encoding.UTF8);
        }
        static bool Symbol(char c)=>char.IsLetterOrDigit(c)||c=='_'||c=='-';
        public int Table()
        {
            rows.Clear();page=0;Directory.CreateDirectory(Exchange);
            foreach(string pathName in Directory.GetFiles(Exchange,"*.result"))
            {
                try{
                    if(new FileInfo(pathName).Length>512)continue;
                    var a=File.ReadAllText(pathName).Trim().Split('|');
                    if(a.Length!=7||a[0].Length>12||a[1].Length>16||a[0].Length==0||a[1].Length==0||
                        !Array.TrueForAll((a[0]+a[1]).ToCharArray(),Symbol)||a[0].IndexOf(filter,StringComparison.OrdinalIgnoreCase)<0)continue;
                    int id=int.Parse(a[2]),n=int.Parse(a[3]),m=int.Parse(a[4]),mins=int.Parse(a[5]);
                    if(id<1||id>360||n<0||n>Total||m<0||m>10000000||mins<0)continue;
                    int pct=m+n==0?100:100*n/(n+m);
                    rows.Add(new[]{a[0],a[1],id.ToString(),n.ToString(),m.ToString(),mins.ToString(),n+m==0?"—":(3+2.0*n/(n+m)).ToString("F2",inv).Replace('.',','),a[6]=="1"&&n==Total?Exam.Grade(pct):"—"});
                }catch(Exception){}
            }
            rows.Sort((a,b)=>string.Compare(a[0]+a[1],b[0]+b[1],StringComparison.OrdinalIgnoreCase));return rows.Count;
        }
        public void Export()
        {
            var csv=new StringBuilder("Группа;Псевдоним;Вариант;Верных;Ошибок;Минут;Средний балл;Оценка\r\n");
            foreach(var r in rows)csv.AppendLine(string.Join(";",Array.ConvertAll(r,v=>v.StartsWith("-")?"'"+v:v)));
            File.WriteAllText(Path.Combine(Exchange,"Group.csv"),csv.ToString(),new UTF8Encoding(true));
        }
        void Home()
        {
            Save();CloseNetwork();error=pin=user=group=tag=filter=joinCode="";field=0;
            int selectedAvatar=avatar;
            path=Profile("guest");Reset();variant=32;
            hasSave=File.Exists(path)&&Read();avatar=selectedAvatar;
            screen=View.Title;
        }
        void LookSelect(View previous){costumeBack=previous;screen=View.Costume;}
        bool MenuInput(Buttons b)
        {
            if(screen==View.Costume){if(b.left)turn-=.45f;if(b.right)turn+=.45f;if(b.esc||b.enter){turn=0;screen=costumeBack;Save();}return true;}
            if(screen==View.Wait){if(b.esc)Home();return true;}
            bool t=screen==View.Teacher,table=screen==View.Gradebook,party=screen==View.Party;
            if(screen==View.Office){if(b.esc)Home();return true;}
            if(!party&&!t&&!table&&screen!=View.Login&&screen!=View.Register)return false;
            if(b.esc){Home();return true;}
            if(b.block){error="Введи данные с клавиатуры.";return true;}
            if(b.tab)field=(field+1)%(t||table?1:party?2:3);
            bool secret=t||!table&&!party&&field==2;
            string line=table?filter:party?field==0?address:joinCode:secret?pin:field==0?group:user;
            if(b.back&&line.Length>0)line=line.Substring(0,line.Length-1);
            foreach(char c in b.typed)
            {
                if(secret||party){if(!char.IsDigit(c)&&!(party&&field==0&&c=='.'))continue;}
                else if(!Symbol(c))continue;
                if(line.Length<(secret?10:party?field==0?15:4:field==1?16:12))line+=c;
            }
            if(table){if(filter!=line){filter=line;Refresh();}}
            else if(party){if(field==0)address=line;else joinCode=line;}
            else if(secret)pin=line;else if(field==0)group=line;else user=line;
            if(b.enter&&!table&&!party)Login();
            return true;
        }
        void Refresh(){try{Table();error="";}catch(Exception){error="Папка ведомости недоступна.";}}
        bool FirstTeacher=>!File.Exists(Path.Combine(root,"teacher.pin"));
        void Login()
        {
            bool t=screen==View.Teacher;
            error=Access(group,user,pin,t?FirstTeacher:screen==View.Register,t);pin="";
        }
        void InputLine(int id,float x,float y,float width,string label,string value)
        {
            T(x,y,label,16,Pale,1);y+=29;
            Box(x,y,width,49,Panel);Box(x,y+47,width,2,field==id?Gold:0x406367);
            T(x+13,y+10,value+(field==id&&clock%1<.6f?"|":""),21,Salt,2);
            if(mouse.click&&Over(x,y,width,49))field=id;
        }
        void Accounts()
        {
            bool teacher=screen==View.Teacher,create=screen==View.Register;
            Header("КАБИНЕТ   /   НА ЭТОМ КОМПЬЮТЕРЕ",teacher?FirstTeacher?"Задать PIN преподавателя":"Ведомость группы":create?"Регистрация ученика":"Вход ученика");
            if(!teacher){
                InputLine(0,102,197,433,"Группа",group);
                InputLine(1,102,296,433,"Псевдоним",user);
            }
            InputLine(teacher?0:2,102,teacher?202:395,433,"PIN   /   от 4 до 10 цифр",new string('•',pin.Length));
            Para(604,215,533,teacher?"Ведомость собирает результаты с этого компьютера. Чтобы добавить другие рабочие места, скопируй файлы .result в папку Exchange и обнови список. При первом входе преподаватель задаёт PIN.":"Используй псевдоним без пробелов. Не указывай фамилию и другие личные данные.\n\nВ кабинете сохраняются выданный вариант, листы, незавершённый код и результаты. Для входа сядь за тот же компьютер.",20);
            if(!teacher&&Button(604,435,454,create?"У меня есть кабинет":"Создать кабинет")){screen=create?View.Login:View.Register;error=pin="";field=0;}
            T(102,521,error,17,Rust);
            if(Button(102,592,241,"Назад"))Home();
            if(Button(844,592,332,teacher&&FirstTeacher?"Задать и войти":create?"Создать":"Войти",true))Login();
        }
        void Dashboard()
        {
            Header("УЧЕНИК    /    "+group+"      •      ВАРИАНТ "+(variant+1),user);
            T(102,201,"Пройдено   "+stage+" / 200",26,Mint,1);
            T(102,259,"Ошибок   "+Errors+"      Средний балл   "+Mean,21);
            for(int i=0;i<6;i++){
                int x=105+i*174,n=Math.Min(Span,Math.Max(0,stage-Span*i));
                T(x,335,Course.zones[i],17,Salt,1);
                Box(x,377,151,9,Panel);Box(x,377,151f*n/Span,9,Mint);T(x,393,n+" / 33",14,Pale,2);
            }
            T(103,434,"Экзамен   "+Math.Max(0,stage-Final)+" / 2     •     "+(finished?"Итог   "+Grade:Objective),19,Gold,1);
            if(Button(103,504,256,"Персонаж"))LookSelect(View.Office);
            if(Button(376,504,300,"Новая смена"))screen=View.Replace;
            if(Button(103,591,256,"Выйти из кабинета"))Home();
            if(Button(855,591,321,finished?"Результат":stage==0&&!learned?"Начать":"Продолжить",true))
                screen=finished?View.Result:stage==0&&!learned?View.Intro:View.Explore;
        }
        void Board()
        {
            Header("ПРЕПОДАВАТЕЛЬ   /   "+rows.Count+" ЗАПИСЕЙ","Общая ведомость");
            InputLine(0,721,68,263,"Фильтр группы",filter);
            int[] x={101,279,527,647,759,887,986,1091};
            string[] title={"Группа","Ученик","Вариант","Верно","Ошибки","Мин.","Сред.","Итог"};
            for(int j=0;j<8;j++)T(x[j],186,title[j],16,Gold,1);
            for(int i=0;i<8&&i+page*8<rows.Count;i++)
            {
                if(i%2==0)Box(90,216+i*39,1100,38,Panel);
                for(int j=0;j<8;j++)T(x[j],223+i*39,rows[i+page*8][j],17,j==7?Mint:Salt,2);
            }
            T(102,546,error==""?"Exchange   /   файлы .result     •     Страница "+(page+1)+" из "+Math.Max(1,(rows.Count+7)/8):error,16,Pale);
            if(Button(101,593,147,"Выйти"))Home();
            if(Button(260,593,62,"<")&&page>0)page--;
            if(Button(332,593,62,">")&&(page+1)*8<rows.Count)page++;
            if(Button(420,593,200,"Обновить"))Refresh();
            if(Button(640,593,247,"Открыть папку"))openFolder?.Invoke(Exchange);
            if(Button(907,593,270,"Экспорт в CSV",true))try{Export();error="Сохранено в Exchange / Group.csv";}catch(Exception){error="Закрой Group.csv и повтори экспорт.";}
        }
        public Action<string> openFolder;
    }
}
