using UnityEngine;

public class FitCleaningObjectToCamera : MonoBehaviour
{
    [SerializeField]private Camera mainCamera;
    [SerializeField]private SpriteRenderer spriteRenderer;
    [SerializeField]private float heightPercent = 0.35f;
    void Start()
    {
        if (mainCamera == null)
        mainCamera = Camera.main;

        if (spriteRenderer == null)
        spriteRenderer = GetComponent<SpriteRenderer>();

        float screenHeight = mainCamera.orthographicSize * 2f;
        float targetHeight = screenHeight * heightPercent;

        float spriteHeight = spriteRenderer.sprite.bounds.size.y;

        float scale = targetHeight / spriteHeight;

        transform.localScale = new Vector3(scale, scale, transform.localScale.z);
    }

}
