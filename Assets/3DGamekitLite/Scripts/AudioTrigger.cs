using System;
using UnityEngine;
using FMODUnity;

public class AudioTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Triggered");
        
    }
}
