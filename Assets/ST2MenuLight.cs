using UnityEngine;
public class ST2MenuLight:MonoBehaviour{
    Material mat;
    Camera cam;
    Renderer television;
    void Start(){
        cam=GetComponent<Camera>();
        Shader fx=Resources.Load<Shader>("ST2MenuLight");
        if(!fx||!fx.isSupported||!SystemInfo.supportsImageEffects){enabled=false;return;}
        mat=new Material(fx);
        foreach(var r in FindObjectsOfType<Renderer>()){
            if(r.sharedMaterial&&r.sharedMaterial.name.StartsWith("ScaryClip")){television=r;break;}
        }
    }
    void OnRenderImage(RenderTexture src,RenderTexture dst){
        if(!mat){Graphics.Blit(src,dst);return;}
        var p=television?cam.WorldToViewportPoint(television.bounds.center):new Vector3(.84f,.52f,1);
        mat.SetVector("_TV",new Vector4(p.x,p.y,cam.aspect,0));
        Graphics.Blit(src,dst,mat);
    }
    void OnDestroy(){if(mat)Destroy(mat);}
}