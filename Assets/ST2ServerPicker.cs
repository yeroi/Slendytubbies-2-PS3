using UnityEngine;
using System;
public class ST2ServerPicker:MonoBehaviour{
    static ST2ServerPicker active;
    static int closed=-1;
    public static bool Active {get{return active!=null||closed==Time.frameCount;}}
    ServerSelect catalog;
    GameObject hidden;
    int row,opened;
    Vector3 pointer;
    GUIStyle text;
    bool custom,loading,spanish,legacy;
    string id="",error="";
    void Awake(){
        active=this;
        pointer=Input.mousePosition;
        opened=Time.frameCount;
        hidden=GetComponent<Menu2Root>().show;
        if(hidden && hidden!=gameObject)hidden.SetActive(false);
        catalog=GetComponent<ServerSelect>();
        spanish=PlayerPrefs.GetInt("language")==1;
        id=PlayerPrefs.GetString("SL2Custom","");
    }
    void OnDestroy(){if(hidden&&hidden!=gameObject)hidden.SetActive(true);if(active==this)active=null;}
    void Back(){
        error="";
        if(custom){custom=false;opened=Time.frameCount;return;}
        if(legacy){legacy=false;row=1;opened=Time.frameCount;return;}
        closed=Time.frameCount;Destroy(this);
    }
    void Update(){
        if(loading||Time.frameCount<=opened)return;
        if(!custom){
            row=ConsolePad.Wrap(row+ConsolePad.Y,legacy?2:3);
            if(ConsolePad.Accept){Pick(row);return;}
        }
        if(Input.GetKeyDown(KeyCode.Escape)||Input.GetKeyDown(KeyCode.Joystick1Button1)||(!custom&&ConsolePad.Back))Back();
    }
    public static string CheckId(string s){
        try{var g=new Guid(s.Trim());return g==Guid.Empty?"":g.ToString("D");}
        catch(Exception){return "";}
    }
    public string Server(int i){
        if(!catalog||catalog.Servers==null||i<0||i>=catalog.Servers.Count||catalog.Servers[i]==null)return "";
        return CheckId(catalog.Servers[i].serverID);
    }
    void Join(string app){
        app=CheckId(app);
        if(app==""){error=spanish?"App ID de Photon incorrecto":"Invalid Photon App ID";return;}
        if(!Application.CanStreamedLevelBeLoaded("Lobby")){error="Lobby unavailable";return;}
        if(custom)PlayerPrefs.SetString("SL2Custom",app);
        PlayerPrefs.SetInt("customserver",0);
        PlayerPrefs.SetString("appid",app);
        PhotonNetwork.offlineMode=false;
        loading=true;Application.LoadLevelAsync("Lobby");
    }
    void Pick(int i){
        if(legacy){Join(Server(i));return;}
        if(i==0){Join(UsbOptions.Read().AppId);return;}
        if(i==1){legacy=true;row=0;opened=Time.frameCount;return;}
        custom=true;error="";
        if(id==""){var cfg=UsbOptions.Read();if(cfg.AppId!=UsbOptions.DefaultId)id=cfg.AppId;}
    }
    void Box(Rect r,Color c){GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=Color.white;}
    void OnGUI(){
        GUI.depth=-100;
        var col=GUI.color;var matrix=GUI.matrix;
        var scale=Mathf.Min(Screen.width/960f,Screen.height/540f);
        GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-960*scale)*.5f,(Screen.height-540*scale)*.5f,0),Quaternion.identity,Vector3.one*scale);
        GUI.color=Color.white;
        if(text==null){text=new GUIStyle(GUI.skin.label);text.fontSize=16;text.fontStyle=FontStyle.Bold;text.alignment=TextAnchor.MiddleCenter;text.normal.textColor=Color.white;}
        if(!loading){
            Rect back=new Rect(15,26,121,34);
            Box(back,new Color(.01f,.02f,.02f,.65f));
            DS3Hints.Row(back,spanish?"Circle:Volver":"Circle:Back",14);
            if(PadPointer.Button(back,"",GUIStyle.none))Back();
        }
        if(loading)GUI.Label(new Rect(300,238,360,48),spanish?"Conectando...":"Connecting...",text);
        else if(!custom){
            Box(new Rect(345,166,270,218),new Color(.024f,.03f,.032f,.69f));
            text.fontSize=13;text.fontStyle=FontStyle.Normal;text.normal.textColor=new Color(.8f,.83f,.83f);
            GUI.Label(new Rect(347,167,266,38),spanish?"Selecciona un servidor":"Please select a server",text);
            text.fontSize=16;text.fontStyle=FontStyle.Bold;
            for(int i=0;i<(legacy?2:3);i++){
                var r=new Rect(356,206+55*i,248,53);
                if(pointer!=Input.mousePosition&&r.Contains(Event.current.mousePosition))row=i;
                if(row==i)Box(r,new Color(.055f,.23f,.33f,.98f));
                text.normal.textColor=Color.white;
                string label=legacy?(spanish?"Servidor #":"Server #")+(i+1):i==0?"SL2   /   PC + PS3":i==1?(spanish?"Servidores PC v2.2":"PC v2.2 servers"):"Custom";
                if(PadPointer.Button(r,label,text)){Pick(i);break;}
            }
            pointer=Input.mousePosition;
            DS3Hints.Row(new Rect(345,389,270,32),spanish?"Dpad:Mover|Cross:Elegir":"Dpad:Move|Cross:Select",15);
        }else{
            Box(new Rect(261,161,438,225),new Color(.015f,.023f,.025f,.94f));
            GUILayout.BeginArea(new Rect(275,167,410,214));
            text.fontSize=17;text.normal.textColor=Color.white;
            GUILayout.Label("Custom  /  Photon App ID",text,GUILayout.Height(32));
            AnniversaryPad.Begin(72);
            id=AnniversaryPad.Field(id,36,GUILayout.Height(35));
            GUILayout.Space(44);
            if(AnniversaryPad.Row(spanish?"Conectar":"Connect",GUILayout.Height(40)))Join(id);
            if(AnniversaryPad.Row(spanish?"Borrar ID":"Clear ID",GUILayout.Height(36)))id="";
            AnniversaryPad.End();GUILayout.EndArea();
            DS3Hints.Row(new Rect(273,243,414,34),spanish?"Cross:Añadir|Dpad:Cambiar|Square:Borrar":"Cross:Add|Dpad:Change|Square:Delete",14);
        }
        if(error!="")GUI.Label(new Rect(200,425,560,39),error,text);
        GUI.matrix=matrix;GUI.color=col;
    }
}
