using System;
using UnityEngine;
using UnityEngine.Events;

public class DoorTrigger: MonoBehaviour

{
    public UnityEvent whenEnterTrigger;
    public UnityEvent whenExitTrigger;

    private void OnTriggerEnter(Collider other)
    {
        whenEnterTrigger?.Invoke();
    }

    private void OnTriggerExit(Collider other)
    {
        whenExitTrigger?.Invoke();
    }
}
