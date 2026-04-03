using UnityEngine;

public class Objects : MonoBehaviour
{
    private Camera mainCamera;
    private float offScreenBuffer = 1f;

    void Start()
    {
        mainCamera = Camera.main;
        Invoke("DisableObject", 3.5f);
    }

    void Update()
    {
        // Vector3 screenPoint = mainCamera.WorldToViewportPoint(transform.position);

        // if (screenPoint.x < -offScreenBuffer || screenPoint.x > 1 + offScreenBuffer ||
        //     screenPoint.y < -offScreenBuffer || screenPoint.y > 1 + offScreenBuffer)
        // {
        //     gameObject.SetActive(false); 
        // }
    }

    void OnEnable()
    {
        Invoke("DisableObject", 3.5f);
    }

    void DisableObject()
    {
        this.gameObject.SetActive(false);
    }
}
