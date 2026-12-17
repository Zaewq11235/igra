using System;
using System.Text.RegularExpressions;

namespace Echo17
{
    public static class Exam
    {
        public const int FinalTests=256;
        static readonly string[] before={
            "","","int sum=data[0], v=data[1];","","","","int count=0;","int i=limit;",
            "int v=data[0]; if (","int v=data[0]; if (","int sum=data[1], count=data[2], v=data[0];",
            "int sum=0,count=0;","int count=data[0];","int sum=data[0],count=data[1];","int pair=data[0];",
            "int sum=data[0],count=data[1];",""
        };
        static readonly string[] after={
            "","\nreturn sum;","\nreturn sum;","\nreturn count;","","","\nreturn count;","\nreturn v;",
            "\n) { return 1; } return 0;","\n) { return 1; } return 0;",
            "\nreturn sum;","\nreturn sum;","\nreturn 1;","\nreturn pair;","","",""
        };
        public static int Sector(int sum,int count) => count<2?0:(sum*10+count)%97+1;
        public static int Key(int[] tape,int limit)
        {
            int sum=0,count=0;
            foreach(int x in tape)if(x>=limit&&x<=9){sum+=x;count++;}
            return Sector(sum,count);
        }
        public static string Check(int task,string source,int variant=0)
        {
            try
            {
                string bare=Regex.Replace(source,@"//[^\n]*","").Trim();
                if(bare.Length==0)return "Поле пустое. Введи код вручную.";
                if(task>=16)return Extended.Test(task,bare,variant);
                if((task==8||task==9)&&Regex.IsMatch(bare,@"[{};]"))return "Нужно только выражение без точки с запятой.";
                if(after[task]!=""&&task!=12&&Regex.IsMatch(bare,@"\breturn\b"))return "Проверка сама читает переменные. Здесь return не нужен.";
                if(task==3&&!Regex.IsMatch(bare,@"\bint\s+count\s*=\s*0+\s*;"))return "Начни с объявления count с нулевым значением.";
                if((task==6||task==11||task==16)&&!Regex.IsMatch(bare,@"\b(for|while)\s*\("))return "Добавь цикл для обхода массива.";
                if(task==16&&!Regex.IsMatch(bare,@"\bdata\s*\["))return "Решение должно читать значения из data.";
                var run=new Decoder(before[task]+source+after[task]);
                var countRun=task==10||task==11 ? new Decoder(before[task]+source+"\nreturn count;"):null;
                var gen=new Random(71039);
                int[][] tapes={Array.Empty<int>(),new[]{9},new[]{9,9},new[]{0,5,11,5},new[]{4,9,10},new[]{3,0,4,12,4,-1},new[]{9,9,9,9,9,9,9,9,9},new[]{3,3},new[]{1,1,1,1,1,1,1,1,1}};
                int[] limits={1,9,9,5,4,3,1,4,1};
                int tests=task==16?FinalTests:48;
                for(int t=0;t<tests;t++)
                {
                    int limit=t<limits.Length?limits[t]:gen.Next(1,10);
                    int[] d;
                    if(t<tapes.Length)d=tapes[t];
                    else {d=new int[gen.Next(10)]; for(int i=0;i<d.Length;i++)d[i]=gen.Next(-3,16);}
                    int sum=0,count=0;
                    foreach(int v in d)if(v>=limit&&v<=9) {sum+=v;count++;}
                    int expected=0,alt=0;
                    string input="data = ["+string.Join(", ",d)+"], limit = "+limit;
                    int x=t==0?limit:t==1?10:t==2?9:t==3?limit:t==4?limit-1:gen.Next(-4,15);
                    int a=gen.Next(1,35),b=t%8;
                    switch(task)
                    {
                        case 0:expected=limit;input="limit = "+limit;break;
                        case 1:input="sum";break;
                        case 2:d=new[]{a,x};expected=a+x;input="sum = "+a+", v = "+x;break;
                        case 3:expected=1;input="count";break;
                        case 4:case 5:case 7:
                            if(d.Length==0)continue;
                            limit=gen.Next(d.Length);
                            expected=d[task==4?0:task==5?d.Length-1:limit];
                            input="data = ["+string.Join(", ",d)+"]"+(task==7?", i = "+limit:"");break;
                        case 6:expected=d.Length;break;
                        case 8:case 9:case 10:
                            d=new[]{x,a,b};
                            int pass=x>=limit&&(task==8||x<=9)?1:0;
                            input="v = "+x+", limit = "+limit;
                            expected=task==10?a+pass*x:pass;alt=b+pass;
                            if(task==10) input+=", sum = "+a+", count = "+b;
                            break;
                        case 11:expected=sum;alt=count;break;
                        case 12:d=new[]{b};expected=b<2?0:1;input="count = "+b+" (1 означает продолжение)";break;
                        case 13:case 15:
                            d=new[]{sum,count};input="sum = "+sum+", count = "+count;
                            expected=task==13?sum*10+count:Sector(sum,count);break;
                        case 14:int p=t<3?96+t:gen.Next(22,820);d=new[]{p};input="pair = "+p;expected=p%97+1;break;
                        default:expected=Sector(sum,count);break;
                    }
                    int answer=run.Run(d,limit);
                    string name=countRun==null?"":"sum ";
                    if(countRun!=null&&expected==answer) {name="count ";expected=alt;answer=countRun.Run(d,limit);}
                    if(answer!=expected)
                    {
                        if(task==8||task==9)return input+". Ожидалось "+(expected==1?"true":"false")+", получено "+(answer==1?"true":"false")+".";
                        return input+". Ожидалось "+name+expected+", получено "+answer+".";
                    }
                }
                return null;
            }
            catch(DivideByZeroException){return "Деление на ноль. Проверь делитель и случай пустой ленты.";}
            catch(OverflowException){return "Число вышло за границы int.";}
            catch(Exception e){return e.Message;}
        }
        public static string Grade(int score) => score>=97?"5+":score>=85?"5":score>=70?"4":"3";
    }
}
