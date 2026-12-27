using System.Collections;
using Photon;
using UnityEngine;

public class Mechanics : Photon.MonoBehaviour
{
	public GameObject[] custardpos;

	public Transform custard;

	public bool showobjective;

	public Transform startpoint;

	public bool gamestart;

	public Transform NPC1;

	public Transform NPC2;

	public Transform versuspoint;

	public GameObject myplayer;

	public GameObject mymonster;

	public int maxcustards = 10;

	public int custardsleft;

	public string npcplayer = "playerTank";

	private string objective;

	public bool isversus;

	public bool atbeginning;

	public GameManager gm;

	private void Awake()
	{
		npcplayer += "1";
		gm = GetComponent<GameManager>();
		if (base.photonView.isMine)
		{
			maxcustards = PlayerPrefs.GetInt("custardamount");
			atbeginning = true;
		}
		else
		{
			maxcustards = GameObject.FindGameObjectsWithTag("custard").Length;
		}
		if (PhotonNetwork.isMasterClient)
		{
			if (PlayerPrefs.GetString("gamemode") == "DM")
			{
				mymonster = PhotonNetwork.Instantiate(npcplayer, versuspoint.position, versuspoint.rotation, 0, null);
				base.photonView.RPC("IsVersus", PhotonTargets.AllBuffered);
			}
			else
			{
				SpawnSurvivor();
			}
		}
		else
		{
			SpawnSurvivor();
		}
	}

	public static float protectedUntil;
    public void SpawnSurvivor(){
        if(myplayer || mymonster || !startpoint)return;
        Vector3 home=startpoint.position, pos=home;
        int n=Mathf.Max(0,PhotonNetwork.player.ID-1);
        for(int i=0;i<24;i++){
            int k=(i+n)%24;
            Vector3 p=home+Quaternion.Euler(0,60*(k%6),0)*Vector3.forward*(k==0?0:2.4f*(1+k/6));
            RaycastHit hit;
            if(!Physics.Raycast(p+Vector3.up*3,Vector3.down,out hit,10,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)||hit.normal.y<.56f)continue;
            p.y=hit.point.y+Mathf.Max(.22f,Mathf.Min(1.05f,home.y-hit.point.y));
            if(Physics.CheckCapsule(hit.point+Vector3.up*.48f,hit.point+Vector3.up*1.52f,.37f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))continue;
            bool clear=true;foreach(var x in FindObjectsOfType<PlayerHandler>())if((x.transform.position-p).sqrMagnitude<3f)clear=false;
            if(clear){pos=p;break;}
        }
        myplayer=PhotonNetwork.Instantiate("player",pos,startpoint.rotation,0,null);
        protectedUntil=Time.realtimeSinceStartup+3;
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-batchmode") < 0){Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}
    }
    public GameObject deathView;
    float returnAt;
    public void Fallen(Transform effect,Transform hit){
        if(!myplayer || returnAt>0)return;
        protectedUntil=Time.realtimeSinceStartup+3;
        PhotonNetwork.Destroy(myplayer);myplayer=null;
        if(effect){
            deathView=((Transform)Instantiate(effect,hit.position,hit.rotation)).gameObject;
            if(!deathView.GetComponentInChildren<AudioListener>())deathView.AddComponent<AudioListener>();
        }
        returnAt=Time.realtimeSinceStartup+2;
    }
    void OnGUI(){
        if(returnAt==0||ConsolePad.Blocked||Time.realtimeSinceStartup<returnAt)return;
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-batchmode") < 0){Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
        AnniversaryPad.Begin(19);
        if(AnniversaryPad.Button(new Rect(Screen.width/2-145,Screen.height/2+68,290,46),PlayerPrefs.GetInt("language")==1?"Revivir":"Respawn")){
            SpawnSurvivor();
            if(myplayer||mymonster){returnAt=0;if(deathView)Destroy(deathView);}
        }
        AnniversaryPad.End();
    }
    private void Update()
	{
		if (PhotonNetwork.isMasterClient && isversus && mymonster == null)
		{
			if(myplayer)PhotonNetwork.Destroy(myplayer.gameObject);
			mymonster = PhotonNetwork.Instantiate(npcplayer, versuspoint.position, versuspoint.rotation, 0, null);
		}
		if (base.photonView.isMine && atbeginning)
		{
			if (custardsleft < maxcustards)
			{
				custardpos = GameObject.FindGameObjectsWithTag("custardPOS");
				GameObject[] array = custardpos;
				foreach (GameObject gameObject in array)
				{
					if (custardsleft < maxcustards)
					{
						int num = Random.Range(1, 3);
						if (num == 1)
						{
							PhotonNetwork.InstantiateSceneObject("custard", gameObject.transform.position, gameObject.transform.rotation, 0, null);
							gameObject.transform.tag = "Untagged";
							custardsleft++;
						}
					}
				}
			}
			if (custardsleft == maxcustards && !showobjective)
			{
				StartCoroutine(ShowObjectiveNow());
			}
		}
		else if (!showobjective)
		{
			maxcustards = GameObject.FindGameObjectsWithTag("custard").Length;
			StartCoroutine(ShowObjectiveNow());
		}
		if (gamestart && maxcustards>0 && GameObject.FindGameObjectsWithTag("custard").Length == 0)
		{
			PhotonNetwork.LeaveRoom();
			Application.LoadLevel("Win");
		}
	}

	private IEnumerator ShowObjectiveNow()
	{
		showobjective = true;
		if (PlayerPrefs.GetInt("language") == 1)
		{
			objective = "Recoge las " + maxcustards + " tubipapillas";
		}
		else
		{
			objective = "Collect All " + maxcustards + " Teletubby Custards";
		}
		base.gameObject.GetComponent<GUIText>().text = objective;
		base.gameObject.GetComponent<GUIText>().enabled = true;
		yield return new WaitForSeconds(5f);
		base.gameObject.GetComponent<GUIText>().enabled = false;
		gamestart = true;
	}

	[RPC]
	private void IsVersus()
	{
		isversus = true;
	}
}

