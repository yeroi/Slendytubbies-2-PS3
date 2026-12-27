using UnityEngine;
public static class AnniversaryPad {
    static int choice, index, length, consumed, frame, lastPage=-1;
    public static bool Return {get{return ConsolePad.Back||Input.GetKeyDown(KeyCode.Escape);}}
    public static void Begin(int page){
        index=0;
        if(page!=lastPage){choice=0;lastPage=page;consumed=Time.frameCount;}
        if(frame==Time.frameCount)return;
        frame=Time.frameCount;
        int direction=ConsolePad.Y!=0?ConsolePad.Y:page>=10?0:ConsolePad.X;
        if(length>0)choice=ConsolePad.Wrap(choice+direction,length);
    }
    public static void End(){length=index;if(choice>=length)choice=0;}
    static bool Press(bool focus){
        if(!focus||!GUI.enabled||Event.current.type!=EventType.Repaint||consumed==Time.frameCount||!ConsolePad.Accept)return false;
        consumed=Time.frameCount;return true;
    }
    static void Mark(Rect r){
        if(Event.current.type!=EventType.Repaint)return;
        Color col=GUI.color;GUI.color=new Color(.94f,.13f,.10f);
        GUI.DrawTexture(new Rect(r.x,r.y,r.width,3),Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(r.x,r.yMax-3,r.width,3),Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(r.x,r.y,3,r.height),Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(r.xMax-3,r.y,3,r.height),Texture2D.whiteTexture);GUI.color=col;
    }
    public static bool Button(Rect rect,string text){return Draw(rect,new GUIContent(text));}
    public static bool Button(Rect rect,Texture texture){return Draw(rect,new GUIContent(texture));}
    static bool Draw(Rect rect,GUIContent content){
        bool focus=index++==choice;
        bool click=GUI.Button(rect,content);
        if(focus)Mark(rect);
        return click||Press(focus);
    }
    public static bool Row(string text,params GUILayoutOption[] opts){
        bool focus=index++==choice;
        bool click=GUILayout.Button(text,opts);
        if(focus)Mark(GUILayoutUtility.GetLastRect());
        return click||Press(focus);
    }
    public static bool Toggle(bool value,string text){
        bool focus=index++==choice;
        bool next=GUILayout.Toggle(value,text);
        if(focus)Mark(GUILayoutUtility.GetLastRect());
        return Press(focus)?!value:next;
    }
    public static string Field(string value,int limit,params GUILayoutOption[] opts){
        bool focus=index++==choice;
        string next=GUILayout.TextField(value,limit,opts);
        if(focus)Mark(GUILayoutUtility.GetLastRect());
        if(focus&&Event.current.type==EventType.Repaint&&consumed!=Time.frameCount){
            if(Input.GetKeyDown(KeyCode.Joystick1Button2)&&next.Length>0){next=next.Substring(0,next.Length-1);consumed=Time.frameCount;}
            if(Press(focus)&&next.Length<limit)next+="A";
            if(next.Length!=0&&ConsolePad.X!=0&&edited!=Time.frameCount){
                const string keys="ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-_ ";
                int i=keys.IndexOf(char.ToUpperInvariant(next[next.Length-1]));
                next=next.Substring(0,next.Length-1)+keys[ConsolePad.Wrap(i+ConsolePad.X,keys.Length)];
                edited=Time.frameCount;
            }
        }
        return next;
    }
    static int edited;
}
