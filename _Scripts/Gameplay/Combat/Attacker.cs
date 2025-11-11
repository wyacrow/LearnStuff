using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Attacker : MonoBehaviour
{
    private Collider cd;
    private int damageAmount = 20;
    private void Start()
    {
        cd = GetComponent<Collider>();
    }
    public void SetDamage(int damageAmount)
    {
        this.damageAmount = damageAmount;
    }
    private void OnTriggerEnter(Collider other)
    {
        EntityStats stats = other.GetComponent<EntityStats>();
        Debug.Log("cause damage");
        stats.TakeDamage(damageAmount);
    }
}
