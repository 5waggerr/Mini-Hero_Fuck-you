using System.Collections.Generic;
using UnityEngine;

internal class TUIInputManagerWindows
{
    private static TUIInput[] m_input = new TUIInput[0];
    private static bool m_leftDown = false;
    private static Vector2 m_lastPosition = Vector2.zero;

    private static bool m_zoomTapActive = false;
    private static bool m_shootTapActive = false;
    private static bool m_swapTapActive = false;
    private static bool m_pauseTapActive = false;
    private static bool m_cursorLocked = false;

    private enum HudCorner
    {
        BottomRight, // Shoot
        TopRight,    // Weapon Swap
        TopLeft      // Pause
    }

    public static void UpdateInput()
    {
        // 0. F1 KEY -> Toggle cursor lock & visibility
        if (Input.GetKeyDown(KeyCode.F1))
        {
            SetCursorLocked(!m_cursorLocked);
        }

        List<TUIInput> inputs = new List<TUIInput>();

        // 1. RIGHT CLICK -> Tap exact center of screen to zoom without shifting aim
        if (Input.GetMouseButtonDown(1))
        {
            Vector2 center = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            inputs.Add(CreateInput(1, TUIInputType.Began, center));
            m_zoomTapActive = true;
        }
        else if (m_zoomTapActive && Input.GetMouseButtonUp(1))
        {
            Vector2 center = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            inputs.Add(CreateInput(1, TUIInputType.Ended, center));
            m_zoomTapActive = false;
        }

        // 2. LEFT CLICK -> Trigger Shoot button in gameplay (unless paused/in menu)
        Vector2 shootScreenPos;
        bool hasShootBtn = TryGetCornerControlScreenPos(HudCorner.BottomRight, out shootScreenPos);

        if (hasShootBtn && Time.timeScale > 0f)
        {
            if (Input.GetMouseButtonDown(0))
            {
                inputs.Add(CreateInput(2, TUIInputType.Began, shootScreenPos));
                m_shootTapActive = true;
            }
            else if (m_shootTapActive && Input.GetMouseButtonUp(0))
            {
                inputs.Add(CreateInput(2, TUIInputType.Ended, shootScreenPos));
                m_shootTapActive = false;
            }
        }
        else
        {
            if (Input.GetMouseButton(0))
            {
                Vector2 mousePos = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
                if (!m_leftDown)
                {
                    inputs.Add(CreateInput(0, TUIInputType.Began, mousePos));
                    m_leftDown = true;
                    m_lastPosition = mousePos;
                }
                else if (mousePos != m_lastPosition)
                {
                    inputs.Add(CreateInput(0, TUIInputType.Moved, mousePos));
                    m_lastPosition = mousePos;
                }
            }
            else if (m_leftDown)
            {
                Vector2 mousePos = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
                inputs.Add(CreateInput(0, TUIInputType.Ended, mousePos));
                m_leftDown = false;
            }
        }

        // 3. E KEY -> Tap top-right Weapon Swap UI
        HandleCornerKey(KeyCode.E, 3, HudCorner.TopRight, ref m_swapTapActive, inputs);

        // 4. ESC KEY -> Tap top-left Pause UI (and unlock cursor if locked)
        if (Input.GetKeyDown(KeyCode.Escape) && m_cursorLocked)
        {
            SetCursorLocked(false);
        }
        HandleCornerKey(KeyCode.Escape, 4, HudCorner.TopLeft, ref m_pauseTapActive, inputs);

        m_input = inputs.ToArray();
        Debug.Log("Windows Input Running");
    }

    private static void SetCursorLocked(bool locked)
    {
        m_cursorLocked = locked;
#if UNITY_5_0_OR_NEWER
		Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
		Cursor.visible = !locked;
#else
        Screen.lockCursor = locked;
#endif
    }

    private static void HandleCornerKey(KeyCode key, int fingerId, HudCorner corner, ref bool tapActive, List<TUIInput> inputs)
    {
        Vector2 btnPos;
        if (Input.GetKeyDown(key) && TryGetCornerControlScreenPos(corner, out btnPos))
        {
            inputs.Add(CreateInput(fingerId, TUIInputType.Began, btnPos));
            tapActive = true;
        }
        else if (tapActive && Input.GetKeyUp(key))
        {
            if (!TryGetCornerControlScreenPos(corner, out btnPos))
            {
                btnPos = Vector2.zero;
            }
            inputs.Add(CreateInput(fingerId, TUIInputType.Ended, btnPos));
            tapActive = false;
        }
    }

    private static bool TryGetCornerControlScreenPos(HudCorner corner, out Vector2 screenPos)
    {
        screenPos = Vector2.zero;
        TUICamera tuiCam = Object.FindObjectOfType(typeof(TUICamera)) as TUICamera;
        if (tuiCam == null)
        {
            return false;
        }

        TUIControl[] controls = Object.FindObjectsOfType(typeof(TUIControl)) as TUIControl[];
        if (controls == null || controls.Length == 0)
        {
            return false;
        }

        Camera cam = tuiCam.GetComponent<Camera>();
        TUIControl best = null;
        float bestScore = float.MinValue;

        for (int i = 0; i < controls.Length; i++)
        {
            TUIControl ctrl = controls[i];
            if (ctrl == null || !ctrl.gameObject.activeInHierarchy)
            {
                continue;
            }

            Vector3 pos = ctrl.transform.position;
            if (Mathf.Abs(pos.x) < 10f && Mathf.Abs(pos.y) < 10f)
            {
                continue;
            }

            float score = float.MinValue;
            if (corner == HudCorner.BottomRight && pos.x > 0f && pos.y < 0f)
            {
                score = pos.x - pos.y;
            }
            else if (corner == HudCorner.TopRight && pos.x > 0f && pos.y > 0f)
            {
                score = pos.x + pos.y;
            }
            else if (corner == HudCorner.TopLeft && pos.x < 0f && pos.y > 0f)
            {
                score = -pos.x + pos.y;
            }

            if (score > bestScore)
            {
                bestScore = score;
                best = ctrl;
            }
        }

        if (best == null)
        {
            return false;
        }

        Vector3 sp = cam.WorldToScreenPoint(best.transform.position);
        screenPos = new Vector2(sp.x, sp.y);
        return true;
    }

    private static TUIInput CreateInput(int fingerId, TUIInputType type, Vector2 pos)
    {
        TUIInput input = default(TUIInput);
        input.fingerId = fingerId;
        input.inputType = type;
        input.position = pos;
        return input;
    }

    public static TUIInput[] GetInput()
    {
        return m_input;
    }
}
