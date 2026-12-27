using System.Collections.Generic;
using Photon;
using UnityEngine;

public class PlayerHandler : Photon.MonoBehaviour
{
	public List<GameObject> remoteObjectsToDeactivate;

	public List<UnityEngine.MonoBehaviour> remoteScriptsToDeactivate;

	public List<GameObject> localObjectsToDeactivate;

	public List<UnityEngine.MonoBehaviour> localScriptsToDeactivate;

	private Vector3 correctPlayerPos = new Vector3(0f, -100f, 0f);

	private Quaternion correctPlayerRot = Quaternion.identity;

	private void Start()
	{
		if (!base.photonView.isMine)
        {
            foreach(var cam in GetComponentsInChildren<Camera>())cam.enabled=false;
            foreach(var ear in GetComponentsInChildren<AudioListener>())ear.enabled=false;
            foreach(var look in GetComponentsInChildren<MouseLook>())look.enabled=false;
            foreach(var input in GetComponentsInChildren<FPSInputController>())input.enabled=false;
            foreach(var motor in GetComponentsInChildren<CharacterMotor>())motor.enabled=false;
            foreach(var light in GetComponentsInChildren<ToggleLight>())light.enabled=false;
            for (int i = 0; i < remoteObjectsToDeactivate.Count; i++)
			{
				Object.Destroy(remoteObjectsToDeactivate[i]);
			}
			for (int j = 0; j < remoteScriptsToDeactivate.Count; j++)
			{
				if(remoteScriptsToDeactivate[j])remoteScriptsToDeactivate[j].enabled=false;
			}
		}
		else
		{
			if(GetComponent<FPSInputController>()||GetComponent<CharacterMotor>()||GetComponent<CharacterController>()){
                if(GetComponent<FPSInputController>()&&!GetComponent<SL2Viewfinder>())gameObject.AddComponent<SL2Viewfinder>();
                // Keep the full avatar on remote clients only.
                if(GetComponent<FPSInputController>()){
                    foreach(var r in GetComponentsInChildren<SkinnedMeshRenderer>(true))r.enabled=false;
                    foreach(var r in GetComponentsInChildren<MeshRenderer>(true)){
                        if(!r.sharedMaterial||!r.sharedMaterial.name.StartsWith("GreenScreen"))continue;
                        var rig=r.transform.parent;
                        if(!rig||rig==transform)continue;
                        foreach(var piece in rig.GetComponentsInChildren<Renderer>(true))piece.enabled=false;
                        foreach(var lamp in rig.GetComponentsInChildren<Light>(true))lamp.enabled=false;
                    }
                }
            }
            for (int k = 0; k < localObjectsToDeactivate.Count; k++)
			{
				if(localObjectsToDeactivate[k])localObjectsToDeactivate[k].SetActive(false);
			}
			for (int l = 0; l < localScriptsToDeactivate.Count; l++)
			{
				Object.Destroy(localScriptsToDeactivate[l]);
			}
		}
	}

	private void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
		if (stream.isWriting)
		{
			stream.SendNext(base.transform.position);
			stream.SendNext(base.transform.rotation);
		}
		else
		{
			correctPlayerPos = (Vector3)stream.ReceiveNext();
			correctPlayerRot = (Quaternion)stream.ReceiveNext();
		}
	}

	private void Update()
	{
		if (!base.photonView.isMine)
		{
			base.transform.position = Vector3.Lerp(base.transform.position, correctPlayerPos, Time.deltaTime * 8f);
			base.transform.rotation = Quaternion.Lerp(base.transform.rotation, correctPlayerRot, Time.deltaTime * 8f);
		}
	}
}
