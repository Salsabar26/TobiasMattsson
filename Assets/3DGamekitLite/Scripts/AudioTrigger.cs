using System;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class AudioTrigger : MonoBehaviour
{
    public EventReference eventRef;
    // EventReference syftar på vilket event i FMOD som vi vill komma åt.
    private EventInstance eventInstance;
    //EventInstance syftar på den specifika instansen av eventet som vi vill skapa.
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Triggered");
        eventInstance = RuntimeManager.CreateInstance(eventRef);
        eventInstance.start();
        Destroy(gameObject);
    }
}
