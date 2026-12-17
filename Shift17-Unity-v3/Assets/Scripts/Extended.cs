using System;
using System.Text.RegularExpressions;

namespace Echo17
{
    public sealed class Ticket
    {
        public readonly int cap,min,mod;
        public readonly int[] sample=new int[9];
        public Ticket(int id)
        {
            cap=7+id%3;min=2+id/3%2;
            int n=3+id/6%5,s=10+id/30;
            mod=10*s+n-16;
            for(int j=0;j<n;j++)sample[j]=s/n+(j<s%n?1:0);
        }
        public int Key(int s,int n)=>n<min?0:(10*s+n)%mod+1;
        public string Text(bool matrix)
        {
            return (matrix?"Сначала объяви функцию int Key(int s, int n) для расчёта кода по сумме и количеству. Обойди прямоугольную grid двумя циклами. Верни результат вызова Key.":"Напиши тело метода. Обойди массив data циклом. Верни код по сумме и количеству.")+
                "\n\nОт 0 до 9 ячеек. Учитывай только значения от limit до "+cap+" включительно. Если их меньше "+min+", код равен 0. Иначе умножь сумму на 10, прибавь количество, возьми остаток по "+mod+" и прибавь 1.";
        }
    }
    public static class Extended
    {
        static bool Has(string src,string pattern)=>Regex.IsMatch(src,pattern);
        public static string Test(int task,string src,int variant)
        {
            bool matrix=task>=20&&task!=24;
            var ticket=new Ticket(variant);
            string start="",end="";
            switch(task)
            {
                case 16:end="return Scale(data[0]);";break;
                case 17:end="return Pack(data[0],data[1]);";break;
                case 18:start="int Pack(int a,int b){return a*10+b;} int sum=data[0],count=data[1];";
                    if(!Has(src,@"^return\s+Pack\s*\(\s*sum\s*,\s*count\s*\)\s*;$"))return "Верни вызов Pack с суммой и количеством.";
                    break;
                case 19:end="return Key(data[0],data[1]);";break;
                case 20:if(!Has(src,@"^return\b[^;]+;$"))return "Нужна одна команда return.";break;
                case 21:if(Regex.Matches(src,@"\bGetLength\s*\(").Count<2)return "Получи границы по обеим осям.";break;
                case 22:case 23:
                    if(Has(src,@"\breturn\b"))return "Накопители проверяются автоматически. Убери return.";
                    start=task==22?"int sum=0;":"int sum=0,count=0;";end="return sum;";break;
            }
            if(task==16||task==17||task==19)
                if(!Has(src,@"^int\s+\w+\s*\(")||!src.EndsWith("}"))return "Напиши только объявление функции с телом.";
            if(task>=22&&(Regex.Matches(src,@"\b(for|while)\s*\(").Count<(matrix?2:1)||!Has(src,matrix?@"\bgrid\s*\[":@"\bdata\s*\[")))
                return matrix?"Прочитай grid в двух циклах.":"Прочитай массив data в цикле.";
            Decoder key=null;
            if(task==25)
            {
                if(!Has(src,@"^int\s+Key\s*\("))return "Начни с объявления функции Key.";
                int depth=0,close=-1;
                for(int i=0;i<src.Length;i++)
                {
                    if(src[i]=='{')depth++;
                    if(src[i]=='}'&&--depth==0){close=i;break;}
                }
                if(close<0||!Has(src.Substring(close+1),@"\breturn\s+Key\s*\("))return "После обхода верни вызов Key с двумя аргументами.";
                key=new Decoder(src.Substring(0,close+1)+"\nreturn Key(data[0],data[1]);");
            }
            var run=new Decoder(start+src+"\n"+end,matrix);
            var second=task==23?new Decoder(start+src+"\nreturn count;",true):null;
            var rnd=new Random(607+variant*71+task);
            for(int t=0;t<(task>=24?256:64);t++)
            {
                int limit=t<8?1:rnd.Next(1,10);
                int a=t%10,b=rnd.Next(-12,73);
                if(task<20)
                {
                    int expect=task==16?b*10:task==19?Exam.Sector(b,a):b*10+a;
                    int got=run.Run(new[]{b,a},limit);
                    if(run.Calls!=1)return "Нужна одна функция без команд снаружи.";
                    if(got!=expect)return "Вход "+b+(task==16?"":", "+a)+". Ожидалось "+expect+", получено "+got+".";
                    continue;
                }
                int h=task==24?1:rnd.Next(task==20?2:1,5),w=rnd.Next(task==20?2:1,6);
                if(task>=24)
                {
                    if(task==24)w=t==0?9:t==1?0:rnd.Next(10);
                    else { h=t==0?3:t==1?0:t==2?1:t==3?9:rnd.Next(1,10);w=t==0?3:h==0?2:rnd.Next(9/h+1); }
                    if(t==4){h=1;w=9;}
                }
                var g=new int[h,w];var line=new int[h*w];int s=0,n=0;
                for(int j=0;j<line.Length;j++)
                {
                    int v=t==0&&task>=24?ticket.sample[j]:t==4&&task>=24?ticket.cap:rnd.Next(-3,14);
                    g[j/w,j%w]=line[j]=v;
                    if(task==22||v>=limit&&v<=(task>=24?ticket.cap:9)){s+=v;n++;}
                }
                int expected=task==20?g[1,0]:task==21?g[h-1,w-1]:task<24?s:ticket.Key(s,n);
                if(key!=null&&key.Run(new[]{s,n},limit)!=expected)return "Проверь Key("+s+", "+n+"). Нужен результат "+expected+".";
                int answer=matrix?run.Run(g,limit):run.Run(line,limit);
                if(task==25&&run.Calls<1)return "Вызови Key даже при пустом вводе.";
                if(second!=null&&second.Run(g,limit)!=n)return "Количество не совпадает. Проверь фильтр и count.";
                if(answer!=expected)return (matrix?h+" × "+w+"  ":"")+"["+string.Join(", ",line)+"], limit = "+limit+". Ожидалось "+expected+", получено "+answer+".";
            }
            return null;
        }
    }
}
