using System;
using UnityEngine;

public class DamageScript : MonoBehaviour
{
    [SerializeField] Health health;
    public float damageOverTime;
    [SerializeField] float damageAmount;
    

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerStay(Collider other)
    {
        damageOverTime += Time.deltaTime;
        if (damageOverTime >= 5)
        {
            health.DecreaseHealth(damageAmount);
            damageOverTime = 0;
        }
    }
}
