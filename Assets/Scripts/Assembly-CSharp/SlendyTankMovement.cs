using System.Collections;
using Photon;
using UnityEngine;


public class SlendyTankMovement : Photon.MonoBehaviour
{
	public bool isskintubby;

	public Transform target;

	public NavMeshAgent agent;

	public float walkspeed = 6f;

	public float runspeed = 12f;

	public Transform model;

	public bool chase;

	public bool attack;

	private bool isattacking;

	private Vector3 oldpos;

	private void Awake()
	{
		agent = GetComponent<NavMeshAgent>();
		oldpos = base.transform.position;
	}

	private void Start()
	{
		if (PhotonNetwork.isMasterClient && GameObject.Find("Mechanics").GetComponent<Mechanics>().isversus)
		{
			base.photonView.RPC("DestoryNPC", PhotonTargets.AllBuffered);
		}
	}

	CharacterController feet;
    float next;
    string playing;
    void Update(){
        if(!photonView.isMine){if(agent)agent.enabled=false;return;}
        var tracker=GetComponent<FindPlayers>();
        if(!tracker||!tracker.target)return;
        target=tracker.target.transform;
        var pos=target.position;
        var near=target.GetComponent<NearestCustard>();
        if(!chase&&near&&near.target)pos=near.target.transform.position;
        float speed=chase?runspeed:walkspeed;
        if(agent&&agent.enabled&&agent.isOnNavMesh){
            agent.speed=speed;
            if(Time.time>=next){agent.SetDestination(pos);next=Time.time+.35f;}
        }else{
            if(!feet){
                if(agent)agent.enabled=false;
                feet=GetComponent<CharacterController>();if(!feet)feet=gameObject.AddComponent<CharacterController>();
                feet.radius=.4f;feet.height=2;feet.center=Vector3.up;
            }
            Vector3 delta=pos-transform.position;delta.y=0;
            if(delta.sqrMagnitude>.04f)transform.forward=delta.normalized;
            feet.SimpleMove(delta.sqrMagnitude>.25f?delta.normalized*speed:Vector3.zero);
        }
        var a=model?model.GetComponent<Animation>():GetComponentInChildren<Animation>();
        bool moving=(oldpos-transform.position).sqrMagnitude>.000001f;
        oldpos=transform.position;
        string clip=(target.position-transform.position).sqrMagnitude<5?"attack":moving?(chase?"run":"walk"):"idle";
        if(a&&a.GetClip(clip)&&playing!=clip){a.CrossFade(clip);playing=clip;}
    }
    [RPC]
	private void DestoryNPC()
	{
		Object.Destroy(base.gameObject);
	}
}
