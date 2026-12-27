using UnityEngine;

public class KillPlayer : MonoBehaviour
{
	public Transform deathobj;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
		if(!other.CompareTag("Player")||Time.realtimeSinceStartup<Mechanics.protectedUntil)return;
        var view=other.GetComponent<PhotonView>();
        var match=FindObjectOfType<Mechanics>();
        if(view&&view.isMine&&match&&match.myplayer==view.gameObject)match.Fallen(deathobj,transform);
    }
}
