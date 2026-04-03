using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    private Camera mainCamera;
    private float offScreenBuffer = 1f;

    void Start()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        Vector3 screenPoint = mainCamera.WorldToViewportPoint(transform.position);

        if (screenPoint.x < -offScreenBuffer || screenPoint.x > 1 + offScreenBuffer ||
            screenPoint.y < -offScreenBuffer || screenPoint.y > 1 + offScreenBuffer)
        {
            gameObject.SetActive(false);
        }
    }
}
