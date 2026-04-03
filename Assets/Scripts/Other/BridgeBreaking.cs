using UnityEngine;

public class BridgeBreaking : MonoBehaviour
{
    [Header("Bridge Sprites")]
    public SpriteRenderer[] bridgeSprite;
    public GameObject[] bridgeBlastVfxs;
    public float playerDistance;
    public float breakTime;
    public AudioClip explodeSfx;
    void Update()
    {
        float dist = Vector3.Distance(PlayerMovements.playerPos, transform.position);
        if (Mathf.Abs(dist) <= playerDistance)
        {
            DestroyBridge();
        }
    }

    public void DestroyBridge()
    {
        if (breakTime >= 0)
        {
            breakTime -= Time.deltaTime;

            if (breakTime <= 4.45f)
            {
                bridgeBlastVfxs[0].SetActive(true);
                bridgeSprite[0].enabled = true;
                BridgeExplodeSFX();
            }
            if (breakTime <= 3f)
            {
                bridgeBlastVfxs[1].SetActive(true);
                bridgeSprite[1].enabled = true;
                BridgeExplodeSFX();
            }
            if (breakTime <= 2f)
            {
                bridgeBlastVfxs[2].SetActive(true);
                bridgeSprite[2].enabled = true;
                BridgeExplodeSFX();
            }
            if (breakTime <= 1f)
            {
                for (int i = 0; i < bridgeBlastVfxs.Length; i++)
                {
                    bridgeBlastVfxs[i].SetActive(false);
                }
            }
        }
    }

    public void BridgeExplodeSFX()
    {
        AudioManager.Instance.Play(explodeSfx,0.6f);
    }
}
