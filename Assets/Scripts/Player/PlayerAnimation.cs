using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator anim;
    private Rigidbody2D rb;
    private PhysicsCheck physicsCheck;
    private PlayerController playerController;
    private Character character;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        physicsCheck = GetComponent<PhysicsCheck>();
        playerController = GetComponent<PlayerController>();
        character = GetComponent<Character>();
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
        anim.SetBool("isInvulnerable", character.isInvulnerable);
        anim.SetBool("isDead", character.isDead);
        anim.SetBool("isShooting", playerController.isShooting);
    }

    public void GetHurt()
    {
        anim.SetTrigger("getHurt");
    }
}
