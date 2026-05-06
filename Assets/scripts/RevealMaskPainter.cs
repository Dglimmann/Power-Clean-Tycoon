using UnityEngine;

public class RevealMaskPainter : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer dirtyRenderer;
    [SerializeField] private Texture2D brushTexture;

    [Header("Mask Settings")]
    [SerializeField] private int textureSize = 1024;
    [SerializeField] private float brushSize = 0.08f;
    [SerializeField] private float brushStrength = 0.03f;

    [Header("Valid Area")]
    [SerializeField] private float alphaThreshold = 0.1f;
    [SerializeField] private float dirtThreshold = 1f;

    private Texture2D maskTexture;
    [SerializeField] private Texture2D dirtTexture;
    private Rect spriteRect;
    private Bounds spriteBounds;
    private bool[] paintablePixels;
    private float[] progressWeights;
    private float totalProgressWeight;
    private float totalCleanValue;


    public float CleanPercent { get; private set; }

    private void Start()
    {
        SetupMask();
    }

    private void SetupMask()
    {
        Sprite sprite = dirtyRenderer.sprite;

        spriteRect = sprite.textureRect;
        spriteBounds = dirtyRenderer.bounds;

        maskTexture = new Texture2D(textureSize, textureSize, TextureFormat.R8, false);
        maskTexture.wrapMode = TextureWrapMode.Clamp;
        maskTexture.filterMode = FilterMode.Bilinear;

        paintablePixels = new bool[textureSize * textureSize];
        progressWeights = new float[textureSize * textureSize];
        totalProgressWeight = 0f;

        Color[] maskPixels = new Color[textureSize * textureSize];

        Texture2D sourceTexture = sprite.texture;


        for (int y = 0; y < textureSize; y++)
        {
            for (int x = 0; x < textureSize; x++)
            {
                float u = x / (float)(textureSize - 1);
                float v = y / (float)(textureSize - 1);

                int sourceX = Mathf.FloorToInt(spriteRect.x + u * spriteRect.width);
                int sourceY = Mathf.FloorToInt(spriteRect.y + v * spriteRect.height);

                Color sourcePixel = sourceTexture.GetPixel(sourceX, sourceY);
                Color dirtPixel = dirtTexture.GetPixel(sourceX, sourceY);


                int index = y * textureSize + x;
                maskPixels[index] = Color.black;

                float difference = 
                Mathf.Abs(sourcePixel.r - dirtPixel.r) +
                Mathf.Abs(sourcePixel.g - dirtPixel.g) +
                Mathf.Abs(sourcePixel.b - dirtPixel.b);

                bool isPaintable = sourcePixel.a > alphaThreshold;

                float weight = Mathf.InverseLerp(dirtThreshold, 3f, difference);
                weight = Mathf.SmoothStep(0f, 1f, weight);

                paintablePixels[index] = isPaintable;
                progressWeights[index] = isPaintable ? weight : 0f;
                totalProgressWeight += progressWeights[index];

            }
        }
        Debug.Log($"Total Progress Weight: {totalProgressWeight}");
        maskTexture.SetPixels(maskPixels);
        maskTexture.Apply();

        Material mat = new Material(dirtyRenderer.sharedMaterial);
        mat.SetTexture("_MaskTex", maskTexture);
        dirtyRenderer.material = mat;

        totalCleanValue = 0f;
        CleanPercent = 0f;
    }

    public void PaintWorldPosition(Vector2 worldPos, float movementFactor)
    {
        if (!spriteBounds.Contains(worldPos))
            return;

        float u = Mathf.InverseLerp(spriteBounds.min.x, spriteBounds.max.x, worldPos.x);
        float v = Mathf.InverseLerp(spriteBounds.min.y, spriteBounds.max.y, worldPos.y);

        PaintUV(new Vector2(u, v), movementFactor);
    }

    private void PaintUV(Vector2 uv, float movementFactor)
    {
        int centerX = Mathf.RoundToInt(uv.x * textureSize);
        int centerY = Mathf.RoundToInt(uv.y * textureSize);

        int brushPixelSize = Mathf.RoundToInt(brushSize * textureSize);
        int half = brushPixelSize / 2;

        bool changedAnyPixel = false;

        for (int y = -half; y < half; y++)
        {
            int py = centerY + y;

            if (py < 0 || py >= textureSize)
                continue;

            for (int x = -half; x < half; x++)
            {
                int px = centerX + x;

                if (px < 0 || px >= textureSize)
                    continue;

                int index = py * textureSize + px;

                if (!paintablePixels[index])
                    continue;

                float bx = (x + half) / (float)brushPixelSize;
                float by = (y + half) / (float)brushPixelSize;

                Color brush = brushTexture.GetPixelBilinear(bx, by);
                float add = brush.r * brushStrength * movementFactor;

                Color current = maskTexture.GetPixel(px, py);

                float before = current.r;
                float after = Mathf.Clamp01(before + add);

                if (after <= before)
                    continue;

                float pixelDelta = after - before;
                totalCleanValue += pixelDelta * progressWeights[index];

                maskTexture.SetPixel(px, py, new Color(after, after, after, 1f));
                changedAnyPixel = true;
            }
        }

        if (changedAnyPixel)
        {
            maskTexture.Apply();

            if (totalProgressWeight > 0)
                CleanPercent = Mathf.Clamp01(totalCleanValue / totalProgressWeight);
            else
                CleanPercent = 1f;
        }
    }
}