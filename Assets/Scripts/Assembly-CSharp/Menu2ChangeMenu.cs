using UnityEngine;

public class Menu2ChangeMenu : MonoBehaviour
{
	public string menu;

	public Color overColor;

	public Color exitColor;

	public bool loadmap;

	public bool issingleplayer;

	public Texture2D image;

	public GameObject preview;

	private void Start()
	{
		base.gameObject.AddComponent<BoxCollider>();
	}

	private void OnMouseDown()
	{
		if(ST2ServerPicker.Active)return;
		if (menu == "Online")
		{
			Menu2Root.Lobby();return;
		}
		GameObject.Find("root").GetComponent<Menu2Root>().Show(menu);
        if (issingleplayer && loadmap)
		{
			PlayerPrefs.SetString("gamemode", "TDM");
			PhotonNetwork.offlineMode = true;
			PhotonNetwork.CreateRoom("Singleplayer");
			Application.LoadLevel(menu);
		}
	}

	void Tint(Color c){
        var label=GetComponent<TextMesh>();
        if(label)label.color=c;else if(GetComponent<Renderer>())GetComponent<Renderer>().material.color=c;
    }
    private void OnMouseOver()
	{
		Tint(overColor);
		if (issingleplayer && loadmap)
		{
			preview.GetComponent<Renderer>().material.mainTexture = image;
		}
	}

	private void OnMouseExit()
	{
		Tint(exitColor);
	}
}
