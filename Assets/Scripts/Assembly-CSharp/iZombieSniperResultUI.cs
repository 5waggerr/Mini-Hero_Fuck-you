using UnityEngine;

public class iZombieSniperResultUI : MonoBehaviour, TUIHandler
{
	public enum SwitchState
	{
		None = 0,
		Switching = 1,
		Hold = 2
	}

	public TUI m_TUI;

	public TUIMeshSprite[] m_CartoonPic;

	public float AnimTime = 1f;

	public float HoldTime = 1f;

	private iZombieSniperGameState m_GameState;

	private SwitchState m_State;

	private int m_nLastIndex;

	private int m_nCurrIndex;

	private float m_fSwitchSpeed;

	private float m_fCurrAlpha;

	private float m_fHoldCount;

	private bool m_bShowResult;

	private GameObject m_Result;

	private TUIButtonClick m_btnMenu;

	private TUIButtonClick m_btnRetry;

	private TUIMeshText m_BestKill;

	private TUIMeshText m_CurrKill;

	private TUIMeshText m_KillNpc1;

	private TUIMeshText m_KillNpc2;

	private TUIMeshText m_KillNpc3;

	private TUIMeshText m_KillNpc4;

	private void Start()
	{
		Resources.UnloadUnusedAssets();
		m_GameState = iZombieSniperGameApp.GetInstance().m_GameState;
		m_TUI = TUI.Instance("TUI");
		m_TUI.SetHandler(this);
		m_fSwitchSpeed = 1f / AnimTime;
		m_fHoldCount = HoldTime;
		m_nLastIndex = -1;
		m_nCurrIndex = -1;
		SwitchCartoon(0);
		m_Result = GameObject.Find("dlgResult");
		if (!(m_Result == null))
		{
			Transform transform = null;
			transform = m_Result.transform.Find("btnMenu");
			if (transform != null)
			{
				m_btnMenu = transform.GetComponent<TUIButtonClick>();
			}
			transform = m_Result.transform.Find("btnRetry");
			if (transform != null)
			{
				m_btnRetry = transform.GetComponent<TUIButtonClick>();
			}
			transform = m_Result.transform.Find("dlgBestKill/txtValue");
			if (transform != null)
			{
				m_BestKill = transform.GetComponent<TUIMeshText>();
			}
			transform = m_Result.transform.Find("dlgCurrKill/txtValue");
			if (transform != null)
			{
				m_CurrKill = transform.GetComponent<TUIMeshText>();
			}
			transform = m_Result.transform.Find("dlgKillNpc1/txtValue");
			if (transform != null)
			{
				m_KillNpc1 = transform.GetComponent<TUIMeshText>();
			}
			transform = m_Result.transform.Find("dlgKillNpc2/txtValue");
			if (transform != null)
			{
				m_KillNpc2 = transform.GetComponent<TUIMeshText>();
			}
			transform = m_Result.transform.Find("dlgKillNpc3/txtValue");
			if (transform != null)
			{
				m_KillNpc3 = transform.GetComponent<TUIMeshText>();
			}
			transform = m_Result.transform.Find("dlgKillNpc4/txtValue");
			if (transform != null)
			{
				m_KillNpc4 = transform.GetComponent<TUIMeshText>();
			}
			ShowResult(false);
		}
	}

	private void Update()
	{
		TUIInput[] input = TUIInputManager.GetInput();
		TUIInput[] array = input;
		for (int i = 0; i < array.Length; i++)
		{
			TUIInput input2 = array[i];
			if (m_TUI.HandleInput(input2) || input2.inputType != TUIInputType.Ended)
			{
				continue;
			}
			if (m_nCurrIndex + 1 >= m_CartoonPic.Length)
			{
				if (!m_bShowResult)
				{
					ShowResult(true);
				}
			}
			else
			{
				SwitchCartoon(m_nCurrIndex + 1);
			}
			break;
		}
		if (m_State == SwitchState.Switching)
		{
			UpdateCartoonSwitch(Time.deltaTime);
		}
		else
		{
			if (m_State != SwitchState.Hold)
			{
				return;
			}
			m_fHoldCount -= Time.deltaTime;
			if (!(m_fHoldCount <= 0f))
			{
				return;
			}
			if (m_nCurrIndex + 1 >= m_CartoonPic.Length)
			{
				if (!m_bShowResult)
				{
					ShowResult(true);
				}
			}
			else
			{
				SwitchCartoon(m_nCurrIndex + 1);
			}
		}
	}

	public void HandleEvent(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
		if (eventType == 3)
		{
			if (control.name == "btnMenu")
			{
				iZombieSniperGameApp.GetInstance().PlayAudio("UIClickGeneral");
				iZombieSniperGameApp.GetInstance().EnterScene(SceneEnum.kMenu);
			}
			else if (control.name == "btnRetry")
			{
				iZombieSniperGameApp.GetInstance().PlayAudio("UIClickGeneral");
				iZombieSniperGameApp.GetInstance().EnterScene(SceneEnum.kGame);
			}
		}
	}

	private void SwitchCartoon(int nIndex, bool bAnim = true)
	{
		if (m_State == SwitchState.Switching)
		{
			m_State = SwitchState.Hold;
			m_fHoldCount = HoldTime;
			ShowCartoon(m_nLastIndex, false);
			ShowCartoon(m_nCurrIndex, true);
		}
		m_nLastIndex = m_nCurrIndex;
		m_nCurrIndex = nIndex;
		if (bAnim)
		{
			m_State = SwitchState.Switching;
			m_fCurrAlpha = 0f;
			SetCarttonAlpha(m_nLastIndex, 1f);
			SetCarttonAlpha(m_nCurrIndex, m_fCurrAlpha);
			ShowCartoon(m_nCurrIndex, true);
		}
		else
		{
			m_State = SwitchState.Hold;
			m_fHoldCount = HoldTime;
			ShowCartoon(m_nLastIndex, false);
			ShowCartoon(m_nCurrIndex, true);
		}
	}

	private void UpdateCartoonSwitch(float deltaTime)
	{
		if (m_State != 0)
		{
			m_fCurrAlpha += m_fSwitchSpeed * deltaTime;
			SetCarttonAlpha(m_nLastIndex, 1f - m_fCurrAlpha);
			SetCarttonAlpha(m_nCurrIndex, m_fCurrAlpha);
			if (m_fCurrAlpha >= 1f)
			{
				ShowCartoon(m_nLastIndex, false);
				ShowCartoon(m_nCurrIndex, true);
				m_State = SwitchState.Hold;
				m_fHoldCount = HoldTime;
			}
		}
	}

	private void SetCarttonAlpha(int nIndex, float alpha)
	{
		if (nIndex >= 0 && nIndex < m_CartoonPic.Length)
		{
			m_CartoonPic[nIndex].color.a = alpha;
		}
	}

	private void ShowCartoon(int nIndex, bool bShow)
	{
		if (nIndex >= 0 && nIndex < m_CartoonPic.Length)
		{
			m_CartoonPic[nIndex].gameObject.active = bShow;
		}
	}

	private void ShowResult(bool bShow)
	{
		iZombieSniperGameApp.GetInstance().EnterScene(SceneEnum.kMenu);
	}
}
