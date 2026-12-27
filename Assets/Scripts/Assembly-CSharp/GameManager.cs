using Photon;
using UnityEngine;

public class GameManager : Photon.MonoBehaviour
{
	public Transform playerPrefab;

	public void Awake()
	{
        if(PlayerPrefs.GetInt("custardamount")<=0)PlayerPrefs.SetInt("custardamount",10);
		if (!PhotonNetwork.connected)
		{
			Application.LoadLevel(2);
		}
		else
		{
			PhotonNetwork.isMessageQueueRunning = true;
		}
	}

	private void Update(){
        if(ConsolePad.Start || Input.GetKeyDown(KeyCode.Escape))Pause(!ConsolePad.Blocked);
        else if(ConsolePad.Blocked && ConsolePad.Back)Pause(false);
    }
    void Pause(bool show){
        ConsolePad.Blocked=show;
        if(PhotonNetwork.offlineMode)Time.timeScale=show?0:1;
    }
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
    bool hasFocus=true;
    Mechanics match;
    void OnApplicationFocus(bool state){hasFocus=state;}
    void LateUpdate(){
        if(!match)match=FindObjectOfType<Mechanics>();
        bool capture=hasFocus&&match&&(match.myplayer||match.mymonster)&&!ConsolePad.Blocked&&!ConsolePad.MenuBusy&&Time.timeScale>0&&!(MultiplayerChat.SP&&MultiplayerChat.SP.isChatting);
        var mode=capture?CursorLockMode.Locked:CursorLockMode.None;
        if(Cursor.lockState!=mode)Cursor.lockState=mode;
        if(Cursor.visible==capture)Cursor.visible=!capture;
    }
#endif
    void OnDestroy(){
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
#endif
        ConsolePad.Blocked=false;Time.timeScale=1;
    }
    void OnGUI(){
        if(!ConsolePad.Blocked)return;
        AnniversaryPad.Begin(7);
        int x=Screen.width/2-160,y=Screen.height/2-165;
        GUI.Box(new Rect(x-15,y-35,350,382),PhotonNetwork.offlineMode?"Pausa":"Jugadores");
        int i=0;
        foreach(PhotonPlayer p in PhotonNetwork.playerList)GUI.Label(new Rect(x,y+27*i++,315,26),p.name);
        if(AnniversaryPad.Button(new Rect(x,y+193,320,45),"Continuar"))Pause(false);
        if(AnniversaryPad.Button(new Rect(x,y+250,320,45),"Salir al menu")){Pause(false);PhotonNetwork.Disconnect();Application.LoadLevel("Menu");}
        AnniversaryPad.End();
    }
    public void OnLeftRoom(){ }
    public void OnMasterClientSwitched(PhotonPlayer player)
	{
		Debug.Log("OnMasterClientSwitched: " + player);
		if (PhotonNetwork.connected)
		{
			base.photonView.RPC("SendChatMessage", PhotonNetwork.masterClient, "YOU ARE THE NEW HOST From:" + PhotonNetwork.player);
		}
	}

	public void OnDisconnectedFromPhoton()
	{
		Debug.Log("OnDisconnectedFromPhoton");
		Application.LoadLevel(Application.loadedLevelName);
	}

	public void OnPhotonPlayerConnected(PhotonPlayer player)
	{
		Debug.Log("OnPhotonPlayerConnected: " + player);
	}

	public void OnPhotonPlayerDisconnected(PhotonPlayer player)
	{
		Debug.Log("OnPlayerDisconneced: " + player);
	}

	public void OnReceivedRoomList()
	{
		Debug.Log("OnReceivedRoomList");
	}

	public void OnReceivedRoomListUpdate()
	{
		Debug.Log("OnReceivedRoomListUpdate");
	}

	public void OnConnectedToPhoton()
	{
		Debug.Log("OnConnectedToPhoton");
	}

	public void OnFailedToConnectToPhoton()
	{
		Debug.Log("OnFailedToConnectToPhoton");
	}

	public void OnPhotonInstantiate(PhotonMessageInfo info)
	{
		Debug.Log("OnPhotonInstantiate " + info.sender);
	}
}
