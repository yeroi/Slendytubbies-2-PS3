using System.Collections;
using UnityEngine;

public class PlayIntro : MonoBehaviour
{
	#if !UNITY_PS3
    public MovieTexture movTexture;

	public MovieTexture movTexture2;
#endif

	public bool isplaying;

	public bool playnow;

	public Texture2D title;

	public Texture2D english;

	public Texture2D spanish;

	public Texture2D logo;

	private bool start;

	private void Awake()
	{
	}

	private void Update()
	{
		#if UNITY_PS3
        if(playnow) Application.LoadLevel(1);
#else
        if(playnow && (!movTexture || !movTexture2 || ConsolePad.Accept)){Application.LoadLevel(1);return;}
        if (movTexture && !movTexture.isPlaying && !isplaying && playnow && start)
		{
			if (PlayerPrefs.GetInt("language") == 1)
			{
				GetComponent<GUITexture>().texture = movTexture2;
				movTexture2.Play();
			}
			else
			{
				GetComponent<GUITexture>().texture = movTexture;
				movTexture.Play();
			}
		}
		if (playnow && !start)
		{
			StartCoroutine(LoadMenu());
		}
#endif
    }

    private void OnGUI()
	{
		if (!playnow)
		{
            AnniversaryPad.Begin(3);
			GUI.DrawTexture(new Rect(Screen.width / 2 - 200, 10f, 400f, 150f), title);
			if (AnniversaryPad.Button(new Rect(Screen.width / 2 - 100, Screen.height / 2 - 90, 200f, 75f), english))
			{
				PlayerPrefs.SetInt("language", 0);
				playnow = true;
			}
			if (AnniversaryPad.Button(new Rect(Screen.width / 2 - 100, Screen.height / 2 + 10, 200f, 75f), spanish))
			{
				PlayerPrefs.SetInt("language", 1);
				playnow = true;
			}
		}
        AnniversaryPad.End();
	}

	private IEnumerator LoadMenu()
	{
		start = true;
		yield return new WaitForSeconds(3.5f);
		Application.LoadLevel(1);
	}
}
