using UnityEngine;

public class SL2Viewfinder:MonoBehaviour{
    Camera eye,feed;
    Material lcd;
    MeshRenderer screen;
    Transform rig;
    Vector3 rest,offset;
    RenderTexture live;
    float next,normal,near,blend,zoomFov=60;
    bool raised;
    AudioSource motor,click;
    void CameraSound(){
        var clip=Resources.Load<AudioClip>("SL2Zoom");
        if(!clip){Debug.LogWarning("SL2 zoom audio missing");return;}
        motor=gameObject.AddComponent<AudioSource>();click=gameObject.AddComponent<AudioSource>();
        motor.playOnAwake=click.playOnAwake=false;
        motor.spatialBlend=click.spatialBlend=0;
        motor.loop=true;motor.clip=clip;motor.volume=.44f;click.volume=.38f;
    }
    void StopMotor(){if(motor&&motor.isPlaying)motor.Stop();}
    void OnDisable(){StopMotor();if(click)click.Stop();}
    readonly System.Collections.Generic.List<Material> housing=new System.Collections.Generic.List<Material>();
    readonly System.Collections.Generic.List<Color> tint=new System.Collections.Generic.List<Color>();
    void Start(){
        foreach(var c in GetComponentsInChildren<Camera>())if(c.enabled&&!c.targetTexture&&c.GetComponent<CheckCamSettings>())eye=c;
        foreach(var r in GetComponentsInChildren<MeshRenderer>()){
            if(r.enabled&&r.sharedMaterial&&r.sharedMaterial.name.StartsWith("screen")){screen=r;break;}
        }
        if(!eye||!screen){enabled=false;return;}
        CameraSound();normal=eye.fieldOfView;near=eye.nearClipPlane;
        rig=screen.transform.parent;rest=rig.localPosition;
        foreach(var part in rig.GetComponentsInChildren<MeshRenderer>()){
            if(part==screen||!part.sharedMaterial||!part.sharedMaterial.HasProperty("_Color"))continue;
            var m=part.material;housing.Add(m);tint.Add(m.color);
        }
        offset=rig.InverseTransformPoint(screen.bounds.center);
        var shader=Resources.Load<Shader>("SL2Night");
        if(!shader||!shader.isSupported)shader=Shader.Find("Unlit/Texture");
        if(!shader){enabled=false;return;}
        lcd=new Material(shader);
        live=new RenderTexture(320,208,16,RenderTextureFormat.Default);
        live.hideFlags=HideFlags.DontSave;live.wrapMode=TextureWrapMode.Clamp;
        lcd.mainTexture=live;screen.sharedMaterial=lcd;
        var obj=new GameObject("SL2 LCD");
        obj.transform.SetParent(eye.transform,false);
        feed=obj.AddComponent<Camera>();feed.enabled=false;
        feed.clearFlags=eye.clearFlags;feed.backgroundColor=eye.backgroundColor;
        feed.targetTexture=live;
        feed.cullingMask=eye.cullingMask&~((1<<9)|(1<<10)|(1<<11));
        feed.nearClipPlane=.5f;feed.farClipPlane=Mathf.Min(eye.farClipPlane,85);
        feed.renderingPath=RenderingPath.Forward;feed.hdr=false;
        feed.aspect=320f/208;feed.useOcclusionCulling=false;
    }
    void Raise(){raised=!raised;next=0;if(click&&motor){click.pitch=raised?1.38f:.86f;click.PlayOneShot(motor.clip);}}
    void LateUpdate(){
        if(!eye||!eye.enabled||!feed||!rig||ConsolePad.Blocked||Time.timeScale==0||(MultiplayerChat.SP&&MultiplayerChat.SP.isChatting)){StopMotor();return;}
        if(Input.GetMouseButtonDown(1)||ConsolePad.Vision)Raise();
        float axis=Input.GetAxisRaw("PadDpadX");
        if(Input.GetKey(KeyCode.Q)||Input.GetKey(KeyCode.LeftArrow))axis=-1;
        if(Input.GetKey(KeyCode.E)||Input.GetKey(KeyCode.RightArrow))axis=1;
        float before=zoomFov;
        if(Mathf.Abs(axis)>.45f)zoomFov=Mathf.Clamp(zoomFov-axis*30*Time.deltaTime,10,60);
        if(motor&&Mathf.Abs(before-zoomFov)>.0001f){
            motor.pitch=axis>0?1.08f:.94f;if(!motor.isPlaying)motor.Play();
        }else StopMotor();
        blend=Mathf.MoveTowards(blend,raised?1:0,4.5f*Time.deltaTime);
        float t=Mathf.SmoothStep(0,1,blend);
        float shade=Mathf.Lerp(.54f,.15f,t);
        for(int i=0;i<housing.Count;i++)if(housing[i])housing[i].color=tint[i]*new Color(shade,shade,shade,1);
        eye.fieldOfView=Mathf.Lerp(normal,24,t);eye.nearClipPlane=Mathf.Lerp(near,.045f,t);
        rig.localPosition=rest;
        // Bring the real LCD to eye level. Its height is about 18% of the normal view.
        Vector3 center=rig.TransformPoint(offset);
        float distance=Vector3.Dot(center-eye.transform.position,eye.transform.forward);
        float targetZ=distance*.18f*Mathf.Tan(normal*Mathf.Deg2Rad*.5f)/(.78f*Mathf.Tan(12*Mathf.Deg2Rad));
        Vector3 target=eye.ViewportToWorldPoint(new Vector3(.48f,.5f,targetZ));
        rig.position+=(target-center)*t;
        if(Time.unscaledTime>=next){
            next=Time.unscaledTime+(raised?1f/20f:1f/10f);
            feed.fieldOfView=zoomFov;feed.Render();
        }
    }
    void OnDestroy(){
        if(motor)Destroy(motor);if(click)Destroy(click);
        if(eye&&normal>0){eye.fieldOfView=normal;eye.nearClipPlane=near;}
        if(rig)rig.localPosition=rest;
        if(feed)Destroy(feed.gameObject);
        if(live){live.Release();Destroy(live);}
        if(lcd)Destroy(lcd);
        foreach(var m in housing)if(m)Destroy(m);
    }
}
