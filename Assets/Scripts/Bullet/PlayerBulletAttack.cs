using UnityEngine;


public class PlayerBulletAttack : Attack
{
    private void OnTriggerEnter2D(UnityEngine.Collider2D other)
    {
        other.GetComponent<Character>()?.TakeDamage(this);
    }
}
