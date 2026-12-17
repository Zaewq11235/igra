using System;
using V=System.Numerics.Vector3;

namespace Echo17
{
    public partial class Session
    {
        static readonly string[] Stories={
            "Провёл вахтёра по ложному следу. Теперь ищет настоящий выход.",
            "Зимовал у серверной. Переставил все вентиляторы на север.",
            "Помнит только три строки кода. Зато знает, как повторить их в цикле.",
            "Хранит в рюкзаке термос чая и запасной алгоритм на случай дождя.",
            "Слышит, когда в трансформаторной сбивается ритм.",
            "Бегает быстрее лифта. Считает ступеньки, начиная с нуля.",
            "Ведущий утреннего радио столовой. Вышел в эфир впервые за 17 лет.",
            "Искательница медной руды. Налобный фонарь работает от верных ответов.",
            "Красная панда из секции ушу. Хочет вернуть институту весенний турнир.",
            "Сбежала из клуба игровых автоматов. Вместо монет принимает задачи.",
            "Краб с кафедры связи. Печатает сразу двумя клешнями.",
            "Старый монитор из кабинета графики. Рисует улыбку по координатам.",
            "Грибная почтальонша. Доставляет письма по сети корней под корпусом.",
            "Робот из мастерской. По звуку отличает гайку от потерянной скобки.",
            "Ночной смотритель оранжереи. Выращивает фонари из семечек.",
            "Аксолотль из затопленной лаборатории. Собирает музыку из капель.",
            "Облако с метеовышки. Утром обещает туман и переменную облачность.",
            "Дракон из котельной. Учится выдыхать пар, чтобы сберечь конспекты."
        };
        static readonly int[] Gloves={0xffdb94,0x854739,0xd66a35,0x60edce,0xff5338,0xcac1ff,
            0xffcb93,0x55677b,0x75bc6b,0xffa4bc,0xc3eeff,0xd782ed};

        // Coordinates in centimetres relative to the neck. The face points along +Z.
        void Mask(Geometry g,int skin,float bob)
        {
            const int Ink=0x291e35,Snow=0xfffbdf,Gold=0xffbf39,Blush=0xff8066,Mint=0x4bffda;
            float wave=(float)Math.Sin(clock*2.7+skin);
            float blink=clock%4.3f>4.16f?.18f:1;
            V P(float x,float y,float z)=>new V(.01f*x,1.3f+bob+.01f*y,.01f*z);
            void B(float x,float y,float z,float w,float h,float d,int c,int shine=0)
                =>g.Box(.01f*x,1.3f+bob+y*.01f,.01f*z,w*.01f,h*.01f,d*.01f,c,0,shine);
            void R(float x,float y,float z,float x1,float y1,float z1,float w,int c)
                =>g.Rod(P(x,y,z),P(x1,y1,z1),w*.01f,c);
            void Eye(float x,float y,float z,float size=1,int colour=Ink)
            {
                B(x,y,z,6*size,9*size*blink,2,colour,colour==Ink?0:200);
                if(blink>.5f)B(x+size,y+2*size,z+1.15f,2.4f*size,2.5f*size,.8f,colour==Ink?Snow:0xffffff,180);
            }
            void Smile(float y,float z,int c=Ink)
            {
                B(0,y,z,8,2,1.4f,c,60);
                for(int s=-1;s<=1;s+=2)B(4.6f*s,y+1.6f,z,2,3,1.4f,c,60);
            }
            void Round(float w,float h,float d,int c)
            {
                B(0,h/2,0,w-8,h,d-6,c);
                B(0,h/2,0,w,h-10,d-6,c);
                B(0,h/2,0,w-8,h-10,d,c);
            }
            void Face(float y,float z,float dx=12)
            {
                for(int k=-1;k<=1;k+=2){Eye(k*dx,y,z);B((dx+4)*k,y-6,z,6,3,1.1f,Blush);}
                Smile(y-7,z);
            }
            switch(skin)
            {
                case 6: // breakfast radio host
                    B(0,27,0,56,52,36,0xb45624);
                    B(0,48,0,65,21,37,0xc5652d);
                    B(0,59,0,51,7,36,0xe68c36);
                    B(0,26,18,49,43,3,0xffcf76);
                    B(0,47,18,57,16,3,0xffcf76);
                    B(0,55,18,43,7,3,0xffcf76);
                    B(0,29,20,44,40,2,0xffe6a3);
                    B(0,47,20,51,11,2,0xffe6a3);
                    B(0,53,20,38,5,2,0xffe6a3);
                    Face(29,21.6f);
                    for(int i=0;i<8;i++)B((i%2*2-1)*(5+i*2),i%3==0?13:43+i%4*2,21.3f,2+i%3,2,.8f,0xe9aa52);
                    B(0,65,-3,58,4,9,Ink);
                    for(int k=-1;k<=1;k+=2){
                        R(k*27,65,-3,k*36,55,-3,4,Ink);B(36*k,45,-3,4,22,8,Ink);
                        B(32*k,29,0,10,23,23,Ink);B(38*k,29,0,7,19,19,0xf63839);
                        B(42*k,29,0,2,11,11,Snow);
                    }
                    R(-33,24,7,-24,14,24,2.6f,Ink);R(-24,14,24,-13,14,25,2.6f,Ink);
                    B(-11,14,25,8,5,5,Ink);
                    break;
                case 7:
                    Round(51,48,43,0xc97848);
                    B(0,23,21,46,31,3,0xf3995d);B(0,39,0,54,15,51,0x6a3645);
                    B(0,47,0,62,7,59,0xc75f26);B(0,55,0,52,12,48,0xe8852a);
                    B(0,60,0,38,9,35,Gold);B(0,54,25,19,18,9,0x453850);
                    B(0,54,30,13,12,3,0xffed87,255);
                    B(0,28,0,55,11,47,0x48386a);B(0,28,24,44,5,6,Ink);
                    for(int k=-1;k<=1;k+=2){
                        B(13*k,28,27,23,20,7,0x432255);B(13*k,28,31,18,15,2,0x8951cd);
                        B(13*k+4,30,32.4f,3,8,1,0xe9caff,150);Eye(12*k,27,33,.82f);
                    }
                    Smile(13,23);
                    break;
                case 8:
                    for(int k=-1;k<=1;k+=2){
                        B(22*k,49,-2,19,21,15,0x82333a);B(24*k,59,-2,12,9,14,0x82333a);
                        B(22*k,52,6,12,13,2,0xffdfb2);
                    }
                    Round(59,50,45,0xc34a2b);
                    B(0,18,21,43,23,5,0xe86a34);
                    for(int k=-1;k<=1;k+=2){
                        B(k*22,18,22,15,13,6,Snow);B(k*18,23,23,9,13,5,Snow);
                        B(k*13,34,23,10,4,4,Snow);Eye(12*k,26,26);
                        R(k*8,22,26,k*12,13,26,4,0x672b27);
                    }
                    B(0,14,26,18,14,6,0xffe5b7);B(0,19,30,8,5,3,Ink);Smile(12,30);
                    B(0,42,0,62,9,49,0x1eb6a1);B(0,42,25,8,8,2,Gold);
                    R(-27,41,-14,-44,32+wave*3,-19,7,0x18a68f);
                    R(-26,40,-14,-37,22+wave*3,-12,6,Gold);
                    break;
                case 9:
                    Round(65,49,38,0x1abdb6);B(0,24,19,53,35,3,0xb5ffdf);
                    B(0,45,0,38,12,16,Ink);B(0,54,0,31,14,10,0x9f60ed);
                    B(0,56,5.5f,20,6,1,0xffcc48);
                    for(int k=-1;k<=1;k+=2){
                        Eye(k*10,29,21);
                        B(32*k,17,0,6,18,32,0x196581);
                    }
                    B(17,14,21,12,4,3,Ink);B(17,14,21,4,12,3,Ink);
                    B(-14,12,21,5,5,3,0xe74067);B(-21,17,21,5,5,3,Gold);
                    Smile(18,21);break;
                case 10:
                    Round(63,38,45,0xf24b36);B(0,12,22,40,13,4,0xff9a52);Smile(14,25);
                    for(int k=-1;k<=1;k+=2){
                        R(k*13,31,6,k*19,53+wave*k,8,8,0xcd3433);
                        B(k*19,53+wave*k,9,19,20,17,Snow);Eye(k*19,53+wave*k,18,1.2f);
                        B(k*19,24,22,9,4,3,0xff9473);R(26*k,14,0,39*k,24,5,6,0xc13939);
                        B(39*k,29,5,14,14,15,0xfc6546);B(44*k,38,3,6,12,9,0xf64930);
                        B(34*k,37,7,5,9,9,0xf64930);
                    }
                    break;
                case 11:
                    B(0,29,0,63,52,45,0x6a488b);B(0,29,22,60,48,7,0xcda6ef);
                    B(4,29,26,46,40,4,0x452a64);B(4,29,28,42,34,3,0x182439);
                    for(int k=-1;k<=1;k+=2){
                        Eye(4+k*10,31,30,.97f,Mint);B(-24,29+10*k,27,6,7,3,k>0?Gold:0xff6776);
                        R(0,52,0,k*19,68+k*wave,0,2,Ink);B(k*19,68+k*wave,0,5,5,5,Mint,140);
                    }
                    Smile(22,30,Mint);
                    for(int i=0;i<4;i++)B(32,22+i*5,1,2,2,24,Ink);
                    break;
                case 12:
                    Round(48,41,40,0xffd69a);Face(22,20.5f,10);
                    B(0,40,0,77,8,65,0xffb051);B(0,48,0,71,13,60,0xdb4339);
                    B(0,57,0,55,12,49,0xf65830);B(0,64,0,38,6,36,0xf65830);
                    B(5,57,25,13,9,2,Snow);B(-21,47,30,9,7,2,Snow);B(25,49,30,8,7,2,Snow);
                    B(35,47,6,3,9,12,Snow);B(-35,47,6,3,9,12,Snow);
                    R(8,63,3,16,73,3,5,0x396b47);B(21,73,3,13,5,8,0xa0e947);break;
                case 13:
                    Round(56,50,45,0x4b647b);B(0,25,22,43,33,3,0x7793a3);
                    B(0,27,25,31,29,6,Ink);B(0,27,29,25,23,5,0xf4af2a);
                    B(0,27,32,20,18,2,0x1e363e);Eye(wave*3,27,33,1.45f,Mint);
                    B(0,7,23,21,3,2,Ink);B(0,53,0,7,16,7,Ink);B(0,63,0,11,10,10,0xff4930,180);
                    for(int k=-1;k<=1;k+=2){
                        B(k*29,25,0,9,22,25,0xff9d24);B(k*34,25,0,5,13,16,0x465364);
                        for(int t=-1;t<=1;t+=2)B(k*20,25+16*t,24,4,4,2,Snow);
                    }
                    break;
                case 14:
                    Round(66,52,47,0xe86b23);
                    B(0,26,0,16,55,54,0xff932d);
                    for(int k=-1;k<=1;k+=2){
                        B(k*15,26,0,15,50,51,0xff8024);B(k*14,31,26,12,12,3,Ink);
                        B(k*14,31,28,6,7*blink,2,0xffe75f,200);
                        R(k*10,41,27,k*19,44,26,3,Ink);
                    }
                    B(0,16,28,29,7,3,Ink);B(0,15,30,24,3,2,Gold,160);
                    B(6,18,31,5,4,1,Ink);B(-4,14,31,5,4,1,Ink);
                    R(0,48,0,6,67,-3,9,0x5a6b27);B(-8,57,5,19,5,11,0x83a635);break;
                case 15:
                    Round(58,45,43,0xffadbc);B(0,15,21,41,18,3,0xffd4bd);Face(24,23,13);
                    for(int k=-1;k<=1;k+=2)for(int t=-1;t<=1;t++){
                        float y=27+t*18+k*wave*2;
                        R(k*23,22+t*8,0,k*(43-5*t*t),y,1,5,0xda486e);
                        B(k*(43-5*t*t),y,1,8,10,10,0xff6483);
                        B(k*(43-5*t*t),y+5,1,4,6,6,0xff9cb2);
                    }
                    B(0,45,-6,9,6,20,0xff7396);break;
                case 16:
                    Round(56,49,45,0xbae9ff);B(0,24,22,40,30,4,0x568ecd);
                    for(int k=-1;k<=1;k+=2){
                        B(26*k,23,2,22,27,38,0xe3fbff);B(19*k,38,2,16,20,36,0xd3f7ff);
                        Eye(10*k,27,25,.99f,Snow);B(0,61+wave*2,18*k,51,4,4,Gold,185);
                        B(k*24,61+wave*2,0,4,4,36,Gold,185);
                    }
                    Smile(17,25,Snow);B(0,47,0,26,13,40,Snow);
                    B(0,64+wave*2,18,8,8,6,0xfff275,200);break;
                case 17:
                    Round(56,49,48,0xa761cc);
                    for(int k=-1;k<=1;k+=2){
                        R(19*k,40,0,27*k,63,-7,11,0xf4b954);B(27*k,65,-7,7,8,7,0xffdc87);
                        R(24*k,23,-4,40*k,42,-7,11,0x793f98);Eye(13*k,30,25);
                        R(9*k,39,25,17*k,41,25,3,Ink);
                    }
                    B(0,14,26,37,19,20,0xd785de);B(0,11,36,24,3,2,Ink);
                    for(int k=-1;k<=1;k+=2){
                        B(9*k,20,36,5,3,3,0x6d347a);B(9*k,9,37,4,6,2,Snow);
                    }
                    for(int i=0;i<3;i++)B(0,51,-i*9,8,8-i,8,0xee6961);break;
            }
        }

        void Outfit(Geometry g,int skin,float bob,bool first,ref int dark,ref int boot,ref int trim)
        {
            int id=skin-6;
            dark=Coats[skin];boot=0x34304b;
            const int milk=0xfff2d3,blue=0x20344e,gold=0xffbc36;
            void B(float x,float y,float w,float h,int c,float z=18)=>g.Box(x*.01f,y*.01f+bob,z*.01f,w*.01f,h*.01f,.025f,c);
            void Band(int k,int c)=>g.Rod(new V(k*.156f,1.24f+bob,.18f),new V(-k*.153f,.866f+bob,.18f),.054f,c);
            void Pin(int c,int inner){
                B(0,106,17,17,c,21);B(0,106,10,10,inner,23);
            }
            switch(id)
            {
                case 0:
                    dark=0x384459;boot=0x894637;B(0,100,33,32,milk);
                    B(0,95,21,11,0xeeb26c,20);
                    for(int k=-1;k<=1;k+=2){B(k*13,119,5,16,milk);B(k*6,117,10,7,0xa42032,21);}
                    B(0,117,5,5,gold,23);break;
                case 1:
                    dark=blue;trim=gold;B(0,105,4,40,blue);
                    for(int k=-1;k<=1;k+=2){B(k*14,106,5,41,0xe17a29);B(k*14,110,7,5,gold,20);}
                    break;
                case 2:
                    dark=0x1e4350;boot=0x962d32;trim=gold;Band(1,milk);B(11,112,9,9,gold,23);
                    B(0,87,46,5,0xce4038,21);B(-15,82,6,17,boot,23);break;
                case 3:
                    dark=0x483663;trim=0xad85ff;B(0,106,30,20,blue);B(7,106,10,3,milk,20);
                    B(7,106,3,10,milk,20);B(-5,104,4,4,gold,20);B(-10,108,4,4,0xff6262,20);break;
                case 4:
                    dark=blue;B(0,113,19,25,milk);B(0,105,6,27,0xec4343,20);
                    for(int k=-1;k<=1;k+=2)B(12*k,94,5,5,gold);break;
                case 5:dark=0x543869;trim=0x6dffe4;B(0,107,3,40,milk);Pin(blue,trim);break;
                case 6:dark=0x36443c;boot=0x773f32;Band(-1,boot);B(0,120,45,10,0xfbad3c,21);
                    B(13,114,8,18,0xed7139,23);break;
                case 7:dark=0x394455;trim=gold;B(0,108,32,23,dark);
                    for(int i=0;i<3;i++)B(9-i*9,108,5,14,i==2?gold:0x5bf7c5,20);break;
                case 8:dark=blue;trim=gold;Band(1,0x85ae56);Pin(0x592c31,0xffbb27);break;
                case 9:dark=0x38386d;trim=0xff8da4;B(0,107,23,31,0xdedffb);B(0,118,44,7,trim,21);
                    B(-12,108,7,22,trim,22);break;
                case 10:dark=0x28406f;boot=0x3e529a;trim=gold;B(0,104,3,40,milk);Pin(gold,milk);break;
                case 11:
                    dark=0x5e366e;trim=0xffbc6d;for(int i=0;i<4;i++)B(0,91+i*9,20+i*2,7,trim);
                    if(!first)for(int k=-1;k<=1;k+=2){
                        g.Rod(new V(.11f*k,.87f,-.31f),new V(.5f*k,1.28f,-.38f),.065f,dark);
                        for(int i=0;i<4;i++)g.Box((.25f+i*.069f)*k,1.022f+i*.045f,-.35f,.078f,.21f-i*.031f,.044f,0xcd71cb);
                    }
                    break;
            }
        }
    }
}
