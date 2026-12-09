using UnityEngine;

public class iZombieSniperMenuUI : MonoBehaviour, TUIHandler
{
	public TUI m_TUI;

	private void Start()
	{
		m_TUI = TUI.Instance("TUI");
		m_TUI.SetHandler(this);
		Resources.UnloadUnusedAssets();
	}

	private void Update()
	{
		TUIInput[] input = TUIInputManager.GetInput();
		TUIInput[] array = input;
		for (int i = 0; i < array.Length; i++)
		{
			TUIInput tUIInput = array[i];
			if (tUIInput.inputType == TUIInputType.Ended)
			{
				iZombieSniperGameState gameState = iZombieSniperGameApp.GetInstance().m_GameState;
				if (gameState != null)
				{
					gameState.m_nCurStage = 0;
					gameState.SaveData();
					gameState.m_CartoonState = CartoonEnum.kGame;
					iZombieSniperGameApp.GetInstance().EnterScene(SceneEnum.kCartoon);
				}
				break;
			}
		}
	}

	public void HandleEvent(TUIControl control, int eventType, float wparam, float lparam, object data)
	{
	}
}
