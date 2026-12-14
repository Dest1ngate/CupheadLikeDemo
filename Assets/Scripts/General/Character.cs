using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Character : MonoBehaviour
{
    [Header("基本属性")]
    public float maxHealth;
    public float currentHealth;
    [Header("无敌状态")]
    public float invulnerableDuration;
    public float invulnerableCounter;
    public bool isInvulnerable;

    public bool isDead;

    public UnityEvent<Transform> OnTakeDamage;
    public UnityEvent Ondie;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    private void Update()
    {
        OnInvulnerable();
    }

    public void TakeDamage(Attack attacker)
    {
        if (isInvulnerable)
        {
            return;
        }

        if(!isInvulnerable)
        {
            if(currentHealth-attacker.attackDamage>0)
            {
                currentHealth -= attacker.attackDamage;
                isInvulnerable = true;
                invulnerableCounter = invulnerableDuration;

                OnTakeDamage?.Invoke(attacker.transform);  //执行一系列受伤相关函数
            }
            else
            {
                currentHealth = 0;
                isInvulnerable = true;
                invulnerableCounter = invulnerableDuration;

                isDead = true;
                Ondie.Invoke();
            }
        }
    }

    private void OnInvulnerable()
    {
        if (isInvulnerable)
        {
            invulnerableCounter -= Time.deltaTime;
        }
        if (invulnerableCounter <= 0)
        {
            invulnerableCounter = 0;
            isInvulnerable = false;
        }
    }

    
}
