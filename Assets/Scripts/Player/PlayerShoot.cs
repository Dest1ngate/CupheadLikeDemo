using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    private PlayerController playerController;
    [Header("引用组件")]
    public PlayerBullet playerBullet;
    public Transform firePoint1;
    public Transform firePoint2;
    [Header("射击参数")]
    public float ShootCounter;
    public float ShootCD;


    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
    }

    private void Update()
    {
        if(ShootCounter>0)
        {
            ShootCounter -= Time.deltaTime;
        }

        if(ShootCounter<=0&&playerController.isShooting&&!playerController.isDash)
        {
            ShootCounter = 0;
            Shoot();
            ShootCounter = ShootCD;
        }
    }

    private void Shoot()
    {
        int r = Random.Range(1, 3);
        Vector2 dirction = new Vector2(transform.localScale.x, 0);
        if(r==1)
        {
            PlayerBullet bullet = Instantiate(playerBullet, firePoint1.position, Quaternion.identity);
            bullet.Shoot(dirction);
        }
        else
        {
            PlayerBullet bullet = Instantiate(playerBullet, firePoint2.position, Quaternion.identity);
            bullet.Shoot(dirction);
        }
        
    }
}
