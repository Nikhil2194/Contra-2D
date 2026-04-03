using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemyRedSoldier : MonoBehaviour, IEnemy
{
    public BoxCollider2D enemyCollider;
    public float enemyMoveSpeed = 2f;
    public LayerMask playerLayer;
    private Camera mainCamera;
    private float offScreenBuffer = 1f;
    public void Start()
    {
        enemyCollider = GetComponent<BoxCollider2D>();
        mainCamera = Camera.main;
    }
    public void AttackPlayer()
    {

    }

    public void Die()
    {
        gameObject.SetActive(false);
    }

    public void Move()
    {
        transform.Translate(Vector2.left * Time.deltaTime * enemyMoveSpeed);
    }

    public void Update()
    {
        Move();

        Vector3 screenPoint = mainCamera.WorldToViewportPoint(transform.position);

        if (screenPoint.x < -offScreenBuffer || screenPoint.x > 1 + offScreenBuffer ||
            screenPoint.y < -offScreenBuffer || screenPoint.y > 1 + offScreenBuffer)
        {
            Die();
        }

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
