using UnityEngine;
using System.Collections.Generic;
using V=System.Numerics.Vector3;

namespace Echo17
{
    // Attach to an empty root in the Institute scene. Resources use the Built-in pipeline.
    public sealed class Institute : MonoBehaviour
    {
        Camera view;
        Session game;
        Material surface;
        MeshFilter items,actors;
        int revision=-1;
        ScreenCanvas canvas;
        Buttons frame=new Buttons();
        AudioSource room,fx,voice;
        int tape=-1,tapeRev;
        readonly Dictionary<string,AudioClip> clips=new Dictionary<string,AudioClip>();
        float scale,ox,oy;
        bool locked;
        static Vector3 Vec(V v)=>new Vector3(v.X,v.Y,v.Z);

        void Awake()
        {
            Application.targetFrameRate=90;
            QualitySettings.vSyncCount=1;
            game=new Session(Application.persistentDataPath);
            game.LoadHeads(Resources.Load<TextAsset>("Heads").bytes);
            game.openFolder=dir=>Application.OpenURL(new System.Uri(dir+System.IO.Path.DirectorySeparatorChar).AbsoluteUri);
            voice=gameObject.AddComponent<AudioSource>();voice.playOnAwake=false;
            view=new GameObject("Взгляд").AddComponent<Camera>();
            view.tag="MainCamera";view.nearClipPlane=.045f;view.farClipPlane=85;
            view.clearFlags=CameraClearFlags.SolidColor;view.backgroundColor=new Color(.085f,.15f,.175f);
            view.gameObject.AddComponent<AudioListener>();
            room=gameObject.AddComponent<AudioSource>();fx=gameObject.AddComponent<AudioSource>();
            room.clip=Resources.Load<AudioClip>("hall");room.loop=true;room.volume=.59f;room.Play();
            foreach(string id in new[]{"step","click","paper","pass","gate","fail","end"})
                clips[id]=Resources.Load<AudioClip>(id);
            game.sound=id=>{if(clips[id]!=null)fx.PlayOneShot(clips[id],.68f);};
            surface=new Material(Resources.Load<Shader>("Signal"));
            var tex=Resources.Load<Texture2D>("Campus");tex.anisoLevel=4;
            surface.mainTexture=tex;
            Make("Корпус",game.world.shell);
            items=Make("Записки и ворота",game.world.Items(game.Visible));revision=game.Visible;
            actors=Make("Персонажи",game.Actors());canvas=new ScreenCanvas();
        }
        MeshFilter Make(string label,Geometry data)
        {
            var obj=new GameObject(label);obj.transform.SetParent(transform,false);
            var filter=obj.AddComponent<MeshFilter>();obj.AddComponent<MeshRenderer>().sharedMaterial=surface;
            filter.sharedMesh=Build(data);return filter;
        }
        static Mesh Build(Geometry g)
        {
            int m=g.verts.Count;
            var mesh=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
            var p=new Vector3[m];var n=new Vector3[m];var uv=new Vector2[m];var colors=new Color32[m];
            var indices=new int[m/4*6];int t=0;
            for(int i=0;i<m;i++)
            {
                var a=g.verts[i];p[i]=Vec(a.p);n[i]=Vec(a.n);uv[i]=new Vector2(a.u,a.v);
                colors[i]=new Color32((byte)(a.rgb>>16),(byte)(a.rgb>>8),(byte)a.rgb,(byte)a.glow);
                if(i%4==0)
                {
                    indices[t++]=i;indices[t++]=i+1;indices[t++]=i+2;
                    indices[t++]=i;indices[t++]=i+2;indices[t++]=i+3;
                }
            }
            mesh.vertices=p;mesh.normals=n;mesh.colors32=colors;mesh.uv=uv;
            mesh.triangles=indices;mesh.RecalculateBounds();mesh.UploadMeshData(true);return mesh;
        }
        static bool Key(KeyCode c)=>Input.GetKey(c);
        static bool Down(KeyCode c)=>Input.GetKeyDown(c);
        void Update()
        {
            int w=Screen.width,h=Screen.height;if(w==0||h==0)return;
            scale=Mathf.Min(w/1280f,h/720f);ox=(w-scale*1280)/2;oy=(h-scale*720)/2;
            bool ctrl=Key(KeyCode.LeftControl)||Key(KeyCode.RightControl)||Key(KeyCode.LeftCommand)||Key(KeyCode.RightCommand);
            bool shift=Key(KeyCode.LeftShift)||Key(KeyCode.RightShift);
            bool enter=Down(KeyCode.Return)||Down(KeyCode.KeypadEnter);
            frame=new Buttons{
                jump=Down(KeyCode.Space),crouch=Key(KeyCode.C),fast=shift,e=Down(KeyCode.E),f=Down(KeyCode.F),j=Down(KeyCode.J),esc=Down(KeyCode.Escape),
                left=Down(KeyCode.LeftArrow),right=Down(KeyCode.RightArrow),up=Down(KeyCode.UpArrow),down=Down(KeyCode.DownArrow),
                home=Down(KeyCode.Home),end=Down(KeyCode.End),back=Down(KeyCode.Backspace),delete=Down(KeyCode.Delete),
                enter=enter&&!ctrl,submit=enter&&ctrl,tab=Down(KeyCode.Tab),
                block=(ctrl&&(Down(KeyCode.C)||Down(KeyCode.X)||Down(KeyCode.V)||Down(KeyCode.Insert)))||
                     (shift&&(Down(KeyCode.Insert)||Down(KeyCode.Delete))),
                typed=ctrl?"":Input.inputString.Replace("\r","").Replace("\n","").Replace("\b","").Replace("\t",""),
                strafe=(Key(KeyCode.D)?1:0)-(Key(KeyCode.A)?1:0),
                move=(Key(KeyCode.W)?1:0)-(Key(KeyCode.S)?1:0),
                dx=locked?Input.GetAxisRaw("Mouse X")*.032f:0,dy=locked?Input.GetAxisRaw("Mouse Y")*.032f:0,
                mx=(Input.mousePosition.x-ox)/scale,my=(h-Input.mousePosition.y-oy)/scale,
                click=Input.GetMouseButtonDown(0)
            };
            game.Tick(Time.unscaledDeltaTime,frame);
            bool lockNow=game.Free&&Application.isFocused;
            if(locked!=lockNow||(lockNow&&Cursor.lockState!=CursorLockMode.Locked))
            {
                Cursor.lockState=lockNow?CursorLockMode.Locked:CursorLockMode.None;
                Cursor.visible=!lockNow;locked=lockNow;
            }
            room.mute=!game.audio;
            if(revision!=game.Visible)
            {
                Destroy(items.sharedMesh);items.sharedMesh=Build(game.world.Items(game.Visible));revision=game.Visible;
            }
            Destroy(actors.sharedMesh);actors.sharedMesh=Build(game.Actors());
            view.fieldOfView=70;
            view.transform.SetPositionAndRotation(Vec(game.CameraPos),Quaternion.LookRotation(Vec(game.CameraLook)));
            surface.SetVector("_Eye",Vec(game.CameraPos));surface.SetVector("_Look",Vec(game.CameraLook));
            surface.SetFloat("_Now",game.clock);surface.SetFloat("_Torch",game.light?1:0);
            if(game.quit)
            {
                #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying=false;
                #else
                Application.Quit();
                #endif
            }
        }
        void OnGUI()
        {
            if(game==null||scale<=0)return;
            Event ev=Event.current;
            if(ev.type==EventType.ValidateCommand||ev.type==EventType.ExecuteCommand)
            {
                if(ev.commandName=="Copy"||ev.commandName=="Paste"||ev.commandName=="Cut")ev.Use();
                return;
            }
            if(ev.type!=EventType.Repaint)return;
            var old=GUI.matrix;
            GUI.matrix=Matrix4x4.TRS(new Vector3(ox,oy,0),Quaternion.identity,new Vector3(scale,scale,1));
            game.Draw(canvas,frame);
            if(tape!=game.Narration||tapeRev!=game.replay){
                voice.Stop();tape=game.Narration;tapeRev=game.replay;
                if(tape>=0){voice.clip=Resources.Load<AudioClip>("tape"+tape.ToString("00"));voice.Play();}
            }
            GUI.matrix=old;
        }
        void OnApplicationFocus(bool focus){if(!focus&&game!=null)game.FocusLost();}
        void OnApplicationQuit(){game?.Save();}
        void OnDestroy(){game?.CloseNetwork();Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}

        sealed class ScreenCanvas : Canvas2
        {
            readonly Font[] fonts={Resources.Load<Font>("DejaVuSans"),Resources.Load<Font>("DejaVuSansCondensed-Bold"),Resources.Load<Font>("DejaVuSansMono")};
            readonly Dictionary<int,GUIStyle> styles=new Dictionary<int,GUIStyle>();
            readonly GUIContent content=new GUIContent();
            GUIStyle Style(int size,int font)
            {
                int id=font*1000+size;
                if(!styles.TryGetValue(id,out var style))
                {
                    style=new GUIStyle{font=fonts[font],fontSize=size,richText=false,wordWrap=false,alignment=TextAnchor.UpperLeft};
                    styles[id]=style;
                }
                return style;
            }
            static Color32 C(int c,int a=255)=>new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,(byte)a);
            public override float Width(string t,int size,int font)
            {content.text=t;return Style(size,font).CalcSize(content).x;}
            public override void Fill(float x,float y,float w,float h,int c,int alpha=255)
            {
                var old=GUI.color;GUI.color=C(c,alpha);
                GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=old;
            }
            public override void Text(float x,float y,string t,int size,int c,int font=0)
            {
                var style=Style(size,font);style.normal.textColor=C(c);
                GUI.Label(new Rect(x,y,1450,size*1.6f),t,style);
            }
        }
    }
}
