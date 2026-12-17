using System;
using System.Collections.Generic;

namespace Echo17
{
    // Bounded interpreter. Only integer and Boolean expressions, one read-only int[] or int[,] and one nonrecursive local function.
    // No dynamic compilation, reflection, system calls or external names.
    public sealed class Decoder
    {
        sealed class Token
        {
            public string s;
            public int line;
        }
        readonly List<Token> tokens = new List<Token>();
        readonly Dictionary<string,int> slots = new Dictionary<string,int>();
        readonly List<string> names = new List<string>();
        readonly HashSet<string> keywords = new HashSet<string>(
            ("abstract as base bool break byte case catch char checked class const continue decimal default delegate do double else enum event explicit extern false finally fixed float for foreach goto if implicit in int interface internal is lock long namespace new null object operator out override params private protected public readonly ref return sbyte sealed short sizeof stackalloc static string struct switch this throw true try typeof uint ulong unchecked unsafe ushort using virtual void volatile while data limit").Split(' '));
        struct Expr
        {
            public bool flag;
            public Func<int> get;
            public Expr(Func<int> f, bool logical = false) { get=f; flag=logical; }
        }
        int index, depth, next=1, fuel;
        int[] values, data;
        int? result;
        readonly Action program;
        string Here => tokens[index].s;
        int Line => tokens[index].line;
        Exception Fail(string detail) => new Exception("Строка "+Line+". "+detail);
        void Enter() { if (++depth>48) throw Fail("Слишком глубокое вложение."); }
        bool Take(string word) { if (Here!=word) return false; index++; return true; }
        void Need(string word) { if (!Take(word)) throw Fail("Ожидается «"+word+"». Сейчас здесь "+Here+"."); }
        static bool Letter(char c) => (c>='a'&&c<='z')||(c>='A'&&c<='Z')||c=='_';
        static bool Digit(char c) => c>='0'&&c<='9';
        void Scan(string src)
        {
            if(src.Length>2600) throw new Exception("Сократи программу до 2600 знаков.");
            int l=1;
            for(int i=0;i<src.Length;)
            {
                char c=src[i];
                if(char.IsWhiteSpace(c)) { if(c=='\n')l++; i++; continue; }
                int start=i++;
                if(c=='/' && i<src.Length && src[i]=='/')
                {while(i<src.Length && src[i]!='\n') i++; continue;}
                if(Letter(c)) {while(i<src.Length&&(Letter(src[i])||Digit(src[i]))) i++;}
                else if(Digit(c)) {while(i<src.Length&&Digit(src[i]))i++;}
                else if(i<src.Length&&Array.IndexOf(pairs,src.Substring(start,2))>=0)i++;
                tokens.Add(new Token{s=src.Substring(start,i-start),line=l});
                if(tokens.Count>500)throw new Exception("Слишком много операций. Упрости решение.");
            }
            tokens.Add(new Token{s="конец ввода",line=l});
        }
        static readonly string[] pairs={"++","--","+=","-=","*=","/=","%=","==","!=","<=",">=","&&","||"};
        readonly bool matrix;
        int[,] grid;
        string helper;
        int arity;
        Action sub;
        public int Calls,Loops;
        public Decoder(string source,bool matrix=false)
        {
            this.matrix=matrix;Scan(source);keywords.Add("grid");
            if(tokens.Count>3&&Here=="int"&&tokens[2].s=="(")
            {
                index++;helper=Here;
                if(!Letter(helper[0])||keywords.Contains(helper))throw Fail("Проверь имя функции.");
                keywords.Add(helper);index++;Need("(");
                do {
                    Need("int");string param=Here;
                    if(!Letter(param[0])||keywords.Contains(param)||slots.ContainsKey(param)||arity==2)
                        throw Fail("Функции нужны один или два разных параметра int.");
                    index++;slots.Add(param,next++);names.Add(param);arity++;
                }while(Take(","));
                Need(")");Need("{");sub=Block(true);Pop(0);
            }
            slots.Add("limit",0);
            program=Block(false); values=new int[next];
        }
        public int Run(int[,] input,int limit) {grid=input;return Run(Array.Empty<int>(),limit);}
        public int Run(int[] input, int limit)
        {
            data=input;values[0]=limit; result=null; fuel=4000;Calls=Loops=0;
            program();
            if(!result.HasValue)throw new Exception("Нет результата. Проверь return на каждом пути.");
            return result.Value;
        }
        void Pop(int count)
        {
            while(names.Count>count) {slots.Remove(names[names.Count-1]); names.RemoveAt(names.Count-1);}
        }
        Action Block(bool braces)
        {
            var list=new List<Action>(); int count=names.Count;
            while(Here!="конец ввода"&&(!braces||Here!="}"))
                list.Add(Statement());
            if(braces)Need("}");
            Pop(count);
            return () => {foreach(var a in list){ if(result.HasValue)break; a(); }};
        }
        Action Body()
        {
            if(Here=="int")throw Fail("Объявление переменной помести в фигурные скобки.");
            return Statement();
        }
        Action Statement()
        {
            Enter(); Action a=ParseStatement(); depth--; return a;
        }
        Action ParseStatement()
        {
            if(Take("{"))return Block(true);
            if(Take("return"))
            {
                var value=Typed(false);Need(";");return ()=>result=value();
            }
            if(Take("if"))
            {
                Need("(");var test=Typed(true);Need(")");
                var yes=Body(); var no=Take("else")?Body():null;
                return ()=>{if(test()!=0)yes(); else no?.Invoke();};
            }
            int l=Line;
            if(Here=="for"||Here=="while")
            {
                int count=names.Count; bool isFor=Take("for"); if(!isFor)Need("while");
                Action init=null,step=null;Need("(");
                if(isFor) { if(Here!=";")init=Mutation(true);Need(";"); }
                var cond=Typed(true);
                if(isFor){Need(";");if(Here!=")")step=Mutation(false);}
                Need(")");var body=Body();Pop(count);
                return ()=>{
                    init?.Invoke();
                    while(cond()!=0)
                    {
                        Loops++;if(--fuel<0)throw new Exception("Строка "+l+". Лимит шагов. Проверь условие и изменение счётчика.");
                        body();if(result.HasValue)break;step?.Invoke();
                    }
                };
            }
            var run=Mutation(true);Need(";");return run;
        }
        int Slot()
        {
            if(!slots.TryGetValue(Here,out int id))
                throw Fail("Неизвестное имя «"+Here+"». Проверь регистр и объявление.");
            index++;return id;
        }
        Action Mutation(bool allowInt)
        {
            if(allowInt&&Take("int"))
            {
                var list=new List<Action>();
                do
                {
                    string name=Here;
                    if(!Letter(name[0])||slots.ContainsKey(name)||keywords.Contains(name))
                        throw Fail("Нужно новое имя переменной.");
                    index++;Need("=");var val=Typed(false);
                    int id=next++; slots.Add(name,id); names.Add(name);
                    list.Add(()=>values[id]=val());
                }while(Take(","));
                return ()=>{foreach(var op in list)op();};
            }
            bool inc=Take("++"), dec=!inc&&Take("--");
            int k=Slot();
            if(inc||dec)return ()=>values[k]+=inc?1:-1;
            if(Take("++"))return ()=>values[k]++;
            if(Take("--"))return ()=>values[k]--;
            string op=Here;
            if(op!="="&&op!="+="&&op!="-="&&op!="*="&&op!="/="&&op!="%=")
                throw Fail("Ожидается присваивание, ++ или --.");
            index++;var v=Typed(false);
            if(op=="=")return ()=>values[k]=v();
            return ()=>values[k]=Calc(op.Substring(0,1),values[k],v());
        }
        Func<int> Typed(bool flag)
        {
            var e=Expression(1);
            if(e.flag!=flag)throw Fail(flag?"Здесь нужно условие (сравнение).":"Здесь нужно целое число.");
            return e.get;
        }
        static int Rank(string op)
        {
            switch(op)
            {
                case "||":return 1;case "&&":return 2;
                case "==":case "!=":return 3;
                case "<":case ">":case "<=":case ">=":return 4;
                case "+":case "-":return 5;
                case "*":case "/":case "%":return 6;
                default:return 0;
            }
        }
        static int Calc(string op,int a,int b)
        {
            switch(op)
            {
                case "+":return a+b; case "-":return a-b; case "*":return a*b;
                case "/":return a/b;case "%":return a%b;
                case "==":return a==b?1:0;case "!=":return a!=b?1:0;
                case ">":return a>b?1:0;case "<":return a<b?1:0;
                case "<=":return a<=b?1:0;case ">=":return a>=b?1:0;
                default:throw new Exception("Неизвестная операция.");
            }
        }
        Expr Expression(int min)
        {
            Enter();var x=Atom();
            while(Rank(Here)>=min)
            {
                string op=Here;int rank=Rank(op);index++;
                var y=Expression(rank+1);var left=x.get;var right=y.get;
                if(x.flag!=y.flag||(rank<=2&&!x.flag)||(rank>3&&x.flag))
                    throw Fail("Несовместимые типы у «"+op+"». Проверь скобки и сравнения.");
                if(op=="&&")x=new Expr(()=>left()!=0&&right()!=0?1:0,true);
                else if(op=="||")x=new Expr(()=>left()!=0||right()!=0?1:0,true);
                else x=new Expr(()=>Calc(op,left(),right()),rank<=4);
            }
            depth--;return x;
        }
        Expr Atom()
        {
            if(Take("(")){var e=Expression(1);Need(")");return e;}
            if(Here=="!"||Here=="-"||Here=="+")
            {
                string op=Here; index++;var e=Expression(7);
                if(e.flag!=(op=="!"))throw Fail("Проверь тип после «"+op+"».");
                if(op=="!")return new Expr(()=>e.get()==0?1:0,true);
                if(op=="-")return new Expr(()=>-e.get());return e;
            }
            if(Take("true"))return new Expr(()=>1,true);
            if(Take("false"))return new Expr(()=>0,true);
            if(sub!=null&&Take(helper))
            {
                Need("(");var x=Typed(false);Func<int> y=null;
                if(arity==2){Need(",");y=Typed(false);}Need(")");
                return new Expr(()=>{
                    int a=x(),b=y==null?0:y();Calls++;
                    values[1]=a;if(arity==2)values[2]=b;
                    int? old=result;result=null;sub();
                    if(!result.HasValue)throw new Exception("Функция не вернула значение.");
                    int answer=result.Value;result=old;return answer;
                });
            }
            if(matrix&&slots.ContainsKey("limit")&&Take("grid"))
            {
                if(Take("."))
                {
                    if(Take("Length"))return new Expr(()=>grid.Length);
                    Need("GetLength");Need("(");var d=Typed(false);Need(")");
                    return new Expr(()=>{int i=d();if(i!=0&&i!=1)throw new Exception("Номер измерения должен быть 0 или 1.");return grid.GetLength(i);});
                }
                Need("[");var r=Typed(false);Need(",");var c=Typed(false);Need("]");
                return new Expr(()=>{
                    int y=r(),x=c();
                    if(y<0||x<0||y>=grid.GetLength(0)||x>=grid.GetLength(1))throw new Exception("Ячейка ["+y+", "+x+"] вне матрицы "+grid.GetLength(0)+" × "+grid.GetLength(1)+".");
                    return grid[y,x];
                });
            }
            if(!matrix&&slots.ContainsKey("limit")&&Take("data"))
            {
                if(Take(".")){Need("Length");return new Expr(()=>data.Length);}
                int l=Line;Need("[");var at=Typed(false);Need("]");
                return new Expr(()=>{
                    int i=at();
                    if(i<0||i>=data.Length)throw new Exception("Строка "+l+". Индекс "+i+" вне массива длины "+data.Length+".");
                    return data[i];
                });
            }
            if(int.TryParse(Here,out int n)) { index++;return new Expr(()=>n); }
            int slot=Slot();return new Expr(()=>values[slot]);
        }
    }
}
