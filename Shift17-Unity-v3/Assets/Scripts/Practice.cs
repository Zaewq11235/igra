using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace Echo17
{
    // Tests have their own oracle. The student's text is parsed solely by Decoder.
    public static class Practice
    {
        static readonly string[] Functions={"Prev","DoubleIt","Valid","Delta","High","Accept","","","","Wrap","Average","Reserve"};
        static bool Match(string src,string regex)=>Regex.IsMatch(src,regex);
        public static string Check(int lesson,string text,int variant)
        {
            if(lesson%4==0)return Exam.Check(lesson/4,text,variant);
            int k=Seminar.Index(lesson);
            try
            {
                string src=Regex.Replace(text,@"//[^\n]*","").Trim();
                if(src=="")return "Сначала напиши код.";
                bool fn=k>=48&&k<60&&Functions[k-48]!="",matrix=k>=60;
                bool pair=k>=3&&k<=8||k==10||k==31||k==39||k==54;
                bool single=k>=24&&k<=28||k==30||k==32||k==40||k==42||k==45||k==55;
                string prefix=pair?"int a=data[0],b=data[1];":single?"int a=data[0];":"",suffix="";
                if(fn)
                {
                    string name=Functions[k-48];
                    if(!Match(src,@"^int\s+"+name+@"\s*\(")||!src.EndsWith("}"))return "Напиши только функцию "+name+" с телом в фигурных скобках.";
                    suffix="return "+name+(k<=50?"(data[0]);":"(data[0],data[1]);");
                }
                if(k==54)prefix="int Square(int t){return t*t;}"+prefix;
                if(k==55)prefix="int Next(int t){return t+1;}"+prefix;
                if(k==56)prefix="int AbsVal(int t){if(t<0)return -t;return t;}";
                if(k==3&&(!Match(src,@"\bint\s+old\s*=\s*a\b")||!Match(src,@"\ba\s*=\s*b\b")))return "Сначала сохрани a в old, затем запиши b в a.";
                if(k==5&&(!Match(src,@"\bint\s+t\s*=")||!Match(src,@"\ba\s*=")||!Match(src,@"\bb\s*=")))return "Выполни обмен значений через t.";
                if(k==6&&(!src.Contains("+=")||!src.Contains("-=")))return "Примени оба составных присваивания.";
                if(k==9&&Regex.Matches(src,@"\bn\s*\+\+").Count!=2)return "Используй две отдельные команды n++.";
                if(k==19&&!Match(src,@"\bwhile\s*\("))return "Попробуй цикл while.";
                if(k==22&&!src.Contains("--")&&!src.Contains("-=")&&!Match(src,@"-\s*1\b"))return "Организуй проход с конца к началу.";
                if(k==28&&!Match(src,@"!(?!=)"))return "Попробуй логическое отрицание !.";
                if(k==29&&!src.Contains("&&"))return "Примени короткое замыкание &&.";
                if(k==32&&!Match(src,@"\bint\s+result\s*=\s*0\b"))return "Объяви int result со значением 0.";
                if(k==63&&Regex.Matches(src,@"\bGetLength\s*\(").Count<2)return "Используй обе оси GetLength.";
                bool loop=k>=18&&k<=23||k>=33&&k<=38||k==41||k==44||k==46||k==47||k==56||k==60||k==61||k>=65;
                int loops=Regex.Matches(src,@"\b(for|while)\s*\(").Count;
                if(loop&&loops<(k>=67?2:1))return k>=67?"Нужны два цикла для обхода щита.":"Обработай значения в цикле.";
                if(k==38&&loops!=1)return "Найди обе границы в одном цикле.";
                Decoder seal=null;
                if(k==71)
                {
                    if(!Match(src,@"^int\s+Seal\s*\(")||!Match(src,@"\breturn\s+Seal\s*\("))return "Объяви Seal и верни её вызов в конце.";
                    int d=0,end=-1;
                    for(int i=0;i<src.Length;i++){
                        if(src[i]=='{')d++;
                        if(src[i]=='}'&&--d==0){end=i;break;}
                    }
                    if(end<0)return "Проверь скобки функции Seal.";
                    seal=new Decoder(src.Substring(0,end+1)+"\nreturn Seal(data[0],data[1]);");
                }
                var run=new Decoder(prefix+src+"\n"+suffix,matrix);
                var gen=new Random(54401+431*k+variant);
                for(int t=0;t<80;t++)
                {
                    int limit=t%10,a=t<10?new[]{0,1,2,-1,4,9,10,7,8,11}[t]:gen.Next(-15,16);
                    int b=t<10?new[]{0,1,5,3,-4,9,1,8,7,10}[t]:gen.Next(-15,16);
                    if(k>=24&&k<=35||k==45||k>=69)limit=1+t%9;
                    if(k==39){a=gen.Next(8);b=gen.Next(8);}
                    if(k==40||k==42)a=t<5?new[]{0,9,10,100,999}[t]:gen.Next(1000);
                    if(k==45)a=t<10?t:gen.Next(10);
                    if(k==53)b=limit;
                    if(k==57)b=1+t%11;
                    if(k==58||k==59){a=gen.Next(100);b=t%10;}
                    int min=k==12||k==15?3:k==13?2:k==14||k==16||k==17?1:0;
                    int len=t<3?min+t:gen.Next(min,k==41?8:11);
                    if(k==14)limit=t==0?1:t==1?len:gen.Next(1,len+1);
                    int h=t<5?new[]{0,1,4,2,3}[t]:gen.Next(0,5),w=t<5?new[]{3,1,1,3,2}[t]:gen.Next(0,6);
                    if(k==62||k==64){h=Math.Max(1,h);w=Math.Max(1,w);}
                    if(k==64)limit=t==1?0:gen.Next(h*w);
                    int[] data=fn||pair||single?new[]{a,b}:new int[matrix?h*w:len];
                    if(!fn&&!pair&&!single)for(int j=0;j<data.Length;j++)
                        data[j]=k==41?gen.Next(10):k==47?gen.Next(40):t==3?limit:t==4?9:t==5?-2:t==6?j:gen.Next(-6,15);
                    var g=new int[h,w];
                    if(matrix)for(int j=0;j<data.Length;j++)g[j/w,j%w]=data[j];
                    int expected=Expected(k,a,b,limit,data,h,w);
                    int actual=matrix?run.Run(g,limit):run.Run(data,limit);
                    if(fn&&run.Calls!=1)return "Проверка должна сама вызывать твою функцию.";
                    if(k==54&&run.Calls!=2||k==55&&run.Calls!=3||k==56&&run.Calls!=data.Length)return "Проверь число вызовов готовой функции.";
                    if(k==71)
                    {
                        var accepted=data.Where(x=>x>=limit&&x<=9).ToArray();
                        if(run.Calls!=1||seal.Run(new[]{accepted.Sum(),accepted.Length},limit)!=expected)return "Проверь формулу Seal и её единственный вызов после обхода.";
                    }
                    if(actual!=expected)
                    {
                        string input=fn?Functions[k-48]+"("+a+(k<=50?"":", "+b)+")":
                            pair?"a = "+a+", b = "+b:single?"a = "+a:
                            k<12?"":(matrix?h+" × "+w+"  ":"")+"["+string.Join(", ",data)+"]";
                        if(!fn)input+=(input!=""?", ":"")+"limit = "+limit;
                        return input+". Ожидалось "+expected+", получено "+actual+".";
                    }
                }
                return null;
            }
            catch(DivideByZeroException){return "Нулевой делитель. Обработай этот случай до деления.";}
            catch(OverflowException){return "Получилось слишком большое число для int.";}
            catch(Exception e){return e.Message;}
        }
        static int Expected(int k,int a,int b,int edge,int[] x,int h,int w)
        {
            int n=x.Length;
            bool Good(int v)=>v>=edge&&v<=9;
            switch(k)
            {
                case 0:return edge+2;
                case 1:return edge*3+3;
                case 2:return edge-1;
                case 3:return a;
                case 4:return a-b;
                case 5:return b*10+a;
                case 6:return a+b-edge;
                case 7:return 2*a+2*b-1;
                case 8:return -a-b;
                case 9:return edge+2;
                case 10:return (a+b)/2;
                case 11:return (int)Math.Ceiling(edge/3.0);
                case 12:return x[2];
                case 13:return x[1]-x[0];
                case 14:return x[edge-1];
                case 15:return x[n-3];
                case 16:return x.First()+x.Last();
                case 17:return x[(n-1)/2];
                case 18:return x.Sum();
                case 19:return 2*x.Sum();
                case 20:return x.Where((v,j)=>j%2==1).Sum();
                case 21:return x.Select((v,j)=>v*(j+1)).Sum();
                case 22:return x.Select((v,j)=>v*(n-j)).Sum();
                case 23:return n==0?0:2*x.Sum()-x.First()-x.Last();
                case 24:return a==edge?1:0;
                case 25:return Math.Max(a,edge);
                case 26:return Math.Abs(a-edge);
                case 27:return Good(a)?0:1;
                case 28:return Good(a)?a:0;
                case 29:return n>0&&x.First()>=edge?1:0;
                case 30:return a<edge?-1:a>9?1:0;
                case 31:return b+(a>=edge?a+1:0);
                case 32:return a>=edge?a*3:0;
                case 33:return Array.IndexOf(x,edge);
                case 34:return Array.FindLastIndex(x,v=>Good(v));
                case 35:int run=0,best=0;foreach(int v in x){run=Good(v)?run+1:0;best=Math.Max(best,run);}return best;
                case 36:return n>0?x.Sum()/n:0;
                case 37:return n>0?x.Min():0;
                case 38:return n>0?x.Max()-x.Min():0;
                case 39:return 8*a+b;
                case 40:return a/10;
                case 41:return x.Aggregate(0,(p,v)=>10*p+v);
                case 42:return (a%100)/10;
                case 43:return n==0?0:x[edge%n];
                case 44:return x.Count(v=>Math.Abs(v)%2==1);
                case 45:return a>=edge?1:0;
                case 46:return x.Zip(x.Skip(1),(p,q)=>p<q).All(z=>z)?1:0;
                case 47:return x.Sum()%13;
                case 48:return a-1;
                case 49:return a*2;
                case 50:return a>=1&&a<=9?1:0;
                case 51:return b-a;
                case 52:return Math.Max(a,b);
                case 53:return a>=b&&a<=9?1:0;
                case 54:return a*a+b*b;
                case 55:return a+3;
                case 56:return x.Sum(v=>Math.Abs(v));
                case 57:return (a%b+b)%b;
                case 58:return b==0?0:a/b;
                case 59:return b<3?0:(10*a+b)%31+1;
                case 60:return x.Take(w).Sum();
                case 61:return x.Where((v,i)=>i%w==0).Sum();
                case 62:return x.First()+x.Last();
                case 63:return n;
                case 64:return x[edge];
                case 65:return x.Where((v,i)=>i/w==i%w).Sum();
                case 66:return x.Where((v,i)=>i/w+i%w==w-1).Sum();
                case 67:return x.Where((v,i)=>i<w||i>=n-w||i%w==0||i%w==w-1).Sum();
                case 68:return x.Where((v,i)=>(i/w+i%w)%2==1).Sum();
                case 69:return Enumerable.Range(0,h).Count(r=>x.Skip(r*w).Take(w).Any(Good));
                case 70:return Array.FindIndex(x,v=>!Good(v));
                case 71:return x.Where(Good).Sum()*10+x.Count(Good);
                default:throw new ArgumentOutOfRangeException();
            }
        }
    }
}
