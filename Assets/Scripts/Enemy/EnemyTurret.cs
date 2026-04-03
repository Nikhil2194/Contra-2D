using System;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyTurret : MonoBehaviour, IEnemy
{
    public Transform enemyTransform;
    private SpriteRenderer spriteRenderer;
    public float playerDistance;
    public GameObject explosionVfx;
    public AudioClip turretHitSfx;
    [Serializable]
    public struct TurretSprite
    {
        public Sprite leftSpriteRenderer;
        public Transform leftTransform;
        public Sprite rightSpriteRenderer;
        public Transform rightTransform;
        public Sprite upSpriteRenderer;
        public Transform upTransform;
        public Sprite downSpriteRenderer;
        public Transform downTransform;
        public Sprite upLeftSpriteRenderer;
        public Transform upLeftTransform;
        public Sprite upRightSpriteRenderer;
        public Transform upRightTransform;
        public Sprite downLeftSpriteRenderer;
        public Transform downLeftTransform;
        public Sprite downRightSpriteRenderer;
        public Transform downRightTransform;
    }
    public TurretSprite turretSprite;
    public float interval = 5f;
    public int totalHits = 5;
    private float timer = 0f;

    public void Move()
    {

    }

    public void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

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
            spriteRenderer.sprite = turretSprite.leftSpriteRenderer;
            Fire(turretSprite.leftTransform, turretSprite.leftTransform.right);
        }
        else if (angle >= 22.5 && angle < 67.5) // Top Right
        {
            spriteRenderer.sprite = turretSprite.upRightSpriteRenderer;
            Fire(turretSprite.upRightTransform, direction: turretSprite.upRightTransform.right);
        }
        else if (angle >= 67.5 && angle < 112.5) // Top
        {
            spriteRenderer.sprite = turretSprite.upSpriteRenderer;
            Fire(turretSprite.upTransform, turretSprite.upTransform.up);
        }
        else if (angle >= 112.5 && angle < 157.5) // Top Left
        {
            spriteRenderer.sprite = turretSprite.upLeftSpriteRenderer;
            Fire(turretSprite.upLeftTransform, direction: turretSprite.upLeftTransform.up);
        }
        else if (angle >= 157.5 && angle < 202.5) // Left
        {
            spriteRenderer.sprite = turretSprite.rightSpriteRenderer;
            Fire(turretSprite.rightTransform, -turretSprite.rightTransform.right);
        }
        else if (angle >= 202.5 && angle < 247.5) // Bottom Left
        {
            spriteRenderer.sprite = turretSprite.downLeftSpriteRenderer;
            Fire(turretSprite.downLeftTransform, direction: -turretSprite.downLeftTransform.right);
        }
        else if (angle >= 247.5 && angle < 292.5) // Bottom
        {
            spriteRenderer.sprite = turretSprite.downSpriteRenderer;
            Fire(turretSprite.downTransform, direction: -turretSprite.downTransform.up);
        }
        else if (angle >= 292.5 && angle < 337.5) // Bottom Right
        {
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

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("PlayerBullet"))
        {
            other.gameObject.SetActive(false);
            totalHits--;
            AudioManager.Instance.Play(turretHitSfx, 0.4f);
            
            if (totalHits <= 0)
                Die();
        }
    }

    public void Die()
    {
        Destroy(this.gameObject);
        Instantiate(explosionVfx, transform.position, Quaternion.identity);
    }
}
