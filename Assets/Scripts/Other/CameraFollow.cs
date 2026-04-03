using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;

    void Update()
    {
        var thisTransformX = this.transform.position.x; 
        float targetX = Mathf.Max(player.position.x, thisTransformX); 
        transform.position = new Vector3(targetX, 0, transform.position.z);
    }
}
