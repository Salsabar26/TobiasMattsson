using System;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;
using STOP_MODE = FMOD.Studio.STOP_MODE;

public class AudioTrigger : MonoBehaviour
{
    public EventReference eventRef;
    // EventReference syftar på vilket event i FMOD som vi vill komma åt.
    private EventInstance eventInstance;
    // EventInstance syftar på den specifika instansen av eventet som vi vill skapa.

    public bool DestroyOnTrigger = true;

    void Start()
    {
        eventInstance = RuntimeManager.CreateInstance(eventRef);
        eventInstance.start();
    }
    
    
    
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Triggered");
        eventInstance.stop(STOP_MODE.ALLOWFADEOUT);
        if (DestroyOnTrigger == true)
        {
            Destroy(gameObject);
        }
        
    }
}
