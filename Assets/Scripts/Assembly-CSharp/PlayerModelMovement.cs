using UnityEngine;

public class PlayerModelMovement : MonoBehaviour
{
	private Vector3 oldpos;

	public Transform player;

	private void Awake()
	{
		if(!player)player=transform.root;oldpos = player.position;
	}

	Animation anim;
    string idle,walk;
    float lastMove;
    bool running;
    void Start(){
        anim=GetComponent<Animation>();if(!anim)return;
        foreach(AnimationState x in anim){
            string key=x.name.ToLowerInvariant();
            if(key=="movement"||key=="walk")walk=x.name;
            if(key.StartsWith("idle"))idle=x.name;
        }
        if(walk==null)return;
        anim.playAutomatically=false;anim[walk].wrapMode=WrapMode.Loop;Rest();
    }
    void Rest(){
        running=false;
        if(idle!=null)anim.CrossFade(idle,.08f);
        else{anim.Play(walk);anim[walk].time=0;anim.Sample();anim.Stop(walk);}
    }
    void Update(){
        if(!player||!anim||walk==null||Time.deltaTime<=0)return;
        var delta=player.position-oldpos;delta.y=0;oldpos=player.position;
        if(delta.sqrMagnitude>.04f*Time.deltaTime*Time.deltaTime && delta.sqrMagnitude<4)lastMove=Time.time+.09f;
        if(lastMove>Time.time){
            if(!running||!anim.IsPlaying(walk))anim.CrossFade(walk,.08f);
            running=true;
        }else if(running||anim.IsPlaying(walk))Rest();
    }
}
