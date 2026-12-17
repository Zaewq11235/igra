using Raylib_cs;
using static Raylib_cs.Raylib;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;
using Echo17;
using K=Raylib_cs.KeyboardKey;
using V=System.Numerics.Vector3;

unsafe class Player:Canvas2
{
    static Color ColorOf(int rgb,int alpha=255)=>new Color((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,(byte)alpha);
    Font[] fonts=new Font[3];
    float scale,ox,oy;
    Shader shader;
    Texture2D texture;
    Material surface;
    Mesh shell,items;
    int revision=-1;
    Session game;
    bool locked=false,hasSound;
    Dictionary<string,Sound> sounds=new Dictionary<string,Sound>();
    static string Data(string file)=>Path.Combine(AppContext.BaseDirectory,"Data",file);
    public override void Fill(float x,float y,float w,float h,int c,int alpha=255)
    {
        DrawRectangleRec(new Rectangle(ox+x*scale,oy+y*scale,w*scale,h*scale),ColorOf(c,alpha));
    }
    public override float Width(string s,int size,int font)=>MeasureTextEx(fonts[font],s,size*1.10f,0).X;
    public override void Text(float x,float y,string s,int size,int c,int font=0)
    {
        DrawTextEx(fonts[font],s,new Vector2(ox+x*scale,oy+(y+size*.095f)*scale),size*scale*1.10f,0,ColorOf(c));
    }
    static V Pos(V v)=>new V(v.X,v.Y,-v.Z);
    static Mesh MeshOf(Geometry g)
    {
        int n=g.verts.Count/4*6;
        Mesh m=new Mesh();m.VertexCount=n;m.TriangleCount=n/3;
        m.AllocVertices();m.AllocNormals();m.AllocTexCoords();m.AllocColors();
        int[] pattern={0,1,2,0,2,3};
        for(int i=0;i<n;i++)
        {
            var a=g.verts[i/6*4+pattern[i%6]];
            ((V*)m.Vertices)[i]=Pos(a.p);((V*)m.Normals)[i]=a.n;
            ((Vector2*)m.TexCoords)[i]=new Vector2(a.u,a.v);
            ((Color*)m.Colors)[i]=ColorOf(a.rgb,a.glow);
        }
        UploadMesh(ref m,false);return m;
    }
    static bool Held(K k)=>IsKeyDown(k);
    static bool Down(K k)=>IsKeyPressed(k);
    static bool Repeat(K k)=>Down(k)||IsKeyPressedRepeat(k);
    Buttons Read()
    {
        Vector2 mouse=GetMousePosition(),delta=GetMouseDelta();
        bool ctrl=Held(K.LeftControl)||Held(K.RightControl)||Held(K.LeftSuper)||Held(K.RightSuper);
        bool shift=Held(K.LeftShift)||Held(K.RightShift);
        bool enter=Down(K.Enter)||Down(K.KpEnter);
        string typed="";
        for(int k=GetCharPressed();k>0;k=GetCharPressed())if(!ctrl&&k<65536)typed+=(char)k;
        return new Buttons{
            move=(Held(K.W)?1:0)-(Held(K.S)?1:0),strafe=(Held(K.D)?1:0)-(Held(K.A)?1:0),
            jump=Down(K.Space),crouch=Held(K.C),fast=shift,e=Down(K.E),f=Down(K.F),j=Down(K.J),esc=Down(K.Escape),
            dx=locked?.003f*delta.X:0,dy=locked?-.003f*delta.Y:0,
            mx=(mouse.X-ox)/scale,my=(mouse.Y-oy)/scale,click=IsMouseButtonPressed(MouseButton.Left),
            left=Repeat(K.Left),right=Repeat(K.Right),up=Repeat(K.Up),down=Repeat(K.Down),
            back=Repeat(K.Backspace),delete=Repeat(K.Delete),home=Down(K.Home),end=Down(K.End),
            enter=enter&&!ctrl,submit=ctrl&&enter,tab=Down(K.Tab),typed=typed,
            block=(shift&&(Down(K.Insert)||Down(K.Delete)))||(ctrl&&(Down(K.C)||Down(K.V)||Down(K.X)||Down(K.Insert)))
        };
    }
    void Init()
    {
        #if !TEST_CAPTURE
        SetTraceLogLevel(TraceLogLevel.Warning);
        #endif
        SetConfigFlags(ConfigFlags.ResizableWindow|ConfigFlags.VSyncHint);
        InitWindow(1280,720,"Смена 17   |   Основы алгоритмизации и программирования");
        SetWindowMinSize(960,540);SetExitKey(K.Null);SetTargetFPS(90);
        int[] chars=Enumerable.Range(32,96).Concat(Enumerable.Range(1040,64))
            .Concat("«»—–…№°→−•ёЁ×↓·".Select(c=>(int)c)).Distinct().ToArray();
        string[] names={"DejaVuSans","DejaVuSansCondensed-Bold","DejaVuSansMono"};
        for(int i=0;i<3;i++)
        {
            fonts[i]=LoadFontEx(Data(names[i]+".ttf"),i==1?86:46,chars,chars.Length);
            GenTextureMipmaps(ref fonts[i].Texture);SetTextureFilter(fonts[i].Texture,TextureFilter.Trilinear);
        }
        texture=LoadTexture(Data("Campus.png"));GenTextureMipmaps(ref texture);SetTextureFilter(texture,TextureFilter.Trilinear);
        shader=LoadShader(Path.Combine(AppContext.BaseDirectory,"Vertex.glsl"),Path.Combine(AppContext.BaseDirectory,"Fragment.glsl"));
        surface=LoadMaterialDefault();surface.Shader=shader;
        surface.Maps[0].Texture=texture;
        game=new Session(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"CampusLab","Shift17-Portable"));
        game.LoadHeads(File.ReadAllBytes(Data("Heads.bytes")));
        game.openFolder=dir=>{try{System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(dir){UseShellExecute=true});}catch(Exception){}};
        shell=MeshOf(game.world.shell);
        InitAudioDevice();hasSound=IsAudioDeviceReady();
        if(hasSound)
        {
            foreach(var name in new[]{"hall","pass","fail","step","gate","paper","click","end"})
                sounds[name]=LoadSound(Data(name+".wav"));
            SetSoundVolume(sounds["hall"],.6f);
            game.sound=name=>PlaySound(sounds[name]);
        }
    }
    int tape=-1,tapeRev;
    Sound recording;
    void Narrate()
    {
        if(!hasSound||tape==game.Narration&&tapeRev==game.replay)return;
        if(tape>=0){StopSound(recording);UnloadSound(recording);}
        tape=game.Narration;tapeRev=game.replay;
        if(tape>=0){recording=LoadSound(Data("tape"+tape.ToString("00")+".ogg"));PlaySound(recording);}
    }
    void Render(Buttons b)
    {
        if(revision!=game.Visible)
        {
            if(revision>=0)UnloadMesh(items);
            items=MeshOf(game.world.Items(game.Visible));revision=game.Visible;
        }
        Camera3D cam=new Camera3D{Position=Pos(game.CameraPos),Target=Pos(game.CameraPos+game.CameraLook),Up=V.UnitY,FovY=70,Projection=CameraProjection.Perspective};
        SetShaderValue(shader,GetShaderLocation(shader,"eye"),game.CameraPos,ShaderUniformDataType.Vec3);
        SetShaderValue(shader,GetShaderLocation(shader,"look"),game.CameraLook,ShaderUniformDataType.Vec3);
        SetShaderValue(shader,GetShaderLocation(shader,"now"),game.clock,ShaderUniformDataType.Float);
        SetShaderValue(shader,GetShaderLocation(shader,"torch"),game.light?1f:0f,ShaderUniformDataType.Float);
        BeginDrawing();ClearBackground(ColorOf(0x142329));BeginMode3D(cam);
        Rlgl.DisableBackfaceCulling();
        DrawMesh(shell,surface,Matrix4x4.Identity);DrawMesh(items,surface,Matrix4x4.Identity);
        Mesh actors=MeshOf(game.Actors());DrawMesh(actors,surface,Matrix4x4.Identity);
        Rlgl.EnableBackfaceCulling();
        EndMode3D();UnloadMesh(actors);game.Draw(this,b);Narrate();EndDrawing();
    }
    void Size()
    {
        float w=GetScreenWidth(),h=GetScreenHeight();
        scale=Math.Max(.05f,Math.Min(w/1280f,h/720f));ox=(w-scale*1280)/2;oy=(h-scale*720)/2;
    }
    void Run()
    {
        Init();Size();
        #if TEST_CAPTURE
        Capture();
        #else
        while(!WindowShouldClose()&&!game.quit)
        {
            Size();var b=Read();
            if(!IsWindowFocused()&&game.Free)game.FocusLost();
            game.Tick(Math.Min(GetFrameTime(),.1f),b);
            if(locked!=game.Free)
            {
                if(game.Free)DisableCursor();else EnableCursor();
                locked=game.Free;
            }
            if(hasSound)
            {
                SetMasterVolume(game.audio?.72f:0);
                if(!IsSoundPlaying(sounds["hall"]))PlaySound(sounds["hall"]);
            }
            Render(b);
        }
        game.Save();
        #endif
        game.CloseNetwork();if(hasSound)CloseAudioDevice();
        CloseWindow();
    }
    #if TEST_CAPTURE
    void Shot(string name)
    {
        Render(new Buttons());Render(new Buttons());TakeScreenshot(name+".png");
    }
    void Capture()
    {
        Shot("title3");game.screen=Session.View.Costume;
        for(int j=6;j<18;j++){game.avatar=j;Shot("new"+j);}game.avatar=6;
        game.screen=Session.View.Office;Shot("office3");
        game.screen=Session.View.Party;Shot("party3");
        game.screen=Session.View.Intro;Shot("intro3");
        game.screen=Session.View.Explore;Shot("hall3");
        game.eye=new V(-.1f,1.61f,1.65f);game.yaw=3.14f;game.pitch=-.16f;Shot("mirror3");
        game.pitch=-1.42f;Shot("body3");
        game.stage=132;game.Place(1);game.yaw=3.14f;game.pitch=-.083f;Shot("terrace3");
        game.eye=new V(2.84f,15.61f,6.6f);game.yaw=2.19f;Shot("studio3");
        game.stage=165;game.Place(-1);game.eye=new V(-2.87f,-12.39f,6.43f);game.yaw=-2.2f;Shot("pumps3");
        game.level=0;game.stage=0;
        game.eye=new V(-2.87f,1.61f,6.43f);game.yaw=-1.98f;game.pitch=-.11f;Shot("room3");
        game.screen=Session.View.Sheet;Shot("sheet3");
        game.stage=2;Shot("lecture3");
        game.stage=26;game.screen=Session.View.Question;Shot("quiz3");
        game.stage=195;game.screen=Session.View.Sheet;Shot("lecture96");
        game.stage=196;game.screen=Session.View.Code;Shot("lab96");
        game.stage=199;Shot("final3");
        game.screen=Session.View.Explore;game.Tick(.02f,new Buttons{j=true});Render(new Buttons{click=true,mx=554,my=622});Shot("contents3");
        game.stage=200;game.eye=new V(-.82f,1.61f,54.8f);game.yaw=.044f;
        game.screen=Session.View.Explore;Shot("exit3");
        game.screen=Session.View.Result;Shot("result3");
    }
    #endif
    static void Main()=>new Player().Run();
}
