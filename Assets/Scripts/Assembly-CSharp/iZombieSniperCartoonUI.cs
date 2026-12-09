using UnityEngine;

public class iZombieSniperCartoonUI : MonoBehaviour, TUIHandler
{
	public TUI m_TUI;

	private iZombieSniperGameState m_GameState;

	private bool m_bVideo;

	private bool m_bEnter;

	private float m_fTimeCount;

	private void Start()
	{
		m_TUI = TUI.Instance("TUI");
		m_TUI.SetHandler(this);
		m_GameState = iZombieSniperGameApp.GetInstance().m_GameState;
		m_bVideo = false;
		m_bEnter = false;
		m_fTimeCount = 0f;
		Resources.UnloadUnusedAssets();
	}

	private void Update()
	{
		if (m_bEnter)
		{
			return;
		}
		m_fTimeCount += Time.deltaTime;
		if (!m_bVideo)
		{
			if (m_fTimeCount >= 0.1f)
			{
				Debug.Log(m_GameState.m_CartoonState);
				switch (m_GameState.m_CartoonState)
				{
				case CartoonEnum.kGame:
					XAdManagerWrapper.SetVideoFile("XAdVideo.m4v");
					XAdManagerWrapper.ShowVideoAdLocal();
					break;
				case CartoonEnum.kWin:
					XAdManagerWrapper.SetVideoFile("XAdVideo_win.m4v");
					XAdManagerWrapper.ShowVideoAdLocal();
					break;
				case CartoonEnum.kLose:
					XAdManagerWrapper.SetVideoFile("XAdVideo_lose.m4v");
					XAdManagerWrapper.ShowVideoAdLocal();
					break;
				}
				m_bVideo = true;
			}
		}
		else if (m_fTimeCount >= 0.5f)
		{
			switch (m_GameState.m_CartoonState)
			{
			case CartoonEnum.kGame:
				iZombieSniperGameApp.GetInstance().EnterScene(SceneEnum.kGame);
				break;
			case CartoonEnum.kWin:
			case CartoonEnum.kLose:
				iZombieSniperGameApp.GetInstance().EnterScene(SceneEnum.kMenu);
				break;
			}
			m_bEnter = true;
		}
	}

	public void HandleEvent(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
	}
}
