using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Attack : MonoBehaviour
{
    [Header("基本属性")]
    public float attackDamage;
    public float damageRadius;
    public float attackRate;
    public bool isContinous;

    private void OnTriggerStay2D(Collider2D other)
    {
        if(isContinous)
        {
            other.GetComponent<Character>()?.TakeDamage(this);
        }
    }
}
