using System;
using UnityEngine;

public class EnemyFiringSoldier : MonoBehaviour, IEnemy
{
    public Transform enemyTransform;
    private SpriteRenderer spriteRenderer;
    public float playerDistance;
    [Serializable]
    public struct RedSoldierSprite
    {
        public Sprite leftSpriteRenderer;
        public Transform leftTransform;
        public Sprite rightSpriteRenderer;
        public Transform rightTransform;
        public Sprite upLeftSpriteRenderer;
        public Transform upLeftTransform;
        public Sprite upRightSpriteRenderer;
        public Transform upRightTransform;
        public Sprite downLeftSpriteRenderer;
        public Transform downLeftTransform;
        public Sprite downRightSpriteRenderer;
        public Transform downRightTransform;
    }
    public RedSoldierSprite turretSprite;
    public float interval = 5f;
    private float timer = 0f;
    public void AttackPlayer()
    {
        var playerDist = Vector3.Distance(PlayerMovements.playerPos, transform.position);
        if (Mathf.Abs(playerDist) <= playerDistance)
        {
            spriteRenderer.enabled = true;
            timer += Time.deltaTime;
            if (timer >= interval)
            {
                timer = 0f;
                CheckPlayerPosSetTurretSprite();
            }
        }
        else
        {
            spriteRenderer.enabled = false;
        }
    }

    public void Die()
    {
     this.gameObject.SetActive(false);   
    }

    public void Move()
    {

    }

    public void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Update()
    {

    }
    void LateUpdate()
    {
        AttackPlayer();
    }

    public void CheckPlayerPosSetTurretSprite()
    {
        Vector2 enemyPos = enemyTransform.position;
        Vector2 playerPos = PlayerMovements.playerPos;

        Vector2 direction = playerPos - enemyPos;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        if (angle < 0)
            angle += 360f;

        if (angle >= 337.5 || angle < 22.5) // Right
        {
            spriteRenderer.flipX = true;
            spriteRenderer.sprite = turretSprite.leftSpriteRenderer;
            Fire(turretSprite.leftTransform, turretSprite.leftTransform.right);
        }
        else if (angle >= 22.5 && angle < 67.5) // Top Right
        {
            spriteRenderer.flipX = true;
            spriteRenderer.sprite = turretSprite.upRightSpriteRenderer;
            Fire(turretSprite.upRightTransform, direction: turretSprite.upRightTransform.right);
        }
        else if (angle >= 112.5 && angle < 157.5) // Top Left
        {
            spriteRenderer.flipX = false;
            spriteRenderer.sprite = turretSprite.upLeftSpriteRenderer;
            Fire(turretSprite.upLeftTransform, direction: turretSprite.upLeftTransform.up);
        }
        else if (angle >= 157.5 && angle < 202.5) // Left
        {
            spriteRenderer.flipX = false;
            spriteRenderer.sprite = turretSprite.rightSpriteRenderer;
            Fire(turretSprite.rightTransform, -turretSprite.rightTransform.right);
        }
        else if (angle >= 202.5 && angle < 247.5) // Bottom Left
        {
            spriteRenderer.flipX = false;
            spriteRenderer.sprite = turretSprite.downLeftSpriteRenderer;
            Fire(turretSprite.downLeftTransform, direction: -turretSprite.downLeftTransform.right);
        }
        else if (angle >= 292.5 && angle < 337.5) // Bottom Right
        {
            spriteRenderer.flipX = true;
            spriteRenderer.sprite = turretSprite.downRightSpriteRenderer;
            Fire(turretSprite.downRightTransform, direction: -turretSprite.downRightTransform.up);
        }
    }

    public void Fire(Transform firePoint, Vector2 direction)
    {
        var bullet = ObjectPool.enemyBulletPool.GetPooledObject();
        bullet.gameObject.SetActive(true);
        bullet.transform.position = firePoint.position;
        bullet.GetComponent<Rigidbody2D>().velocity = direction * 2.5f;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("PlayerBullet"))
        {
            Die();
            collision.gameObject.SetActive(false);
        }
    }
}
