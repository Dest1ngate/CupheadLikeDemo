using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private PlayerInputControl playerInputControl;
    private Rigidbody2D rb;
    private PhysicsCheck physicsCheck;
    public Vector2 inputDirection;
    public PlayerShoot playerShoot;
    [Header("基本参数")]
    public float speed;
    public float jumpForce;
    public float dashVelocity;
    public float hurtForceX;
    public float hurtForceY;
    [Header("基本状态")]
    public bool isDash;
    public bool isDashCD;
    public bool isHurt;
    public bool isShooting;

    public float dashDuration;
    public float dashCounter;
    public float dashCD;
    public float dashCDCounter;

    public float dieGhostSpeed;

    private int airDashCounter=0;
    private float gravityScaleTemp;

    private void Awake()
    {
        playerInputControl = new PlayerInputControl();
        rb = GetComponent<Rigidbody2D>();                   //挂在玩家上的组件相当于一个实例，不需要new
        physicsCheck = GetComponent<PhysicsCheck>();
        playerShoot = GetComponent<PlayerShoot>();
        playerInputControl.GamePlay.Jump.started += Jump;   //started相当于一个事件，这里注册Jump函数
        playerInputControl.GamePlay.Dash.started += Dash;
        playerInputControl.GamePlay.Shoot.started += StartShoot;
        playerInputControl.GamePlay.Shoot.canceled += StopShoot;
        gravityScaleTemp = rb.gravityScale;
    }


    private void OnEnable()
    {
        playerInputControl.Enable();
    }

    private void OnDisable()
    {
        playerInputControl.Disable();
    }

    private void Update()
    {
        inputDirection = playerInputControl.GamePlay.Move.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        Move();
        DashDetection();
    }

    public void Move()
    {
        
        int faceDir = 0;
        if (inputDirection.x > 0)
            faceDir = 1;
        else if (inputDirection.x < 0)
            faceDir = -1;
        if(!isDash&&!isHurt)
        {
            rb.velocity = new Vector2(faceDir * speed * Time.deltaTime, rb.velocity.y);//速度，Vector2是结构体，可以用new这种写法
        }

        if (faceDir != 0&&!isDash)
            transform.localScale = new Vector3(faceDir, 1, 1);//转向
    }

    private void Jump(InputAction.CallbackContext context)
    {
        if(physicsCheck.isGround&&!isDash&&!isHurt)
        rb.AddForce(transform.up * jumpForce, ForceMode2D.Impulse);
    }

    private void Dash(InputAction.CallbackContext context)
    {
        if(!isDashCD&&airDashCounter!=1&&!isHurt)
        {
            isDash = true;
            isDashCD = true;
            
            dashCounter = dashDuration;
            dashCDCounter = dashCD;

            rb.gravityScale = 0;
            rb.velocity = new Vector2(transform.localScale.x * dashVelocity, 0);
        }
    }

    private void DashDetection()

    {
        if (isDash && !physicsCheck.isGround)
        {
            airDashCounter = 1;
        }

        if (isDash&&dashCounter!=0)
        {
            dashCounter -= Time.deltaTime;
        }

        if(dashCounter<=0&&isDash)    
        {
            dashCounter = 0;
            isDash = false;
            rb.gravityScale = gravityScaleTemp;            
        }

        if(dashCDCounter!=0&&isDashCD)
        {
            dashCDCounter -= Time.deltaTime;
        }

        if(dashCDCounter<=0)
        {
            dashCDCounter = 0;
            isDashCD = false;
            if(physicsCheck.isGround)
            {
                airDashCounter = 0;
            }

        }
    }

    public void TakeDamageFeedBack(Transform attacker)
    {
        isHurt = true;
        rb.velocity = Vector2.zero;   //消除惯性
        Vector2 dir = new Vector2(transform.position.x - attacker.position.x, 0).normalized;
        rb.AddForce(dir * hurtForceX, ForceMode2D.Impulse);
        rb.AddForce(transform.up * hurtForceY, ForceMode2D.Impulse);
    }

    public void PlayerDie()
    {
        isDash = false;
        dashCounter = 0f;

        playerInputControl.GamePlay.Disable();
        rb.velocity = new Vector2(0, dieGhostSpeed);
        rb.gravityScale = 0;
    }


    private void StartShoot(InputAction.CallbackContext context)
    {
        isShooting = true;
    }

    private void StopShoot(InputAction.CallbackContext context)
    {
        isShooting = false;
    }

    

}
