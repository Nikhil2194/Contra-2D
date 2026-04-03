using System.Collections;
using System.Collections.Generic;
using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HomeScreen : MonoBehaviour
{
    public RectTransform homeScreenImage;
    public float speed = 200f;

    void Update()
    {
        Vector2 currentPos = homeScreenImage.anchoredPosition;
        Vector2 targetPos = new Vector2(0, 0);
        homeScreenImage.anchoredPosition = Vector2.MoveTowards(currentPos, targetPos, speed * Time.deltaTime);

        if (Input.GetKey(KeyCode.KeypadEnter))
        {
            SceneManager.LoadScene("Scene_Stage_1_GamePlay");
        }
    }
}
