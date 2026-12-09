using UnityEngine;

[RequireComponent(typeof(Camera))]
public class TUICamera : MonoBehaviour
{
    private int lastWidth = -1;
    private int lastHeight = -1;
    private bool savedLandscape;
    private int savedLayer;
    private int savedDepth;

    public void Initialize(bool landscape, int layer, int depth)
    {
        savedLandscape = landscape;
        savedLayer = layer;
        savedDepth = depth;
        lastWidth = Screen.width;
        lastHeight = Screen.height;

        float width;
        float height;
        bool hd;
        GetScreenInfo(out width, out height, out hd);
        if (landscape)
        {
            float num = width;
            width = height;
            height = num;
        }

        base.transform.localPosition = Vector3.zero;
        base.transform.localRotation = Quaternion.identity;
        base.transform.localScale = Vector3.one;

        Camera cam = base.GetComponent<Camera>();
        cam.clearFlags = CameraClearFlags.Nothing;
        cam.backgroundColor = Color.white;
        cam.nearClipPlane = -128f;
        cam.farClipPlane = 128f;
        cam.orthographic = true;
        cam.depth = depth;
        cam.cullingMask = 1 << layer;
        cam.rect = new Rect(0f, 0f, 1f, 1f);
        cam.ResetAspect();
        cam.orthographicSize = height / ((!hd) ? 2f : 4f);

    }

    private void Update()
    {
        if (Screen.width != lastWidth || Screen.height != lastHeight)
        {
            Initialize(savedLandscape, savedLayer, savedDepth);
        }
    }

    private void GetScreenInfo(out float width, out float height, out bool hd)
    {
        width = 640f;
        height = 960f;
        hd = true;
    }
}
