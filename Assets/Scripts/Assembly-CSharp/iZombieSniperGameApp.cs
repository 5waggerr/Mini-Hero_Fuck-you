using System;
using UnityEngine;

public class iZombieSniperGameApp
{
	private static iZombieSniperGameApp m_Instance;

	public iZombieSniperGameState m_GameState;

	public iZombieSniperGameSceneBase m_GameScene;

	public iZombieSniperGunCenter m_GunCenter;

	public iZombieSniperIconCenter m_IconCenter;

	public iZombieSniperGridInfoCenter m_GridInfoCenter;

	public iZombieSniperZombieWaveCenter m_ZombieWaveCenter;

	public iZombieSniperWayPointCenter m_WayPointCenter;

	public GameObject m_SoundControllerObject;

	public TAudioController m_SoundController;

	public bool m_bSoundSwitch;

	public static iZombieSniperGameApp GetInstance()
	{
		if (m_Instance == null)
		{
			m_Instance = new iZombieSniperGameApp();
			m_Instance.Initialize();
		}
		return m_Instance;
	}

	public void Initialize()
	{
		m_GunCenter = new iZombieSniperGunCenter();
		m_GunCenter.Initialize();
		m_GameState = new iZombieSniperGameState();
		m_GameState.Initialize();
		m_IconCenter = new iZombieSniperIconCenter();
		m_IconCenter.Initialize();
		m_SoundControllerObject = new GameObject("soundcontroller");
		UnityEngine.Object.DontDestroyOnLoad(m_SoundControllerObject);
		m_SoundController = m_SoundControllerObject.AddComponent<TAudioController>();
		m_bSoundSwitch = true;
		m_GridInfoCenter = new iZombieSniperGridInfoCenter();
		m_ZombieWaveCenter = new iZombieSniperZombieWaveCenter();
		m_WayPointCenter = new iZombieSniperWayPointCenter();
		Screen.sleepTimeout = -1;
	}

	public void CreateScene(int nStage)
	{
		m_GridInfoCenter.Initialize();
		m_GridInfoCenter.LoadData(nStage);
		m_ZombieWaveCenter.Initialize();
		m_ZombieWaveCenter.LoadData(nStage);
		m_WayPointCenter.Initialize();
		m_WayPointCenter.LoadWayPoint(nStage);
		switch (nStage)
		{
		case 0:
			m_GameScene = new iZombieSniperGameScene();
			break;
		default:
			m_GameScene = new iZombieSniperGameScene();
			break;
		case 1:
			break;
		}
		m_GameScene.Initialize();
		m_GameScene.ResetData();
		m_GameScene.StartGame();
		m_GameState.m_fTimeInGameScene = 0f;
		Resources.UnloadUnusedAssets();
		GC.Collect();
	}

	public void DestroyScene()
	{
		if (m_GameScene != null)
		{
			if (m_GameScene.m_GameSceneUI != null)
			{
				m_GameScene.m_GameSceneUI.Destroy();
				m_GameScene.m_GameSceneUI = null;
			}
			m_GameScene.Destroy();
			m_GameScene = null;
		}
		if (m_GridInfoCenter != null)
		{
			m_GridInfoCenter.Destroy();
		}
		if (m_ZombieWaveCenter != null)
		{
			m_ZombieWaveCenter.Destroy();
		}
		if (m_WayPointCenter != null)
		{
			m_WayPointCenter.Destroy();
		}
		m_GameState.m_fTimeInGameScene = 0f;
		Resources.UnloadUnusedAssets();
		GC.Collect();
	}

	public void Loop()
	{
		if (m_GameScene != null)
		{
			m_GameScene.Update(Time.deltaTime);
		}
		if (m_GridInfoCenter != null)
		{
		}
		if (Input.GetKeyDown(KeyCode.Alpha1))
		{
		}
		if (!Input.GetKeyDown(KeyCode.Alpha2))
		{
		}
	}

	public void OnApplicationPause(bool bPause)
	{
		if (m_GameScene != null && bPause)
		{
			if (m_GameScene.m_GameSceneUI != null)
			{
				m_GameScene.m_GameSceneUI.ShowCursor(true);
			}
			m_GameScene.SetGamePause(true);
		}
		if (m_GameState != null && !bPause && m_GameState.m_nEnterGameCount != -1)
		{
			m_GameState.m_nEnterGameCount++;
		}
	}

	public string GetKey()
	{
		return "0123456789ABC";
	}

	public void PlayMusic(SceneEnum currScene, SceneEnum scene)
	{
		if (!m_bSoundSwitch)
		{
			m_bSoundSwitch = true;
		}
		else if (scene == SceneEnum.kGame)
		{
			ClearAudio(string.Empty);
		}
		else if (currScene != SceneEnum.kGame)
		{
		}
	}

	public void EnterScene(SceneEnum scene, bool bNeedBack = true, int nBackSceneEnum = 0)
	{
		Debug.Log(string.Concat(m_GameState.m_CurrScene, " go to ", scene));
		PlayMusic(m_GameState.m_CurrScene, scene);
		if (m_GameState.m_CurrScene == SceneEnum.kGame)
		{
			DestroyScene();
		}
		if (bNeedBack && m_GameState.m_CurrScene != 0)
		{
			if (nBackSceneEnum != 0)
			{
				m_GameState.m_LastScene = (SceneEnum)nBackSceneEnum;
			}
			else
			{
				m_GameState.m_LastScene = m_GameState.m_CurrScene;
			}
		}
		else
		{
			m_GameState.m_LastScene = SceneEnum.kNone;
		}
		switch (scene)
		{
		case SceneEnum.kGame:
			m_GameState.m_CurrScene = SceneEnum.kLoad;
			m_GameState.m_LoadScene = SceneEnum.kGame;
			Application.LoadLevel("Zombies.SceneLoad");
			break;
		case SceneEnum.kMenu:
			if (m_GameState.m_CurrScene == SceneEnum.kOptions)
			{
				m_GameState.m_CurrScene = SceneEnum.kMenu;
				Application.LoadLevel("Zombies.SceneMenu");
			}
			else
			{
				m_GameState.m_CurrScene = SceneEnum.kLoad;
				m_GameState.m_LoadScene = SceneEnum.kMenu;
				Application.LoadLevel("Zombies.SceneLoad");
			}
			break;
		case SceneEnum.kCartoon:
			m_GameState.m_CurrScene = SceneEnum.kLoad;
			m_GameState.m_LoadScene = SceneEnum.kCartoon;
			Application.LoadLevel("Zombies.SceneLoad");
			break;
		case SceneEnum.kResult:
			m_GameState.m_CurrScene = SceneEnum.kLoad;
			m_GameState.m_LoadScene = SceneEnum.kResult;
			Application.LoadLevel("Zombies.SceneLoad");
			break;
		}
	}

	public void BackScene()
	{
		if (m_GameState.m_LastScene == SceneEnum.kNone)
		{
			EnterScene(SceneEnum.kMenu);
		}
		else
		{
			EnterScene(m_GameState.m_LastScene, false);
		}
	}

	public int GetCanBuyCount()
	{
		if (m_GameState == null || m_GunCenter == null)
		{
			return 0;
		}
		int num = 0;
		foreach (iWeaponInfoBase value in m_GunCenter.m_WeaponInfoBase.Values)
		{
			if ((!value.IsConditionInno() || m_GameState.m_nSaveInnoTotalNum >= value.m_nCondValue) && m_GunCenter.GetWeaponData(value.m_nWeaponID) == null && ((value.m_bGodPrice && m_GameState.m_nPlayerTotalGod >= value.m_nPrice) || (!value.m_bGodPrice && m_GameState.m_nPlayerTotalCash >= value.m_nPrice)))
			{
				num++;
			}
		}
		int num2 = 0;
		num2 = GetPrice(PowerUpEnum.Telephone_Booth_Dmg, m_GameState.m_nTowerLvl);
		if (false || m_GameState.m_nPlayerTotalCash >= num2)
		{
			num++;
		}
		num2 = GetPrice(PowerUpEnum.Telephone_Booth_Bullet);
		if (m_GameState.m_nTowerLvl > 0 && (false || m_GameState.m_nPlayerTotalCash >= num2))
		{
			num++;
		}
		num2 = GetPrice(PowerUpEnum.LandMine);
		if (false || m_GameState.m_nPlayerTotalCash >= num2)
		{
			num++;
		}
		num2 = GetPrice(PowerUpEnum.AirStrike);
		if ((true && m_GameState.m_nPlayerTotalGod >= num2) ? true : false)
		{
			num++;
		}
		return num;
	}

	public int GetCanBuyCount(GameShopStage nStage)
	{
		if (m_GameState == null || m_GunCenter == null)
		{
			return 0;
		}
		int num = 0;
		if (nStage != GameShopStage.DEFENCE)
		{
			foreach (iWeaponInfoBase value in m_GunCenter.m_WeaponInfoBase.Values)
			{
				if ((!value.IsConditionInno() || m_GameState.m_nSaveInnoTotalNum >= value.m_nCondValue) && m_GunCenter.GetWeaponData(value.m_nWeaponID) == null && (!value.IsRifle() || nStage == GameShopStage.SNIPER) && (!value.IsAutoShoot() || nStage == GameShopStage.AUTOSHOOT) && ((!value.IsRocket() && !value.IsThrowMine()) || nStage == GameShopStage.BAZOOKA) && ((value.m_bGodPrice && m_GameState.m_nPlayerTotalGod >= value.m_nPrice) || (!value.m_bGodPrice && m_GameState.m_nPlayerTotalCash >= value.m_nPrice)))
				{
					num++;
				}
			}
		}
		else
		{
			int num2 = 0;
			num2 = GetPrice(PowerUpEnum.Telephone_Booth_Dmg, m_GameState.m_nTowerLvl);
			if (false || m_GameState.m_nPlayerTotalCash >= num2)
			{
				num++;
			}
			num2 = GetPrice(PowerUpEnum.Telephone_Booth_Bullet);
			if (m_GameState.m_nTowerLvl > 0 && (false || m_GameState.m_nPlayerTotalCash >= num2))
			{
				num++;
			}
			num2 = GetPrice(PowerUpEnum.LandMine);
			if (false || m_GameState.m_nPlayerTotalCash >= num2)
			{
				num++;
			}
			num2 = GetPrice(PowerUpEnum.AirStrike);
			if ((true && m_GameState.m_nPlayerTotalGod >= num2) ? true : false)
			{
				num++;
			}
		}
		return num;
	}

	public void PlayAudio(string sName)
	{
		if (!(m_SoundControllerObject == null))
		{
			GameObject gameObject = GameObject.Find("Main Camera");
			if (!(gameObject == null))
			{
				m_SoundControllerObject.transform.position = gameObject.transform.position;
				m_SoundControllerObject.transform.eulerAngles = gameObject.transform.eulerAngles;
				m_SoundController.PlayAudio(sName);
			}
		}
	}

	public void StopAudio(string sName)
	{
		if (!(m_SoundControllerObject == null))
		{
			m_SoundController.StopAudio(sName);
		}
	}

	public void ClearAudio(string sExcept = "")
	{
		Debug.Log("clearaudio except " + sExcept);
		if (m_SoundControllerObject == null)
		{
			return;
		}
		Transform transform = m_SoundControllerObject.transform.Find("Audio");
		if (transform == null)
		{
			return;
		}
		Debug.Log("ClearAudio");
		foreach (Transform item in transform)
		{
			if (!(item.name == "UIClickGeneral") && sExcept != item.name)
			{
				StopAudio(item.name);
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}
	}

	public int GetPrice(PowerUpEnum nType, int nReserves = 0)
	{
		switch (nType)
		{
		case PowerUpEnum.Telephone_Booth_Dmg:
			switch (nReserves)
			{
			case 0:
				return 2000;
			case 1:
				return 3000;
			case 2:
				return 4000;
			case 3:
				return 5000;
			case 4:
				return 8000;
			}
			break;
		case PowerUpEnum.Telephone_Booth_Bullet:
			return 1000;
		case PowerUpEnum.LandMine:
			return 1000;
		case PowerUpEnum.AirStrike:
			return 1;
		case PowerUpEnum.InnoKiller:
			return 1000;
		}
		return 99999999;
	}
}
