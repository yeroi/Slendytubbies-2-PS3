using System;
using System.Collections;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using ExitGames.Client.Photon;
using Photon;
using UnityEngine;

public class ConnectMenu : Photon.MonoBehaviour
{
	[Serializable]
	public class AllMaps
	{
		public string mapName;

		public Texture2D mapPreview;
	}

	public GUISkin guiSKin;

	public Texture blackScreen;

	public Texture top;

	public Texture bottom;

	public bool maxplayers2;

	public int roundDuration = 600;

	private List<int> maxPlayersOptions = new List<int>();

	public List<AllMaps> allMaps;

	public string totplayers = "25";

	private string newRoomName;

	private string playerName;

	public int maxPlayers;

	private int selectedMap;

	private string gameMode;

	private string deathmatch = "Versus";

	private string teamdeathmatch = "Co-op";

	private string privateword = "Private";

	private bool hidedeathmatch;

	private bool privatematch;

	private bool haslogin;

	private Vector2 scroll;

	private Vector2 mapScroll;

	private float fadeValue;

	private int fadeDir;

	private RoomInfo[] allRooms;

	private bool createRoom;

	private bool connectingToRoom;

	private string connecting = "Connecting...";

	private string lobby = "Lobby";

	private string joinroom = "Join Room";

	private string noroomscreated = "No rooms created...";

	private string createroom = "Create Room";

	private string playername = "Player Name: ";

	private string roomname = "Room Name: ";

	private string custardamount = "Custard Amount: ";

	private string returntolobby = "Return To Lobby";

	private string play = "Play";

	private string loading = "Loading...";

	private void Awake()
	{
		if (PlayerPrefs.GetInt("language") == 1)
		{
			connecting = "Conexión...";
			lobby = "Lobby";
			joinroom = "Unirse";
			noroomscreated = "No hay habitaciones creadas...";
			createroom = "Crear Sala";
			playername = "nombre del jugador: ";
			roomname = "Nombre de sala: ";
			custardamount = "Cantidad Tubipapillas: ";
			returntolobby = "Volver al Lobby";
			play = "jugar";
			loading = "Loading...";
			privateword = "Privado";
		}
	}

	private void Start()
	{
		PhotonNetwork.isMessageQueueRunning = true;
        spanish=PlayerPrefs.GetInt("language")==1;
        string app=PlayerPrefs.GetInt("customserver")==0?PlayerPrefs.GetString("appid",""):PlayerPrefs.GetString("id","");
        if(string.IsNullOrEmpty(app)){
            app=UsbOptions.Read().AppId;
            PlayerPrefs.SetInt("customserver",0);
            PlayerPrefs.SetString("appid",app);
        }
        channel=UsbOptions.Channel("SL2 "+RoomVersion,app);
        opened=Time.frameCount;
        deadline=Time.realtimeSinceStartup+15;
		Screen.lockCursor = false;
		allRooms = PhotonNetwork.GetRoomList();
		newRoomName = "Room Name " + UnityEngine.Random.Range(111, 999);
		playerName = "Player " + UnityEngine.Random.Range(111, 999);
		maxPlayersOptions.Add(5);
		maxPlayersOptions.Add(10);
		maxPlayersOptions.Add(15);
		maxPlayersOptions.Add(20);
		maxPlayersOptions.Add(25);
		maxPlayers = maxPlayersOptions[2];
		selectedMap = 0;
		if (roundDuration == 0)
		{
			roundDuration = 600;
		}
		gameMode = "TDM";
		if (ObscuredPrefs.GetString("ZWName") != string.Empty && ObscuredPrefs.GetString("PlayerType") != string.Empty && ObscuredPrefs.HasKey("PlayerType"))
		{
			haslogin = true;
			playerName = ObscuredPrefs.GetString("ZWName");
		}
		else
		{
			if (ObscuredPrefs.HasKey("PlayerName") && ObscuredPrefs.GetString("PlayerName") != string.Empty)
			{
				playerName = ObscuredPrefs.GetString("PlayerName");
			}
			else
			{
				var cfg=UsbOptions.Read();
                playerName = cfg.PlayerName!=""?cfg.PlayerName:"Guest" + UnityEngine.Random.Range(0, 999);
			}
			haslogin = false;
		}
		Cursor.visible = true;
		Screen.lockCursor = false;
	}

	float retry;
    const string RoomVersion="v2.2";
    string channel="SL2 / EU";
    string status="Photon EU";
    int attempts;
    bool tcp;
    bool spanish,leaving,disconnecting,manualRetry;
    int opened,selection=1;
    float deadline,roomDeadline;
    void OnFailedToConnectToPhoton(object reason){Status(reason);}
    void OnConnectionFail(object reason){Status(reason);}
    void Status(object reason){
        if(leaving)return;
        status="Photon EU / "+(tcp?"TCP":"UDP")+" / "+reason;
        retry=Time.realtimeSinceStartup+1;
        connectingToRoom=waiting=loadingRound=false;
    }
    void BackToMenu(){
        if(leaving)return;
        leaving=true;
        Application.LoadLevelAsync("Menu");
        if(PhotonNetwork.connectionState!=ConnectionState.Disconnected)PhotonNetwork.Disconnect();
    }
    void StopAttempt(bool manual){
        manualRetry=manual;
        if(manual){
            attempts=0;status=spanish?"Reintentando…":"Retrying...";
        }else status=spanish?"Tiempo de espera agotado":"Connection timed out";
        connectingToRoom=waiting=createRoom=false;
        fadeValue=0;
        retry=Time.realtimeSinceStartup+.25f;
        disconnecting=PhotonNetwork.connectionState!=ConnectionState.Disconnected;
        if(disconnecting)PhotonNetwork.Disconnect();
    }
    void ConnectionInput(int direction,bool accept,bool back){
        if(back){BackToMenu();return;}
        if(direction!=0)selection=1-selection;
        if(accept){
            if(selection==0)BackToMenu();
            else StopAttempt(true);
        }
    }
    void UpdateConnection(){
        if(Time.frameCount>opened){
            ConnectionInput(ConsolePad.X!=0?ConsolePad.X:ConsolePad.Y,ConsolePad.Accept,AnniversaryPad.Return);
            if(leaving)return;
        }
        float now=Time.realtimeSinceStartup;
        if(connectingToRoom){
            if(now>=roomDeadline)StopAttempt(false);
            return;
        }
        if(disconnecting){
            if(PhotonNetwork.connectionState!=ConnectionState.Disconnected)return;
            disconnecting=false;
        }
        if(PhotonNetwork.connectionState!=ConnectionState.Disconnected){
            if(now>=deadline)StopAttempt(false);
            return;
        }
        if(attempts>=2 || now<retry)return;
        manualRetry=false;
        deadline=now+15;
        retry=now+1;
        tcp=attempts++>0;
        status="Photon EU  /  "+(tcp?"TCP":"UDP");
        try{
            PhotonNetwork.SwitchToProtocol(tcp?ConnectionProtocol.Tcp:ConnectionProtocol.Udp);
            PhotonNetwork.UseNameServer=true;
            PhotonNetwork.playerName=playerName;
            if(!PhotonNetwork.ConnectUsingSettings(RoomVersion))Status("Connection failed");
        }catch(Exception ex){Status(ex.GetType().Name);}
    }
    private void Update(){
        if(leaving)return;
        if(waiting && PhotonNetwork.room==null)waiting=false;
        if(waiting && !loadingRound){
            var room=PhotonNetwork.room;
            if(AnniversaryPad.Return){LeaveWaiting();return;}
            // Original v2.2 rooms start immediately and have no RoundLive flag.
            if(!room.customProperties.ContainsKey("RoundLive")||object.Equals(room.customProperties["RoundLive"],true)){
                var map=room.customProperties["MapName"] as string;
                if(!allMaps.Exists(delegate(AllMaps m){return m.mapName==map;})||!Application.CanStreamedLevelBeLoaded(map)){LeaveWaiting();return;}
                PlayerPrefs.SetString("gamemode",room.customProperties["GameMode"] as string??"TDM");
                object goal=room.customProperties["Goal"];
                if(goal is int)PlayerPrefs.SetInt("custardamount",Mathf.Clamp((int)goal,1,25));
                loadingRound=true;waiting=false;StartCoroutine(LoadMap(map));
            }
            return;
        }
        if(loadingRound)return;
        if(!PhotonNetwork.insideLobby || connectingToRoom || disconnecting){UpdateConnection();return;}
        if(AnniversaryPad.Return){
            if(createRoom)createRoom=false;
            else BackToMenu();
            return;
        }
        allRooms=PhotonNetwork.GetRoomList();
    }
    void DrawConnection(){
        float x=Screen.width*.5f-222,y=Screen.height*.5f-93;
        GUI.Box(new Rect(x,y,444,186),channel);
        var centered=new GUIStyle(GUI.skin.label);
        centered.alignment=TextAnchor.MiddleCenter;
        bool stopped=attempts>=2 && PhotonNetwork.connectionState==ConnectionState.Disconnected;
        string state=stopped?(spanish?"Sin conexión":"Offline"):PhotonNetwork.connectionStateDetailed.ToString();
        int remaining=Mathf.Max(0,Mathf.CeilToInt((connectingToRoom?roomDeadline:deadline)-Time.realtimeSinceStartup));
        if(!stopped&&!disconnecting)state+="  ·  "+remaining+" s";
        GUI.Label(new Rect(x+8,y+28,428,27),connectingToRoom?connecting:status,centered);
        GUI.Label(new Rect(x+8,y+56,428,28),state,centered);
        for(int i=0;i<2;i++){
            Rect rect=new Rect(x+18+209*i,y+95,199,40);
            if(Event.current.type==EventType.MouseMove && rect.Contains(Event.current.mousePosition))selection=i;
            bool hit=PadPointer.Button(rect,i==0?(spanish?"Volver":"Back"):(spanish?"Reintentar":"Retry"));
            if(i==selection){
                GUI.color=new Color(.34f,1f,.55f);
                GUI.DrawTexture(new Rect(rect.x,rect.yMax-3,rect.width,3),Texture2D.whiteTexture);
                GUI.color=Color.white;
            }
            if(hit){selection=i;ConnectionInput(0,true,false);}
        }
        DS3Hints.Row(new Rect(x+10,y+144,424,30),spanish?"Dpad:Mover|Cross:Elegir|Circle:Volver":"Dpad:Move|Cross:Select|Circle:Back",14);
    }
    private void OnGUI(){
        GUI.skin=guiSKin; GUI.color=Color.white;GUI.enabled=true;GUI.depth=-2;
        if(leaving){GUI.Box(new Rect(Screen.width/2-90,Screen.height/2-20,180,40),loading);return;}
        if(loadingRound){FadeScreen();return;}
        if(waiting && PhotonNetwork.room!=null){DrawWaiting();return;}
        if(!PhotonNetwork.insideLobby || connectingToRoom || disconnecting){DrawConnection();return;}
        AnniversaryPad.Begin(createRoom?11:10);
		GUI.color = new Color(1f, 1f, 1f, 0.9f);
		GUI.DrawTexture(new Rect(Screen.width - bottom.width, Screen.height - bottom.height, bottom.width, bottom.height), bottom, ScaleMode.ScaleToFit);
		GUI.color = Color.white;
		GUILayout.BeginArea(new Rect(Screen.width / 2 - 250, Screen.height / 2 - 150, 500f, 340f), channel, GUI.skin.GetStyle("window"));
		ShowConnectMenu();
		GUILayout.EndArea();
		AnniversaryPad.End();
	}

	private void ShowConnectMenu()
	{
		GUILayout.Space(10f);
		if (!createRoom)
		{
			scroll = GUILayout.BeginScrollView(scroll, GUILayout.Width(480f), GUILayout.Height(225f));
			if (allRooms != null && allRooms.Length > 0)
			{
				RoomInfo[] array = allRooms;
				foreach (RoomInfo roomInfo in array)
				{
					if (allRooms.Length <= 0)
					{
						continue;
					}
					GUILayout.BeginHorizontal("box");
					GUILayout.Label(roomInfo.name, GUILayout.Width(150f));
					GUILayout.Label(roomInfo.customProperties["MapName"] as string??"-", GUILayout.Width(135f));
					GUILayout.Label(roomInfo.playerCount + "/" + roomInfo.maxPlayers, GUILayout.Width(60f));
					GUILayout.FlexibleSpace();
					if (AnniversaryPad.Row(joinroom, GUILayout.Width(100f)))
					{
						bool joining=PhotonNetwork.JoinRoom(roomInfo.name);
						if (!haslogin)
						{
							PhotonNetwork.playerName = playerName;
						}
						else
						{
							PhotonNetwork.playerName = ObscuredPrefs.GetString("ZWName");
						}
						connectingToRoom = joining;roomDeadline=Time.realtimeSinceStartup+20;
						CheckPlayerNameAndRoom();
						ObscuredPrefs.SetString("PlayerName", playerName);
					}
					GUILayout.EndHorizontal();
				}
			}
			else
			{
				GUILayout.Label(noroomscreated);
			}
			GUILayout.EndScrollView();
			GUILayout.Space(5f);
			GUILayout.BeginHorizontal();
			GUILayout.Label(playername);
			if (!haslogin)
			{
				playerName = AnniversaryPad.Field(playerName, 15, GUILayout.Height(25f));
			}
			else
			{
				string @string = ObscuredPrefs.GetString("PlayerType");
				if (@string == "2")
				{
					GUI.color = Color.green;
				}
				if (@string == "3")
				{
					GUI.color = Color.cyan;
				}
				if (@string == "4")
				{
					GUI.color = Color.red;
				}
				if (@string == "5")
				{
					GUI.color = Color.grey;
				}
				if (@string == "6")
				{
					GUI.color = Color.cyan;
				}
				if (@string == "7")
				{
					GUI.color = Color.grey;
				}
				if (@string == "8")
				{
					GUI.color = Color.red;
				}
				if (@string == "9")
				{
					GUI.color = Color.yellow;
				}
				if (@string == "10")
				{
					GUI.color = Color.blue;
				}
				AnniversaryPad.Field(playerName, 15, GUILayout.Height(25f));
				GUI.color = Color.white;
			}
			GUILayout.EndHorizontal();
			GUILayout.FlexibleSpace();
			GUILayout.BeginHorizontal();
			GUILayout.FlexibleSpace();
			if (AnniversaryPad.Row(createroom, GUILayout.Width(130f), GUILayout.Height(25f)))
			{
				createRoom = true;
				CheckPlayerNameAndRoom();
				ObscuredPrefs.SetString("PlayerName", playerName);
			}
			GUILayout.EndHorizontal();
			return;
		}
		GUILayout.BeginHorizontal();
		GUILayout.Label(roomname, GUILayout.Width(130f));
		newRoomName = AnniversaryPad.Field(newRoomName, 15, GUILayout.Height(25f));
		GUILayout.EndHorizontal();
		GUILayout.Space(5f);
		GUILayout.BeginHorizontal();
		GUILayout.Label(custardamount, GUILayout.Width(130f));
		for (int j = 0; j < maxPlayersOptions.Count; j++)
		{
			if (maxPlayers == maxPlayersOptions[j])
			{
				GUI.color = Color.green;
			}
			else
			{
				GUI.color = Color.white;
			}
			if (AnniversaryPad.Row(maxPlayersOptions[j].ToString(), GUILayout.Width(27f), GUILayout.Height(25f)))
			{
				maxPlayers = maxPlayersOptions[j];
			}
		}
		GUI.color = Color.white;
		GUILayout.EndHorizontal();
		GUILayout.Space(5f);
		GUILayout.BeginHorizontal();
		GUILayout.Label("Game Mode: ", GUILayout.Width(130f));
		if (gameMode == "TDM")
		{
			GUI.color = Color.green;
		}
		if (AnniversaryPad.Row(teamdeathmatch, GUILayout.Width(140f), GUILayout.Height(25f)))
		{
			gameMode = "TDM";
		}
		GUI.color = Color.white;
		if (gameMode == "DM")
		{
			GUI.color = Color.green;
		}
		if (!hidedeathmatch && AnniversaryPad.Row(deathmatch, GUILayout.Width(140f), GUILayout.Height(25f)))
		{
			gameMode = "DM";
		}
		GUILayout.EndHorizontal();
		GUI.color = Color.white;
		GUILayout.Space(5f);
		GUILayout.BeginHorizontal();
		mapScroll = GUILayout.BeginScrollView(mapScroll, false, true, GUILayout.Width(240f), GUILayout.Height(160f));
		for (int k = 0; k < allMaps.Count; k++)
		{
			if (selectedMap == k)
			{
				GUI.color = Color.green;
			}
			else
			{
				GUI.color = Color.white;
			}
			if (AnniversaryPad.Row(allMaps[k].mapName, GUILayout.Height(25f)))
			{
				selectedMap = k;
			}
		}
		GUI.color = Color.white;
		GUILayout.EndScrollView();
		GUILayout.Space(10f);
		if (allMaps[selectedMap].mapPreview != null)
		{
			GUILayout.Label(allMaps[selectedMap].mapPreview, GUILayout.Width(230f), GUILayout.Height(160f));
		}
		GUILayout.EndHorizontal();
		GUILayout.FlexibleSpace();
		GUILayout.BeginHorizontal();
		if (AnniversaryPad.Row(returntolobby, GUILayout.Width(160f), GUILayout.Height(25f)))
		{
			createRoom = false;
		}
		GUILayout.FlexibleSpace();
		if (AnniversaryPad.Row(createroom, GUILayout.Width(130f), GUILayout.Height(25f)))
		{
			CheckPlayerNameAndRoom();
			PhotonNetwork.player.name = playerName;
			ExitGames.Client.Photon.Hashtable hashtable = new ExitGames.Client.Photon.Hashtable();
			hashtable["MapName"] = allMaps[selectedMap].mapName;
			hashtable["RoundDuration"] = roundDuration;
            hashtable["Goal"] = maxPlayers;
            hashtable["RoundLive"] = false;
			hashtable["GameMode"] = gameMode;
			string[] propsToListInLobby = new string[3] { "MapName", "RoundDuration", "GameMode" };
			PlayerPrefs.SetString("gamemode", gameMode);
			PlayerPrefs.SetInt("custardamount", maxPlayers);
			roomDeadline=Time.realtimeSinceStartup+20;
            if (!maxplayers2)
			{
				connectingToRoom=PhotonNetwork.CreateRoom(string.Empty + newRoomName + string.Empty, true, true, 6, hashtable, propsToListInLobby);
			}
			else
			{
				connectingToRoom=PhotonNetwork.CreateRoom(newRoomName, true, true, RoomSize(), hashtable, propsToListInLobby);
			}
		}
		GUILayout.EndHorizontal();
	}

	private void FadeScreen()
	{
		if (connectingToRoom)
		{
			fadeDir = 1;
			fadeValue += (float)(fadeDir * 15) * Time.deltaTime;
			fadeValue = Mathf.Clamp01(fadeValue);
			GUI.color = new Color(1f, 1f, 1f, fadeValue);
			GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), blackScreen);
			GUI.color = Color.white;
			GUI.Label(new Rect(Screen.width / 2 - 75, Screen.height / 2 - 15, 150f, 30f), loading);
		}
	}

	private IEnumerator LoadMap(string sceneName)
	{
		connectingToRoom = true;
		PhotonNetwork.isMessageQueueRunning = false;
		fadeDir = 1;
		yield return new WaitForSeconds(1f);
		Application.backgroundLoadingPriority = ThreadPriority.High;
		yield return Application.LoadLevelAsync(sceneName);
		Debug.Log("Loading complete");
	}

	private void CheckPlayerNameAndRoom()
	{
		string text = playerName.Replace(" ", string.Empty);
		if (text == string.Empty)
		{
			playerName = "Player " + UnityEngine.Random.Range(111, 999);
		}
		string text2 = newRoomName.Replace(" ", string.Empty);
		if (text2 == string.Empty)
		{
			newRoomName = "Room Name " + UnityEngine.Random.Range(111, 999);
		}
	}

	bool waiting,loadingRound;
    int RoomSize(){int n;return int.TryParse(totplayers,out n)?Mathf.Clamp(n,2,8):6;}
    void LeaveWaiting(){
        waiting=createRoom=connectingToRoom=false; fadeValue=0;
        deadline=Time.realtimeSinceStartup+15;
        PhotonNetwork.LeaveRoom();
    }
    void DrawWaiting(){
        Room r=PhotonNetwork.room;
        AnniversaryPad.Begin(12);
        bool es=PlayerPrefs.GetInt("language")==1;
        float x=(Screen.width-460)*.5f,y=(Screen.height-334)*.5f;
        GUI.Box(new Rect(x,y,460,334),r.name);
        GUI.Label(new Rect(x+22,y+34,416,28),r.customProperties["MapName"]+"   /   "+(object.Equals(r.customProperties["GameMode"],"DM")?"Versus":"Co-op"));
        int i=0;
        foreach(var p in PhotonNetwork.playerList){
            GUI.Label(new Rect(x+22+210*(i/6),y+72+25*(i%6),205,24),(p.isMasterClient?"* ":"")+p.name);i++;
        }
        bool enough=i>=2 || !object.Equals(r.customProperties["GameMode"],"DM");
        bool host=PhotonNetwork.isMasterClient;
        GUI.Label(new Rect(x+22,y+228,418,30),!host?(es?"Esperando al anfitrión":"Waiting for the host"):!enough?(es?"Versus necesita dos jugadores":"Versus requires two players"):"");
        if(host && enough && AnniversaryPad.Button(new Rect(x+22,y+270,198,42),es?"Jugar":"Play")){
            r.open=false;r.visible=false;
            var props=new ExitGames.Client.Photon.Hashtable();props["RoundLive"]=true;r.SetCustomProperties(props);
        }
        if(AnniversaryPad.Button(new Rect(x+240,y+270,198,42),es?"Salir de la sala":"Leave room"))LeaveWaiting();
        AnniversaryPad.End();
    }
    private void OnJoinedRoom(){
        if(PhotonNetwork.offlineMode)return;
        waiting=true;connectingToRoom=createRoom=false;fadeValue=0;
    }
    private void OnJoinedLobby()
	{
		attempts=0;retry=0;disconnecting=false;manualRetry=false;
        UnityEngine.MonoBehaviour.print("Joined master server");
	}

	private void OnLeftRoom()
	{
		connectingToRoom = false;
	}

	private void OnPhotonJoinRoomFailed()
	{
		UnityEngine.MonoBehaviour.print("Failed on connecting to room");
		connectingToRoom = false;
	}

	private void OnPhotonCreateRoomFailed()
	{
		UnityEngine.MonoBehaviour.print("Failed on creating room");
		connectingToRoom = false;
	}

	private void OnPhotonPlayerConnected()
	{
		UnityEngine.MonoBehaviour.print("Player connected");
	}

	private void OnConnectedToPhoton()
	{
		UnityEngine.MonoBehaviour.print("We connected to Photon Cloud");
		if (PhotonNetwork.room != null)
		{
			PhotonNetwork.LeaveRoom();
		}
		connectingToRoom = false;
	}

	private void OnDisconnectedFromPhoton()
	{
		if(leaving)return;
        if(waiting||loadingRound)attempts=0;
        connectingToRoom=waiting=loadingRound=disconnecting=false;
        retry=Time.realtimeSinceStartup+(manualRetry?.25f:1f);
	}
}
