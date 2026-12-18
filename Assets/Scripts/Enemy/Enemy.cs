using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    protected Rigidbody2D rb;
    protected Animator anim;
    protected PhysicsCheck physicsCheck;
    Vector3 faceDir;

    [Header("基本属性")]
    public float moveSpeed;
    public float chaseSpeed;
    public float currentSpeed;

    [Header("状态")]
    public bool isRun;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        physicsCheck = GetComponent<PhysicsCheck>();
        currentSpeed = moveSpeed;
    }

    private void Update()
    {
        faceDir = new Vector3(transform.localScale.x, 1, 1);
        turnAround();
    }

    private void FixedUpdate()
    {
        Run();
    }

    protected virtual void Run()
    {
        rb.velocity = new Vector2(transform.localScale.x * currentSpeed*Time.deltaTime, rb.velocity.y);
    }

    protected void turnAround()
    {
        if(!physicsCheck.isGround)
        {
            transform.localScale = new Vector3(-faceDir.x, 1, 1);
        }

        if (physicsCheck.touchLeftWall && faceDir.x < 0 || physicsCheck.touchRightWall && faceDir.x > 0)
        {
            transform.localScale = new Vector3(-faceDir.x, 1, 1);
        }
    }
}
