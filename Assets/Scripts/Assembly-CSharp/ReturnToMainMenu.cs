using UnityEngine;

public class ReturnToMainMenu : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
		if (ConsolePad.Accept||AnniversaryPad.Return)
		{
			Application.LoadLevel(1);
		}
	}
}
