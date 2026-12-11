using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator anim;
    private Rigidbody2D rb;
    private PhysicsCheck physicsCheck;
    private PlayerController playerController;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        physicsCheck = GetComponent<PhysicsCheck>();
        playerController = GetComponent<PlayerController>();
    }

    private void Update()
    {
        SetAnimation();
    }

    private void SetAnimation()
    {
        anim.SetFloat("Run", Mathf.Abs(rb.velocity.x));
        anim.SetBool("isGround", physicsCheck.isGround);
        anim.SetBool("isDash", playerController.isDash);
    }

    public void GetHurt()
    {
        anim.SetTrigger("getHurt");
    }
}
