using UnityEngine;

public class CursorDisplay : MonoBehaviour
{
    public Texture2D baseCursorTexture;
    public Vector2 normalizedHotSpot = Vector2.zero;

    [Header("Scaling Settings")]
    public float referenceHeight = 1080f;
    public int baseCursorSizeAtReference = 64;

    private Texture2D _scaledCursor;
    private int _lastScreenHeight;

    void Start()
    {
        UpdateCursorSize();
    }

    void Update()
    {
        if (Screen.height != _lastScreenHeight)
        {
            UpdateCursorSize();
        }
    }

    public void UpdateCursorSize()
    {
        _lastScreenHeight = Screen.height;

        float scaleFactor = Screen.height / referenceHeight;
        int targetSize = Mathf.Max(16, Mathf.RoundToInt(baseCursorSizeAtReference * scaleFactor));

        if (_scaledCursor != null)
        {
            Destroy(_scaledCursor);
        }

        _scaledCursor = ResizeTexture(baseCursorTexture, targetSize, targetSize * 17/12);

        Vector2 pixelHotSpot = new Vector2(
            normalizedHotSpot.x * targetSize,
            normalizedHotSpot.y * targetSize
        );

        Cursor.SetCursor(_scaledCursor, pixelHotSpot, CursorMode.ForceSoftware);
    }

    private Texture2D ResizeTexture(Texture2D source, int newWidth, int newHeight)
    {
        RenderTexture rt = RenderTexture.GetTemporary(newWidth, newHeight);
        rt.filterMode = FilterMode.Point;

        RenderTexture.active = rt;
        Graphics.Blit(source, rt);

        Texture2D result = new Texture2D(newWidth, newHeight, TextureFormat.RGBA32, false);
        result.ReadPixels(new Rect(0, 0, newWidth, newHeight), 0, 0);
        result.Apply();

        RenderTexture.active = null;
        RenderTexture.ReleaseTemporary(rt);

        return result;
    }

    void OnDestroy()
    {
        if (_scaledCursor != null)
        {
            Destroy(_scaledCursor);
        }
    }
}
