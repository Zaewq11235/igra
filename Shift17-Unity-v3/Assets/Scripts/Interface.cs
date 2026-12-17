using System;
using V=System.Numerics.Vector3;

namespace Echo17
{
    public partial class Session
    {
        const int Ink=0x0b191f,Panel=0x142830,Salt=0xf5ebd7,Pale=0xb6cbca,Gold=0xffbc51,Mint=0x78edc0,Rust=0xff8058,Clay=0x953c24;
        Canvas2 ui;Buttons mouse;
        void Box(float x,float y,float w,float h,int c,int alpha=255)=>ui.Fill(x,y,w,h,c,alpha);
        void T(float x,float y,string s,int size=20,int c=Salt,int f=0)=>ui.Text(x,y,s,size,c,f);
        float W(string s,int size,int f=0)=>ui.Width(s,size,f);
        void Mid(float x,float y,string s,int size,int c,int f=1)=>T(x-W(s,size,f)/2,y,s,size,c,f);
        bool Over(float x,float y,float w,float h)=>mouse.mx>=x&&mouse.mx<x+w&&mouse.my>=y&&mouse.my<y+h;
        bool Button(float x,float y,float w,string s,bool active=false,float h=48,int size=18)
        {
            bool over=Over(x,y,w,h);
            Box(x,y,w,h,active?(over?Salt:Gold):(over?0x395159:0x233b42));
            Mid(x+w/2,y+(h-size*1.22f)/2,s,size,active?Ink:Salt);
            if(over&&mouse.click){mouse.click=false;Play("click");return true;}return false;
        }
        float Para(float x,float y,float w,string s,int size=19,int c=Salt,int font=0,float leading=1.36f)
        {
            foreach(var p in s.Split('\n'))
            {
                string line="";
                foreach(var word in p.Split(' '))
                {
                    if(line!=""&&W(line+" "+word,size,font)>w){T(x,y,line,size,c,font);y+=size*leading;line="";}
                    line+=(line.Length==0?"":" ")+word;
                }
                T(x,y,line,size,c,font);y+=size*leading;
            }
            return y;
        }
        void Header(string section,string title)
        {
            Box(58,38,1164,644,Ink,248);Box(58,38,6,644,Gold);
            T(101,68,section,16,Gold,2);T(99,101,title,37,Salt,1);
            T(1050,70,"СМЕНА / 17",17,Pale,2);
            Box(100,164,1080,1,0x344951);
        }
        public void Draw(Canvas2 canvas,Buttons input)
        {
            ui=canvas;mouse=input;
            if(Free)Hud();
            else
            {
                Box(0,0,1280,720,0x051216,Preview?22:149);
                switch(screen)
                {
                    case View.Title:Title();break;
                    case View.Costume:Costume();break;
                    case View.Login:case View.Teacher:case View.Register:Accounts();break;
                    case View.Office:Dashboard();break;
                    case View.Gradebook:Board();break;
                    case View.Party:case View.Wait:Lobby();break;
                    case View.Travel:
                        Box(0,0,1280,720,Ink);
                        Mid(640,245,"Л И Ф Т    /    1 7",23,Gold,2);Mid(640,302,FloorName(Destination),46,Salt);
                        Box(440,426,400,5,Panel);Box(440,426,400*(1-liftTime/1.75f),5,Mint);break;
                    case View.Replace:
                        Header("НОВАЯ СМЕНА","Начать заново?");
                        Para(102,220,770,"Текущий прогресс и черновик будут заменены. Итоговые отчёты прошлых прохождений останутся на компьютере.",25);
                        if(Button(102,561,262,"Отмена"))screen=tag==""?View.Title:View.Office;
                        if(Button(888,561,282,"Начать заново",true))Begin();
                        break;
                    case View.Intro:
                        Header("00  /  ВХОДЯЩАЯ ЗАПИСЬ     •     18:47","Кто остался в корпусе?");
                        Para(102,202,1020,Course.Intro,23);
                        Para(102,350,990,Hosting?"Ты оператор. Напарники ищут листы и объясняют материал. Ты отвечаешь и пишешь код.":"Лаборантка Вера оставила по две папки в каждой аудитории. В каждой четыре лекции. За спиной у входа висит зеркало.",19,Mint);
                        Box(101,437,1076,96,Panel);
                        Para(123,452,1026,"Приготовь тетрадь и ручку. Переписывай примеры, заполняй таблицы и сохраняй свои решения на бумаге. В финале нужно набрать две программы с нуля. Буфер обмена отключён.",19,Gold);
                        T(102,598,"WASD   Ходьба      Мышь   Обзор      E   Действие      J   Журнал",18,Pale,1);
                        if(Button(903,584,275,"Войти в корпус",true))screen=View.Explore;
                        break;
                    case View.Pause:Pause();break;
                    case View.Reader:case View.Sheet:case View.Journal:Sheet();break;
                    case View.Question:Quiz();break;
                    case View.Contents:Contents();break;
                    case View.Code:case View.Drill:Lab();break;
                    case View.Passed:Passed();break;
                    case View.Help:Help();break;
                    case View.Escape:
                        Header("07  /  ПУСК     •     ПРОВЕРКИ ЗАВЕРШЕНЫ","Воспроизведение ленты № 17");
                        T(103,201,"[ "+string.Join(", ",new Ticket(variant).sample)+" ]   limit = 1",25,Mint,2);
                        T(100,250,"СЕКТОР   "+sector,61,Gold,1);
                        Para(102,352,977,Course.Outro,24);
                        Para(102,479,970,"Семнадцатая запись оказалась кодом исправной системы. В конце зала открывается дверь. Впервые за двадцать лет в корпус проникает свет.",20,Pale);
                        if(Button(869,588,304,"Идти к выходу",true))screen=View.Explore;
                        break;
                    case View.Result:Results();break;
                }
            }
            if(noticeTime>0&&(Free||screen==View.Code||screen==View.Drill))Toast(notice,Mint);
            if(saveError!="")Toast(saveError,Rust);
        }
        void Toast(string s,int color)
        {
            float w=W(s,17,1)+48;
            Box(640-w*.5f,669,w,40,Ink,247);Mid(640,678,s,17,color);
        }
        void Title()
        {
            for(int i=0;i<80;i++)Box(i*10,0,10.05f,720,0x051317,(int)(243-220*(float)Math.Pow(i/80f,2)));
            for(int i=0;i<3;i++)Box(74+i*13,79,8,28,i==1?Salt:Gold);
            T(134,82,"ИНСТИТУТ СВЯЗИ   /   КОРПУС 04",17,Salt,2);
            T(66,148,"СМЕНА",104,Salt,1);
            T(66+W("СМЕНА",104,1)+14,148,"17",104,Gold,1);
            T(78,297,"Основы алгоритмизации",27,Salt,1);
            T(78,333,"и программирования",27,Salt,1);
            T(79,396,"УЧЕБНЫЙ КВЕСТ      /      C#     •     3D",16,Mint,2);
            if(Button(78,439,229,"Кабинет ученика",true,50,19))screen=View.Login;
            if(Button(317,439,222,"Ведомость"))screen=View.Teacher;
            if(Button(78,499,229,hasSave?finished?"Итог гостя":"Гость   /   "+stage+" из 200":"Быстрая игра"))
            {if(hasSave)screen=finished?View.Result:View.Explore;else Begin();}
            if(Button(317,499,222,"Кооператив   /   LAN"))screen=View.Party;
            if(Button(78,559,229,"Персонаж"))LookSelect(View.Title);
            if(Button(317,559,222,"Как играть")){back=View.Title;screen=View.Help;}
            if(hasSave&&Button(78,619,229,"Новый гость"))screen=View.Replace;
            if(Button(317,619,222,"Выход"))quit=true;
            T(812,661,"96 ЛЕКЦИЙ   /   200 ЗАДАНИЙ   /   1 ВЫХОД",15,Salt,2);
        }
        void Hud()
        {
            if(net!=null){
                Box(30,127,418,45,Ink,207);
                T(51,139,(Hosting?"Оператор":"Читатель   /   J  Лист")+"    "+PartySize+"/4    Код "+roomCode,16,Mint,1);
            }
            Box(30,26,417,94,Ink,220);Box(30,26,4,94,Gold);
            T(52,41,FloorName(level).ToUpperInvariant()+"   /   "+(stage>=Final?"ГЛАВНЫЙ ЗАЛ":Course.zones[stage/Span].ToUpperInvariant()),15,Gold,2);
            T(51,72,Objective,W(Objective,18,1)>382?16:18,Salt,1);
            Box(1008,26,242,73,Ink,213);T(1027,40,"ЛЕКЦИИ  "+Seen.ToString("00")+" / 96",16,Salt,2);
            for(int j=0;j<6;j++){
                Box(1028+35*j,75,31,5,0x455657);
                Box(1028+35*j,75,31*Math.Max(0,Math.Min(16,Seen-j*16))/16f,5,Mint);
            }
            float dist=V.Distance(Target,eye);
            bool near=InReach;
            if(guide)
            {
                var t=Target;
                if(level==1&&eye.Z<0)t=new V(0,15.6f,.2f);
                else
                if(Math.Abs(eye.X)>2.43f&&(Math.Sign(eye.X)!=Math.Sign(t.X)||Math.Abs(t.X)<2.4f||(int)(eye.Z/13)!=(int)(t.Z/13))&&eye.Z<52)
                    t=new V(1.05f*Math.Sign(eye.X),1.6f+level*14,6.5f+(int)(eye.Z/13)*13);
                else if(Math.Abs(eye.X)<2.43f&&Math.Abs(t.X)>2.6f&&Math.Abs(eye.Z-((int)(t.Z/13)*13+6.5f))>1.3f)
                    t=new V(1.45f*Math.Sign(t.X),1.6f+level*14,(int)(t.Z/13)*13+6.5f);
                V d=t-eye;
                float side=V.Dot(d,right),front=V.Dot(d,forward);
                float hor=640+Math.Max(-555f,Math.Min(555f,side*512/Math.Max(.25f,front)));
                float vert=360-Math.Max(-172f,Math.Min(176f,V.Dot(d,V.Cross(forward,right))*512/Math.Max(.25f,front)));
                if(front<=0)hor=side<0?85:1195;
                if(!near&&dist>1.22f)
                {
                    Box(hor-34,vert-28,68,29,Ink,213);Mid(hor,vert-24,(front<0?(side<0?"< ":"> "):"")+(int)Math.Ceiling(dist)+" м",15,Gold);
                    for(int i=-5;i<=5;i++)Box(hor-6+Math.Abs(i),vert+11+i,12-2*Math.Abs(i),1,Gold);
                }
            }
            Box(637,357,6,6,Ink);Box(638,358,4,4,near?Gold:Salt);
            if(near&&stage<Total&&!(Guest&&LiftRequired))
            {
                string msg=Guest?"Читать условие":Hosting&&NeedPage?"Ждём читателя":LiftRequired?"Вызвать лифт":Collect?"Взять папку":NeedPage?"Читать лекцию":IsGate?"Проверка у ворот":"Сесть за терминал";
                Box(483,531,314,58,Ink,236);Box(495,542,36,36,Gold);Mid(513,546,"E",21,Ink);
                T(549,546,msg,20,Salt,1);
            }
            Box(30,631,guide&&Collect&&!LiftRequired?595:491,55,Ink,195);
            if(guide&&Collect&&!LiftRequired)T(49,648,"Ищи "+Course.spots[Folder]+"     •     E   Взять     J   Журнал",17,Salt,1);
            else T(49,648,"E   Действие     J   Журнал     F   Фонарь     Esc   Пауза",16,Salt,1);
        }
        void Pause()
        {
            Header("СМЕНА  /  АВТОСОХРАНЕНИЕ","Пауза");
            T(102,195,"Чувствительность мыши",20);
            if(Button(437,183,56,"−"))sensitivity=Math.Max(.4f,sensitivity-.2f);
            Mid(548,194,sensitivity.ToString("0.0"),19,Mint);
            if(Button(600,183,56,"+"))sensitivity=Math.Min(2.6f,sensitivity+.2f);
            if(Button(102,251,554,"Звуки     /     "+(audio?"вкл":"выкл")))audio=!audio;
            if(Button(102,315,554,"Навигация и подсказки поиска     /     "+(guide?"вкл":"выкл")))guide=!guide;
            if(Button(102,379,554,"Управление и правила")){back=View.Pause;screen=View.Help;}
            if(Button(102,443,554,"Вернуться в коридор текущего сектора"))
            {Place(level);screen=View.Explore;}
            T(772,200,"Зачтено     "+stage+" / 200",24,Mint,1);
            T(772,252,"Ошибок     "+Errors,24,Salt,1);
            T(772,303,"Точность   "+Score+"%",24,Salt,1);
            T(772,410,"Средний балл   "+Mean,22,Pale,1);
            T(772,355,"Время       "+(int)(elapsed/60)+" мин",24,Salt,1);
            if(Button(102,507,554,"Озвучка записей    /    "+(voice?"вкл":"выкл")))voice=!voice;
            if(Button(102,584,300,Guest?"Отключиться":"Сохранить и в меню"))Home();
            if(tag!=""&&Button(428,584,270,"В кабинет")){Save();screen=View.Office;}
            if(Button(877,584,300,"Продолжить",true)){Save();screen=View.Explore;}
        }
        void Help()
        {
            Header("СПРАВКА  /  ДЕЙСТВИЯ","Как пройти смену");
            Para(102,193,492,"WASD — шаг, Shift — бег, мышь — обзор. Пробел — прыжок, C — присесть. F включает фонарь. Наведи взгляд на папку, пульт или ворота и нажми E. В каждой папке четыре лекции.\n\nJ открывает журнал с оглавлением. В одиночной игре здесь можно повторить задачу без оценки. Esc закрывает окно или открывает паузу. Прогресс и код сохраняются автоматически.",19);
            Para(671,193,493,"Сначала запиши пример в тетрадь. У терминала выбери ответ, затем напиши код. Используй латинскую раскладку, стрелки, Enter и Tab. Отправка кнопкой или Ctrl + Enter. Вставка и копирование отключены.\n\nТочность — доля верных отправок. Оценка 5+ от 97%, 5 от 85%, 4 от 70%, иначе 3. Исправлять ошибки можно без ограничений.",19);
            if(Button(102,589,240,"Назад",true))screen=back;
        }
        void Sheet()
        {
            bool journal=screen==View.Journal;int index=journal?book:Lesson;
            if(screen==View.Reader&&stage>=Final)
            {
                Header("ЧИТАТЕЛЬ  /  БИЛЕТ "+(variant+1),stage==Final?"Основной канал":"Резервная матрица");
                Para(102,202,1040,new Ticket(variant).Text(stage==Final+1),22);
                Para(102,470,1040,"Продиктуй оператору границы и условия отказа. Вместе проверьте программу на пустом входе.",20,Mint);
                if(Button(102,592,258,"Закрыть",true))screen=View.Explore;
                return;
            }
            if(journal&&Seen==0)
            {
                Header("ЖУРНАЛ   /   ЛЕКЦИЙ НЕТ","Тетрадь пока пуста");
                Para(101,203,804,"Первая папка лежит на вахте. Иди вперёд по коридору и поверни налево в дверь 101. Подойди к папке на столе и нажми E.",23);
                if(Button(101,588,240,"Закрыть",true))screen=back;
                return;
            }
            Page p=Seminar.Topic(index);
            Box(66,35,1148,650,Salt);Box(66,35,1148,9,Clay);Box(108,44,2,641,0xe5ac85);
            T(137,66,"ИНСТИТУТ СВЯЗИ    /    "+Course.rooms[index/8].ToUpperInvariant(),17,Clay,2);
            T(950,66,"ЛЕКЦИЯ  "+(index+1).ToString("00")+"  /  96",17,Clay,2);
            T(133,103,p.title,37,Ink,1);Box(135,163,1006,2,0xd4c4a8);
            float y=Para(135,188,606,p.theory,19,Ink);
            Box(135,y+19,615,153,Panel);
            Para(153,y+34,586,p.example,16,Mint,2,1.34f);
            T(792,189,index%4==0?"ИЗ АРХИВА":"НА ТЕРМИНАЛЕ",16,Clay,1);
            if(index%4==0&&Button(980,180,157,"Повторить",false,33,15)){voice=audio=true;replay++;}
            y=Para(791,222,357,p.voice,index%4==0?18:16,0x41433c);
            T(792,Math.Max(398,y+21),"В ТЕТРАДЬ",16,Clay,1);
            Para(792,Math.Max(431,y+54),356,p.note,17,Ink);
            Box(135,579,1006,1,0xd4c4a8);
            if(screen==View.Reader)
            {
                if(NeedPage&&(!Collect||InReach)&&!LiftRequired)
                {
                    if(Button(730,603,409,"Передать лекцию оператору",true)){hand=stage;screen=View.Explore;}
                }
                else T(505,616,NeedPage?"Для передачи подойди к папке.":"Объясни напарнику ход решения.",17,Ink,1);
                if(Button(135,603,247,"Закрыть"))screen=View.Explore;
            }
            else if(journal)
            {
                if(book>0&&Button(135,603,162,"<   Ранее")){book--;Play("paper");}
                if(book<Seen-1&&Button(307,603,162,"Далее   >")){book++;Play("paper");}
                if(Button(482,603,174,"Оглавление")){chapter=book/16;screen=View.Contents;}
                if(net==null&&stage>book/16*Span+(book%16)*2+1&&Button(668,603,217,"Повторить код"))Drill();
                if(Button(896,603,246,"Закрыть журнал",true))screen=back;
            }
            else
            {
                T(136,616,"Запиши разбор в свою тетрадь.",17,Ink,1);
                if(Button(771,603,371,Collect?"Взять папку":"Перейти к вопросу",true))TakePaper();
            }
        }
        int chapter;
        void Contents()
        {
            Header("ЖУРНАЛ   /   ВЫБОР ЛЕКЦИИ",Course.zones[chapter]);
            for(int j=0;j<6;j++){
                if(Button(101+180*j,179,168,"Глава "+(j+1),chapter==j,40,16))chapter=j;
            }
            for(int j=0;j<16;j++){
                int k=chapter*16+j,x=101+(j/8)*545,y=237+(j%8)*43;
                if(k>=Seen){Box(x,y,530,38,Panel,130);T(x+16,y+7,(k+1).ToString("00")+"   /   Закрыто",16,0x71898a);continue;}
                if(Button(x,y,530,(k+1).ToString("00")+"    "+Seminar.Topic(k).title,k==book,38,16))
                {book=k;screen=View.Journal;Play("paper");}
            }
            if(Button(100,602,216,"Вернуться"))screen=View.Journal;
            T(346,614,"Пройденные задачи можно повторить без изменения оценки.",17,Pale);
        }
        void Quiz()
        {
            Page p=Current;
            Header(IsGate?"ПРОХОДНАЯ  /  ПОВТОРЕНИЕ   0"+(stage/Span+1):"ЛЕКЦИЯ "+(Lesson+1).ToString("00")+"   /   1 ИЗ 2     •     ПРОСЛЕДИ КОД",p.title);
            Para(102,187,1059,p.question,20,Salt,0);
            for(int i=0;i<3;i++)
                if(Button(102,311+i*63,1074,(i+1)+"     "+p.options[i],selected==i,53,20))selected=i;
            if(feedback!="")Para(102,515,1060,feedback,18,wrong?Rust:Pale);
            if(!Hosting&&Button(102,599,213,"К журналу"))Journal(View.Question);
            if(Button(330,599,211,"Встать"))screen=View.Explore;
            if(Button(896,599,280,"Проверить",true))Submit(selected,null);
        }
        void Lab()
        {
            bool drill=screen==View.Drill,final=!drill&&stage>=Final;var ticket=new Ticket(variant);
            Page p=drill?Seminar.Topic(book):Current;
            Header(drill?"ТРЕНИРОВКА   /   ЛЕКЦИЯ "+(book+1)+"   •   БЕЗ ОЦЕНКИ":final?"ВАРИАНТ  "+(variant+1)+"   /   ЭТАП  "+(stage-Final+1)+" ИЗ 2   •   256 ПРОВЕРОК":"ЛЕКЦИЯ "+(Lesson+1).ToString("00")+"   /   2 ИЗ 2     •     ПРАКТИКА C#",final?stage==Final?"Основной канал   /   Лента":"Резерв   /   Матрица":p.title);
            float y=Para(102,185,391,final?Hosting?"Напарник видит твой билет по клавише J. Спроси, какие сигналы учитывать, когда возвращать ноль и как вычисляется код. Уточни сигнатуру функции на втором этапе.":ticket.Text(stage==Final+1):p.job,final?16:18);
            if(!final)
            {
                if(Button(102,Math.Max(361,y+10),236,hint?"Скрыть подсказку":"Подсказка"))hint=!hint;
                if(hint)Para(102,Math.Max(421,y+68),391,p.hint,16,Gold);
            }
            else if(!Hosting)T(102,485,"[5, 5, 5], limit = 5  →  "+ticket.Key(15,3),17,Mint,2);
            Box(519,180,659,320,0x061117);Box(519,180,659,38,Panel);
            T(537,188,final?stage==Final+1?"int Decode(int[,] grid, int limit)  { … }":"int Decode(int[] data, int limit)  { … }":"ВВОД  /  C#       EN       Ctrl + Enter",16,Mint,2);
            Editor();
            if(feedback!="")Para(102,522,1073,feedback,17,drill&&drillSolved?Mint:Rust);
            else T(102,533,final?"Введи тело метода с нуля. Доступны int, for, while, if, else, return, Length, GetLength.":"Проверяется код на разных данных. Копирование и вставка отключены.",17,Pale);
            if(!Hosting&&Button(102,601,186,"К журналу")){if(drill)EndDrill();else Journal(View.Code);}
            if(!drill&&Button(300,601,180,"Встать")){screen=View.Explore;Save();}
            if(Button(889,601,289,final?"Запустить метод":"Проверить код",true)){if(drill)CheckDrill();else Submit(-1,draft);}
        }
        void Editor()
        {
            string[] lines=draft.Split('\n');
            int row=0,col=0;
            for(int j=0;j<cursor;j++){if(draft[j]=='\n'){row++;col=0;}else col++;}
            float unit=W("MMMMMMMMMM",17,2)/10f;
            int width=(int)(576/unit);
            rowStart=Math.Max(0,Math.Max(row-10,Math.Min(rowStart,row)));
            colStart=Math.Max(0,Math.Max(col-width+1,Math.Min(colStart,col)));
            for(int j=0;j<11&&j+rowStart<lines.Length;j++)
            {
                int n=j+rowStart;
                float y=225+j*24;
                if(n==row)Box(522,y-1,652,23,0x10252b);
                T(531,y,(n+1).ToString().PadLeft(2),16,0x79968f,2);
                string s=lines[n];int from=Math.Min(s.Length,colStart);
                T(578,y,s.Substring(from,Math.Min(s.Length-from,width)),17,Salt,2);
                if(n==row&&clock%1<.66f)Box(578+(col-colStart)*unit,y+1,2,20,Gold);
            }
            if(mouse.click&&Over(523,221,651,273))
            {
                int n=Math.Min(lines.Length-1,rowStart+Math.Max(0,(int)((mouse.my-224)/24)));
                cursor=Math.Min(lines[n].Length,Math.Max(0,(int)Math.Round((mouse.mx-578)/unit)+colStart));
                for(int j=0;j<n;j++)cursor+=lines[j].Length+1;
                mouse.click=false;
            }
        }
        void Passed()
        {
            bool gate=lastStage%Span==32, nextLab=IsLab&&stage!=Final, more=NeedPage&&!Collect&&!LiftRequired;
            Header("ПРОВЕРКА   /   "+stage+" ИЗ 200",gate?"Ворота открыты":nextLab?"Ответ верный":"Практика зачтена");
            Para(102,199,983,lastWhy,23,Mint);
            Box(102,338,1076,140,Panel);
            T(124,361,"ДАЛЬШЕ",16,Gold,2);
            Para(124,402,1010,nextLab?"Напиши фрагмент кода на этом же терминале.":more?(Hosting?"Попроси читателя открыть следующий урок клавишей J. ":"Следующая лекция в этой папке. ")+Current.title:Objective,23);
            T(102,591,"Верно   "+stage+"      Ошибок   "+Errors+"      Точность   "+Score+"%",19,Pale,1);
            if(Button(877,580,301,nextLab?"К практике":more&&!Hosting?"К следующей лекции":"Продолжить",true))
            { if(nextLab||more&&!Hosting)Interact();else screen=View.Explore; }
        }
        void Results()
        {
            Header(net==null?"ВЕДОМОСТЬ    /    ВСЕ ПРОВЕРКИ ЗАЧТЕНЫ":"КОМАНДНАЯ СМЕНА   /   ОБЩИЙ РЕЗУЛЬТАТ","Ты выбрался из института");
            T(104,214,"ИТОГОВАЯ ОЦЕНКА",17,Pale,2);T(97,232,Grade,125,Gold,1);
            T(507,209,"200   верных ответов",27,Mint,1);
            T(507,260,Errors+"   ошибок",27,Salt,1);
            T(507,311,Score+"%   точность",27,Salt,1);
            T(507,362,"Средний балл   "+Mean+" / 5",27,Salt,1);
            T(105,409,(int)(elapsed/60)+" мин   в игре",19,Pale,1);
            int worst=0;
            for(int k=1;k<Total;k++)if(mistakes[k]>mistakes[worst])worst=k;
            string review=Seminar.TopicAt(worst);
            Para(103,453,1056,Errors>0?"Стоит повторить тему «"+review+"».":"Вся смена пройдена без единой ошибки.",22);
            T(103,511,"За верную попытку начисляется 5, за ошибку 3. Итоговая оценка зависит от процента верных попыток.",17,Pale);
            if(Button(103,589,234,"В меню",true))Home();
            if(Button(953,589,225,"Выход"))quit=true;
        }
    }
}
