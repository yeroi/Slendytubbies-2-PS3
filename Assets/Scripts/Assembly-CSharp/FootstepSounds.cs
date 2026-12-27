using UnityEngine;

// This source lives on the scene's footsteps object, not the player prefab.
public class FootstepSounds : MonoBehaviour {
    Mechanics game;
    CharacterController body;
    AudioSource steps;
    void Start(){steps=GetComponent<AudioSource>();game=FindObjectOfType<Mechanics>();}
    void LateUpdate(){
        if(!steps)return;
        GameObject actor=game?(game.myplayer?game.myplayer:game.mymonster):null;
        if(!actor || ConsolePad.Blocked || Time.timeScale==0){StopSteps();return;}
        if(!body || body.gameObject!=actor)body=actor.GetComponent<CharacterController>();
        if(!body||!body.enabled||!body.isGrounded||body.velocity.y>1.5f){StopSteps();return;}
        Vector3 velocity=body.velocity;velocity.y=0;
        if(velocity.sqrMagnitude<.025f){StopSteps();return;}
        steps.pitch=(ConsolePad.Run||Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift))?1.5f:1f;
        if(!steps.isPlaying)steps.Play();
    }
    void StopSteps(){if(steps&&steps.isPlaying)steps.Stop();}
    void OnDisable(){StopSteps();}
}
