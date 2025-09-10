using UnityEngine;
using UnityEngine.Events;


public class DoorScript: MonoBehaviour
{
    [SerializeField] Animator Dor;
    public void DoorOpen()
    {
       Dor.SetTrigger("Dor Open");
    }
    public void DoorClose()
    {
        Dor.SetTrigger("Dor Close");
    }
}
