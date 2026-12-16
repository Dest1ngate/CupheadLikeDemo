using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    private Rigidbody2D rb;
    [Header("基本属性")]
    public float flySpeed;
    public float lifeTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    public void Shoot(Vector2 direction)
    {
        transform.localScale = new Vector3(direction.x, 1,1);
        rb.velocity = direction.normalized * flySpeed;
    }
}
