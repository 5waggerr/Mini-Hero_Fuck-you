using System.Collections.Generic;
using UnityEngine;

public class iPhoneInputMgr
{
    private static UITouchInner[] touches = new UITouchInner[0];
    private static UITouchInner[] touches0 = new UITouchInner[0];
    private static UITouchInner[] touches1 = new UITouchInner[1];
    private static UITouchInner[] touches2 = new UITouchInner[2];

    private static Vector2 lastMousePos = Vector2.zero;
    private static bool m_cursorLocked = false;
    private static bool m_aimTouchActive = false;
    private static Vector2 m_virtualAimPos = Vector2.zero;

    private static bool m_zoomTapActive = false;
    private static bool m_shootTapActive = false;
    private static bool m_swapTapActive = false;
    private static bool m_pauseTapActive = false;

    public static float MouseSensitivity = 15f;

    // Normalized button positions (0.0 to 1.0 of Screen.width / Screen.height)
    // Adjust slightly if needed to match your exact HUD button centers:
    private static readonly Vector2 SHOOT_NORM_POS = new Vector2(0.88f, 0.18f); // Bottom-right Shoot
    private static readonly Vector2 SWAP_NORM_POS = new Vector2(0.90f, 0.88f); // Top-right Weapon
    private static readonly Vector2 PAUSE_NORM_POS = new Vector2(0.06f, 0.92f); // Top-left Pause

    public static UITouchInner[] MockTouches()
    {
        if (Input.touches.Length > 0)
        {
            if (Input.touches.Length == 1)
            {
                CopyTouches(Input.touches, touches1);
                return touches1;
            }
            if (Input.touches.Length == 2)
            {
                CopyTouches(Input.touches, touches2);
                return touches2;
            }
            touches = new UITouchInner[Input.touches.Length];
            CopyTouches(Input.touches, touches);
            return touches;
        }

        // 0. F1 -> Toggle Cursor Lock
        if (Input.GetKeyDown(KeyCode.F1))
        {
            SetCursorLocked(!m_cursorLocked);
        }

        // Auto-unlock cursor if paused
        if (Time.timeScale == 0f && m_cursorLocked)
        {
            SetCursorLocked(false);
        }

        List<UITouchInner> list = new List<UITouchInner>();

        // 1. RIGHT CLICK -> Tap exact center of screen (fingerId 0, tapCount 2) to zoom without moving camera
        if (Input.GetMouseButtonDown(1))
        {
            Vector2 center = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            list.Add(MakeTouch(0, TouchPhase.Began, center, Vector2.zero, 2));
            m_zoomTapActive = true;
        }
        else if (m_zoomTapActive && Input.GetMouseButtonUp(1))
        {
            Vector2 center = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            list.Add(MakeTouch(0, TouchPhase.Ended, center, Vector2.zero, 2));
            m_zoomTapActive = false;
        }

        // 2. E KEY -> Tap top-right Weapon Swap UI
        HandleNormKeyTap(KeyCode.E, 3, SWAP_NORM_POS, ref m_swapTapActive, list);

        // 3. ESC KEY -> Tap top-left Pause UI & unlock cursor
        if (Input.GetKeyDown(KeyCode.Escape) && m_cursorLocked)
        {
            SetCursorLocked(false);
        }
        HandleNormKeyTap(KeyCode.Escape, 4, PAUSE_NORM_POS, ref m_pauseTapActive, list);

        // 4. LEFT CLICK -> Shoot when cursor is locked (gameplay), or normal mouse click when unlocked (menus)
        if (m_cursorLocked && Time.timeScale > 0f)
        {
            Vector2 shootPos = NormToScreen(SHOOT_NORM_POS);
            if (Input.GetMouseButtonDown(0))
            {
                list.Add(MakeTouch(2, TouchPhase.Began, shootPos, Vector2.zero, 1));
                m_shootTapActive = true;
            }
            else if (m_shootTapActive && Input.GetMouseButton(0))
            {
                list.Add(MakeTouch(2, TouchPhase.Stationary, shootPos, Vector2.zero, 1));
            }
            else if (m_shootTapActive && Input.GetMouseButtonUp(0))
            {
                list.Add(MakeTouch(2, TouchPhase.Ended, shootPos, Vector2.zero, 1));
                m_shootTapActive = false;
            }
        }
        else
        {
            // Normal cursor click/drag when unlocked (menus, shop, pause screen)
            Vector2 pos = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
            if (Input.GetMouseButtonDown(0))
            {
                lastMousePos = pos;
                list.Add(MakeTouch(0, TouchPhase.Began, pos, Vector2.zero, 1));
            }
            else if (Input.GetMouseButton(0))
            {
                Vector2 delta = pos - lastMousePos;
                lastMousePos = pos;
                TouchPhase phase = (delta.sqrMagnitude > 0.001f) ? TouchPhase.Moved : TouchPhase.Stationary;
                list.Add(MakeTouch(0, phase, pos, delta, 1));
            }
            else if (Input.GetMouseButtonUp(0))
            {
                Vector2 delta = pos - lastMousePos;
                lastMousePos = pos;
                list.Add(MakeTouch(0, TouchPhase.Ended, pos, delta, 1));
            }
        }

        // 5. LOCKED CURSOR MOUSE LOOK -> Simulates finger drag for camera aiming
        if (m_cursorLocked && Time.timeScale > 0f && !m_zoomTapActive)
        {
            Vector2 center = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            float mx = Input.GetAxis("Mouse X") * MouseSensitivity;
            float my = Input.GetAxis("Mouse Y") * MouseSensitivity;
            Vector2 delta = new Vector2(mx, my);

            if (!m_aimTouchActive)
            {
                m_virtualAimPos = center;
                list.Add(MakeTouch(0, TouchPhase.Began, m_virtualAimPos, Vector2.zero, 1));
                m_aimTouchActive = true;
            }
            else if (delta.sqrMagnitude > 0.0001f)
            {
                if (Mathf.Abs(m_virtualAimPos.x - center.x) > Screen.width * 0.25f ||
                    Mathf.Abs(m_virtualAimPos.y - center.y) > Screen.height * 0.25f)
                {
                    list.Add(MakeTouch(0, TouchPhase.Ended, m_virtualAimPos, Vector2.zero, 1));
                    m_virtualAimPos = center;
                    list.Add(MakeTouch(0, TouchPhase.Began, m_virtualAimPos, Vector2.zero, 1));
                }
                else
                {
                    m_virtualAimPos += delta;
                    list.Add(MakeTouch(0, TouchPhase.Moved, m_virtualAimPos, delta, 1));
                }
            }
        }
        else if (m_aimTouchActive)
        {
            list.Add(MakeTouch(0, TouchPhase.Ended, m_virtualAimPos, Vector2.zero, 1));
            m_aimTouchActive = false;
        }

        if (list.Count == 0)
        {
            return touches0;
        }
        return list.ToArray();
    }

    private static Vector2 NormToScreen(Vector2 norm)
    {
        return new Vector2(Screen.width * norm.x, Screen.height * norm.y);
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

    private static void HandleNormKeyTap(KeyCode key, int fingerId, Vector2 normPos, ref bool active, List<UITouchInner> list)
    {
        Vector2 btnPos = NormToScreen(normPos);
        if (Input.GetKeyDown(key))
        {
            list.Add(MakeTouch(fingerId, TouchPhase.Began, btnPos, Vector2.zero, 1));
            active = true;
        }
        else if (active && Input.GetKeyUp(key))
        {
            list.Add(MakeTouch(fingerId, TouchPhase.Ended, btnPos, Vector2.zero, 1));
            active = false;
        }
    }

    private static UITouchInner MakeTouch(int fingerId, TouchPhase phase, Vector2 pos, Vector2 delta, int tapCount)
    {
        UITouchInner t = default(UITouchInner);
        t.fingerId = fingerId;
        t.phase = phase;
        t.position = pos;
        t.deltaPosition = delta;
        t.deltaTime = Time.deltaTime;
        t.tapCount = tapCount;
        return t;
    }

    private static void CopyTouches(Touch[] src, UITouchInner[] dst)
    {
        for (int i = 0; i < src.Length; i++)
        {
            dst[i].deltaPosition = src[i].deltaPosition;
            dst[i].deltaTime = src[i].deltaTime;
            dst[i].fingerId = src[i].fingerId;
            dst[i].phase = src[i].phase;
            dst[i].position = src[i].position;
            dst[i].tapCount = src[i].tapCount;
        }
    }
}
