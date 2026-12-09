using UnityEngine;

public class iZombieSniperLoadUI : MonoBehaviour, TUIHandler
{
	public TUI m_TUI;

	public iZombieSniperGameState m_GameState;

	public GameObject[] m_AnimArray;

	private float m_fTimeCount;

	private int m_nCurIndex;

	private AsyncOperation m_Op;

	public void Start()
	{
		m_TUI = TUI.Instance("TUI");
		m_TUI.SetHandler(this);
		Resources.UnloadUnusedAssets();
		Initialize();
	}

	public void Initialize()
	{
		m_GameState = iZombieSniperGameApp.GetInstance().m_GameState;
		switch (m_GameState.m_LoadScene)
		{
		case SceneEnum.kGame:
			m_GameState.m_CurrScene = SceneEnum.kGame;
			m_Op = Application.LoadLevelAsync("Zombies.SceneGame");
			break;
		case SceneEnum.kMenu:
			m_GameState.m_CurrScene = SceneEnum.kMenu;
			m_Op = Application.LoadLevelAsync("Zombies.SceneMenu");
			break;
		case SceneEnum.kCartoon:
			m_GameState.m_CurrScene = SceneEnum.kCartoon;
			m_Op = Application.LoadLevelAsync("Zombies.SceneCartoon");
			break;
		case SceneEnum.kResult:
			m_GameState.m_CurrScene = SceneEnum.kResult;
			m_Op = Application.LoadLevelAsync("Zombies.SceneResult");
			break;
		}
		m_fTimeCount = 0f;
	}

	private void Update()
	{
	}

	private void FixedUpdate()
	{
		if (m_Op != null && !m_Op.isDone)
		{
			m_fTimeCount += Time.deltaTime;
			if (!(m_fTimeCount < 0.2f))
			{
				m_fTimeCount = 0f;
			}
		}
	}

	public void HandleEvent(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
	}
}
