using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    [Header("Shooting Points")]
    public Transform leftNormalFirePoint;
    public Transform rightNormalFirePoint;
    public Transform leftUpFirePoint;
    public Transform rightUpFirePoint;
    public Transform leftDownFirePoint;
    public Transform rightDownFirePoint;
    public SpriteRenderer spriteRenderer;
    public PlayerMovements playerMovements;
    public AudioClip bulletFiringSFX;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Keypad0))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        if (playerMovements.inwater) return;
        if (playerMovements.isPlayerDied) return;

        var horizontalInput = Input.GetAxisRaw("Horizontal");
        var verticalInput = Input.GetAxisRaw("Vertical");
        if (spriteRenderer.flipX == true)   // SHOOT TO LEFT
        {
            if (verticalInput > 0 && horizontalInput == 0)
            {
                GetPooledBulletsAndShoot(leftUpFirePoint);
            }
            else if (verticalInput < 0 && horizontalInput ==0)
            {
                GetPooledBulletsAndShoot(leftDownFirePoint);
            }
            else
            GetPooledBulletsAndShoot(leftNormalFirePoint);
        }
        else    // SHOOT TO RIGHT
        {
            if (verticalInput > 0 && horizontalInput == 0)
            {
                GetPooledBulletsAndShoot(rightUpFirePoint);
            }
            else if (verticalInput < 0 && horizontalInput == 0)
            {
                GetPooledBulletsAndShoot(rightDownFirePoint);
            }
            else
                GetPooledBulletsAndShoot(rightNormalFirePoint);
        }

    }

    public GameObject GetPooledBulletsAndShoot(Transform firePoint)
    {
        var bullet = ObjectPool.playerBulletPool.GetPooledObject();
        bullet.gameObject.SetActive(true);
        bullet.transform.position = firePoint.position;

        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

        Vector2 shootDirection = new Vector2(0, 0);

        if (firePoint == leftNormalFirePoint || firePoint == leftDownFirePoint)
            shootDirection = Vector2.left;
        else if (firePoint == rightNormalFirePoint || firePoint == rightDownFirePoint)
            shootDirection = Vector2.right;
        else if (firePoint == leftUpFirePoint || firePoint == rightUpFirePoint)
            shootDirection = Vector2.up;

        rb.velocity = shootDirection * 8f;
        AudioManager.Instance.Play(bulletFiringSFX, 0.45f);

        return bullet;
    }


}
