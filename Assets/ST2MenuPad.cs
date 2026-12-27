using UnityEngine;
using System.Collections.Generic;
public class ST2MenuPad:MonoBehaviour{
 Menu2Root root;
 TextMesh logo;
 GameObject mainPanel;
 Camera sceneCam;
 int logoW,logoH;
 Vector3 initialScale;
 Texture2D lines;
 void LateUpdate(){
   if(!logo || !sceneCam || !root)return;
   var r=logo.GetComponent<Renderer>();
   r.enabled=root.show==mainPanel && !root.showwelcome;
   if(!r.enabled || (Screen.width==logoW && Screen.height==logoH))return;
   logoW=Screen.width;logoH=Screen.height;
   float aspect=(float)logoW/Mathf.Max(1,logoH);
   float horizontal=Mathf.Min(1,aspect/1.76f);
   var p=mainPanel.transform.position;
   p.x=-3.9f*horizontal;mainPanel.transform.position=p;
   mainPanel.transform.localScale=new Vector3(initialScale.x*horizontal,initialScale.y,initialScale.z);
   Transform t=logo.transform;
   t.rotation=sceneCam.transform.rotation;
   t.position=sceneCam.ViewportToWorldPoint(new Vector3(.51f,.855f,2));
   t.localScale=Vector3.one;
   float width=(sceneCam.ViewportToWorldPoint(new Vector3(.68f,.84f,2))-sceneCam.ViewportToWorldPoint(new Vector3(.16f,.84f,2))).magnitude;
   float h=(sceneCam.ViewportToWorldPoint(new Vector3(.37f,.93f,2))-sceneCam.ViewportToWorldPoint(new Vector3(.37f,.81f,2))).magnitude;
   if(r.bounds.size.x>.001f)t.localScale*=Mathf.Min(width/r.bounds.size.x,h/Mathf.Max(.001f,r.bounds.size.y));
   else logoW=0;
 }
 GameObject shown;
 int focus;
 readonly List<Menu2ChangeMenu> rows=new List<Menu2ChangeMenu>();
 void Start(){
  root=GetComponent<Menu2Root>();
  mainPanel=root.show;
  initialScale=mainPanel.transform.localScale;
  lines=new Texture2D(1,3,TextureFormat.RGBA32,false);
  lines.SetPixels(new[]{new Color(0,0,0,.14f),new Color(.06f,.33f,.2f,.04f),Color.clear});
  lines.wrapMode=TextureWrapMode.Repeat;lines.filterMode=FilterMode.Point;lines.Apply();
  RenderSettings.ambientLight+=new Color(.018f,.05f,.046f,0);
  foreach(var camera in Camera.allCameras)if(!camera.orthographic && (camera.cullingMask&1)!=0)sceneCam=camera;
  var title=GameObject.Find("Title2");
  if(sceneCam)sceneCam.gameObject.AddComponent<ST2MenuLight>();
  if(title && sceneCam){
    logo=title.GetComponent<TextMesh>();
    if(logo){
      logo.transform.SetParent(null);logo.anchor=TextAnchor.MiddleCenter;
      logo.fontSize=92;logo.color=new Color(1f,.075f,.038f);
      foreach(var button in mainPanel.GetComponentsInChildren<Menu2ChangeMenu>()){button.transform.localPosition-=Vector3.up*2.83f;button.overColor=new Color(.39f,.94f,1f);}
    }
  }
  foreach(var r in FindObjectsOfType<Renderer>()){
     if(!r.sharedMaterial || !r.sharedMaterial.HasProperty("_Color"))continue;
     var n=r.sharedMaterial.name.ToLowerInvariant();
     if(n=="yellow"||n=="headfur"||n.Contains("green")||n.Contains("fur"))r.material.color=new Color(.50f,.65f,.51f);
  }
  int fixedCount=0;
  foreach(GameObject panel in root.menus){
    if(!panel)continue;
    foreach(var label in panel.GetComponentsInChildren<TextMesh>(true))Repair(label);
  }
  foreach(var label in FindObjectsOfType<TextMesh>()){Repair(label);fixedCount++;}
  foreach(var light in FindObjectsOfType<Light>())if(light.type==LightType.Point)light.intensity=Mathf.Min(light.intensity,1.85f);
  foreach(var cam in Camera.allCameras){
    cam.hdr=false;
    foreach(var fx in cam.GetComponents<MonoBehaviour>())if(fx&&fx.GetType().Name.ToLowerInvariant().Contains("bloom"))fx.enabled=false;
  }
  Debug.Log("ST2 labels "+fixedCount);
 }
 static void Repair(TextMesh label){
  if(!label||!label.font)return;
  var r=label.GetComponent<Renderer>();if(!r)return;
  if(label.font.dynamic)label.font.RequestCharactersInTexture(label.text,Mathf.Max(1,label.fontSize),label.fontStyle);
  if(label.font.material)r.sharedMaterial=label.font.material;
 }
 void Update(){
  if(ST2ServerPicker.Active||!root || !root.show)return;
  if(root.showwelcome){if(ConsolePad.Accept)root.showwelcome=false;return;}
  if(AnniversaryPad.Return){root.GetComponent<ServerSelect>().enabled=false;root.GetComponent<Login>().enabled=false;root.Show("Main Menu");return;}
  if(shown!=root.show){
   shown=root.show;rows.Clear();focus=0;
   foreach(var row in shown.GetComponentsInChildren<Menu2ChangeMenu>()) if(row.enabled)rows.Add(row);
   rows.Sort(delegate(Menu2ChangeMenu a,Menu2ChangeMenu b){
     return Mathf.Abs(a.transform.position.y-b.transform.position.y)<.01f?a.transform.position.x.CompareTo(b.transform.position.x):b.transform.position.y.CompareTo(a.transform.position.y);
   });
   for(int i=0;i<rows.Count;i++)if(rows[i].menu=="Play")focus=i;
  }
  if(rows.Count==0)return;
  int step=ConsolePad.Y!=0?ConsolePad.Y:ConsolePad.X;
  if(step!=0){rows[focus].SendMessage("OnMouseExit");focus=ConsolePad.Wrap(focus+step,rows.Count);}
  var r=rows[focus];
  if(r.GetComponent<Renderer>()&&(!r.loadmap||r.preview))r.SendMessage("OnMouseOver");
  if(ConsolePad.Accept){
   if(r.menu=="Quit"){Application.Quit();return;}
   r.SendMessage("OnMouseDown");
  }
 }
 void OnDestroy(){if(lines)Destroy(lines);}
 void OnGUI(){
  if(!root||root.showwelcome)return;
  if(lines)GUI.DrawTextureWithTexCoords(new Rect(0,0,Screen.width,Screen.height),lines,new Rect(0,0,1,Screen.height/3f));
  if(!shown||rows.Count==0||ST2ServerPicker.Active)return;
  bool es=PlayerPrefs.GetInt("language")==1;
  float width=Mathf.Min(300,Screen.width-324);
  if(width<170)return;
  Rect strip=new Rect(12,Screen.height-43,width,33);
  GUI.color=new Color(0,0,0,.75f);GUI.DrawTexture(strip,Texture2D.whiteTexture);GUI.color=Color.white;
  DS3Hints.Row(strip,es?"Cross:Elegir|Circle:Volver":"Cross:Select|Circle:Back",15);
 }
}
