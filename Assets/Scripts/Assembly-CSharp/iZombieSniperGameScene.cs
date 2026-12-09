using System.Collections;
using UnityEngine;

public class iZombieSniperGameScene : iZombieSniperGameSceneBase
{
	public enum MovieState
	{
		kMovieSTEP1 = 0,
		kMovieSTEP2 = 1,
		kMovieSTEP3 = 2,
		kMovieSTEP4 = 3,
		kMovieSTEP5 = 4,
		kMovieEnd = 5
	}

	public GameObject m_MainChar;

	public iZombieSniperGameHelp m_GameHelp;

	public iZombieSniperTruck m_iTruckScript;

	public GameObject m_SearchLight1;

	public GameObject m_SearchLight2;

	public GameObject m_SearchLightL1_1;

	public GameObject m_SearchLightL1_2;

	public GameObject m_SearchLightL2_1;

	public GameObject m_SearchLightL2_2;

	public GameObject m_SearchLightP1;

	public GameObject m_SearchLightP2;

	public GameObject m_Ahhhh;

	public ArrayList m_UnFireList;

	public ArrayList m_FireList;

	public GameObject m_GroundFire;

	public GameObject m_TNT;

	public GameObject m_Truck;

	public GameObject m_TruckDestroy;

	public bool m_bTruckBoom;

	public Vector3 m_v3TruckPos = Vector3.zero;

	private GameObject m_TruckFire;

	private ParticleEmitter m_Emitter1;

	private ParticleEmitter m_Emitter2;

	private ParticleEmitter m_Emitter3;

	private float m_fSmokeCount;

	public MovieState m_MovieState;

	private float m_fMovieTime;

	private bool m_bMovieKillZombie;

	private bool m_bZombieSound;

	private bool m_bInnoSound;

	private bool m_bIntroSound;

	private float m_fEndTime;

	public float m_fContainerAnimTime;

	public float m_fLidAnimTime;

	public float m_fTruckAnimTime;

	public float m_fSlowTimeRate = 0.1f;

	public float m_fAnimStopVoice;

	public override void Initialize()
	{
		if (m_MainChar == null)
		{
			m_MainChar = GameObject.Find("MainChar");
		}
		if (m_GameHelp == null)
		{
			m_GameHelp = new iZombieSniperGameHelp();
		}
		base.Initialize();
		m_MainChar.SetActiveRecursively(false);
		m_GameHelp.Initialize();
		if (m_iTruckScript == null)
		{
			GameObject gameObject = GameObject.Find("truck");
			m_iTruckScript = gameObject.GetComponent<iZombieSniperTruck>();
		}
		m_iTruckScript.Initialize(20f);
		if (m_SearchLight1 == null)
		{
			m_SearchLight1 = GameObject.Find("searchlight_01");
			Transform transform = null;
			transform = m_SearchLight1.transform.Find("light_01");
			if (transform != null)
			{
				m_SearchLightL1_1 = transform.gameObject;
				m_SearchLightL1_1.active = false;
			}
			transform = m_SearchLight1.transform.Find("light_02");
			if (transform != null)
			{
				m_SearchLightL1_2 = transform.gameObject;
				m_SearchLightL1_2.active = false;
			}
			if (m_SearchLightP1 == null)
			{
				m_SearchLightP1 = GameObject.Find("searchlight_effect_01");
				m_SearchLightP1.active = false;
			}
		}
		if (m_SearchLight2 == null)
		{
			m_SearchLight2 = GameObject.Find("searchlight_02");
			Transform transform2 = null;
			transform2 = m_SearchLight2.transform.Find("light_01");
			if (transform2 != null)
			{
				m_SearchLightL2_1 = transform2.gameObject;
				m_SearchLightL2_1.active = false;
			}
			transform2 = m_SearchLight2.transform.Find("light_02");
			if (transform2 != null)
			{
				m_SearchLightL2_2 = transform2.gameObject;
				m_SearchLightL2_2.active = false;
			}
			if (m_SearchLightP2 == null)
			{
				m_SearchLightP2 = GameObject.Find("searchlight_effect_02");
				m_SearchLightP2.active = false;
			}
		}
		if (m_Ahhhh == null)
		{
			m_Ahhhh = GameObject.Find("ah_pfb");
		}
		if (m_Truck == null)
		{
			m_Truck = GameObject.Find("truck");
			m_v3TruckPos = m_Truck.transform.position;
		}
		if (m_TruckFire == null)
		{
			m_TruckFire = (GameObject)Object.Instantiate(m_PerfabManager.m_TruckFire, m_v3TruckPos + new Vector3(0f, 3f, 0f), Quaternion.identity);
			Transform transform3 = m_TruckFire.transform.Find("combustion_01");
			if (transform3 != null)
			{
				m_Emitter1 = transform3.GetComponent<ParticleEmitter>();
			}
			transform3 = m_TruckFire.transform.Find("combustion_02");
			if (transform3 != null)
			{
				m_Emitter2 = transform3.GetComponent<ParticleEmitter>();
			}
			transform3 = m_TruckFire.transform.Find("combustion_03");
			if (transform3 != null)
			{
				m_Emitter3 = transform3.GetComponent<ParticleEmitter>();
			}
		}
		m_TruckFire.SetActiveRecursively(false);
		m_Emitter1.emit = false;
		m_Emitter2.emit = false;
		m_Emitter3.emit = false;
		if (m_TruckDestroy == null)
		{
			m_TruckDestroy = GameObject.Find("truck_01");
		}
		if (m_UnFireList == null)
		{
			GameObject gameObject2 = GameObject.Find("Zombie Sniper_3D");
			m_UnFireList = new ArrayList();
			m_FireList = new ArrayList();
			if (gameObject2 != null)
			{
				foreach (Transform item in gameObject2.transform)
				{
					if (item.name.IndexOf("tree_t_fire") != -1)
					{
						m_FireList.Add(item.gameObject);
						int num = item.name.LastIndexOf('e');
						string text = item.name.Substring(num + 1, item.name.Length - num - 1);
						string name = "tree_t_" + text;
						GameObject gameObject3 = GameObject.Find(name);
						if (gameObject3 != null)
						{
							m_UnFireList.Add(gameObject3);
						}
					}
					else if (item.name == "tree_t_80")
					{
						m_UnFireList.Add(item.gameObject);
					}
					else if (item.name == "gound_02")
					{
						m_GroundFire = item.gameObject;
					}
				}
			}
			m_UnFireList.TrimToSize();
			m_FireList.TrimToSize();
		}
		if (m_TNT == null)
		{
			m_TNT = GameObject.Find("LandMine");
		}
		SetFireSceneShow(false);
		m_v3EndPoint = new Vector3(-77f, 0f, -20f);
		m_fWarningDis = 20f;
		m_CameraScript.SetRotateLimit(8f, 53f, 58f, 213f);
	}

	public override void Destroy()
	{
		if (m_GameHelp != null)
		{
			m_GameHelp.Destroy();
			m_GameHelp = null;
		}
		base.Destroy();
	}

	public override void ResetData()
	{
		base.ResetData();
		m_bMovieKillZombie = false;
		m_bZombieSound = false;
		m_bInnoSound = false;
		m_bIntroSound = false;
		m_Ahhhh.GetComponent<Animation>().Stop("ah");
		m_Ahhhh.SetActiveRecursively(false);
		m_SearchLightL1_1.active = false;
		m_SearchLightL1_2.active = false;
		m_SearchLightL2_1.active = false;
		m_SearchLightL2_2.active = false;
		m_SearchLightP1.active = false;
		m_SearchLightP2.active = false;
		m_SearchLightP1.GetComponent<Animation>().Stop("light_01");
		m_SearchLightP2.GetComponent<Animation>().Stop("light_02");
		GameObject gameObject = GameObject.Find("Zombie Sniper_3D");
		if (gameObject != null)
		{
			Transform transform = gameObject.transform.Find("sundry_00");
			if (transform != null)
			{
				transform.gameObject.active = true;
			}
		}
		m_Truck.SetActiveRecursively(true);
		m_TruckDestroy.SetActiveRecursively(false);
		PlaySceneAnim(m_Truck, "truck", true, 1f);
		m_bTruckBoom = false;
		if (m_GameState.m_nMineCount > 0)
		{
			m_MineState = MineState.READY;
			if (m_TNT != null)
			{
				m_TNT.SetActiveRecursively(true);
			}
		}
		else
		{
			m_MineState = MineState.NONE;
			if (m_TNT != null)
			{
				m_TNT.SetActiveRecursively(false);
			}
		}
	}

	public override void StartGame()
	{
		ResetData();
		AddOilCan(50f, 10f);
		AddOilCan(50f, 10f);
		AddOilCan(50f, 10f);
		AddOilCan(50f, 10f);
		m_ZombieWaveCenter.LoadZombieWaveInfoList(m_GameState.m_nCurStage);
		m_ZobieWaveManager.Initialize();
		m_ZombieWaveCenter.LoadLogicWaveInfo(m_GameState.m_nCurStage);
		m_ZobieWaveManagerLogic.Initialize();
		m_fEndTime = 600f;
		SetGameState(State.kGaming);
		iZombieSniperGameApp.GetInstance().m_bSoundSwitch = true;
		m_GameSceneUI.ShowCursor(false);
	}

	public override void ReadyGameOver(Vector3 v3LookPoint)
	{
		if (m_OilCanMap.Count == 0 && m_TruckDestroy.active)
		{
			m_GameState.m_bDestroyAllBoomer = true;
		}
		if (m_bUsedACE)
		{
			m_GameState.m_bUseAirStrike = m_bUsedACE;
		}
		base.ReadyGameOver(v3LookPoint);
		if (v3LookPoint != Vector3.zero)
		{
			m_fGameOveringTime = 2f;
			m_CameraScript.transform.forward = v3LookPoint - m_CameraScript.GetPosition();
			m_CameraScript.HeadShotCamera();
			SetGameState(State.kGameOvering);
		}
		else
		{
			GameOver();
		}
		Resources.UnloadUnusedAssets();
	}

	public override void GameOver()
	{
		base.GameOver();
	}

	public override void UpdateGameing(float deltaTime)
	{
		if (m_bGameOver)
		{
			ReadyGameOver(m_v3LastDeadInno);
			return;
		}
		m_fGameTimeTotal += deltaTime;
		m_GameSceneUI.SetGameTime(m_fEndTime - m_fGameTimeTotal);
		if (m_fGameTimeTotal >= m_fEndTime)
		{
			m_GameState.m_GameResult = GameResult.Win;
			m_bGameOver = true;
			return;
		}
		if (!m_bPause)
		{
			bool flag = false;
			ArrayList arrayList = new ArrayList();
			foreach (iZombieSniperNpc value in m_NPCMap.Values)
			{
				value.Update(deltaTime);
				if (value.m_bNeedDestroy)
				{
					arrayList.Add(value);
				}
				if (!value.IsDead() && value.m_bAlarmTip)
				{
					flag = true;
				}
			}
			if (flag != m_bAlarmScreen)
			{
				m_bAlarmScreen = flag;
				if (m_bAlarmScreen)
				{
					m_GameSceneUI.AddImageWarn1(ImageMsgEnum1.ZOMBIE_CLOSE);
					m_GameSceneUI.StartAlarmScreen(iZombieSniperGameUI.AlarmScreenSide.Right);
					PlayAudio("FxAlarmLoop01");
					if (m_SearchLightL1_1 != null && m_SearchLightL1_2 != null && m_SearchLightP1 != null)
					{
						m_SearchLightL1_1.active = true;
						m_SearchLightL1_2.active = true;
						m_SearchLightP1.active = true;
						if (m_SearchLightP1.GetComponent<Animation>() != null && m_SearchLightP1.GetComponent<Animation>()["light_01"] != null)
						{
							m_SearchLightP1.GetComponent<Animation>()["light_01"].wrapMode = WrapMode.Loop;
							m_SearchLightP1.GetComponent<Animation>().Play("light_01");
						}
					}
					if (m_SearchLightL2_1 != null && m_SearchLightL2_2 != null && m_SearchLightP2 != null)
					{
						m_SearchLightL2_1.active = true;
						m_SearchLightL2_2.active = true;
						m_SearchLightP2.active = true;
						if (m_SearchLightP2.GetComponent<Animation>() != null && m_SearchLightP2.GetComponent<Animation>()["light_02"] != null)
						{
							m_SearchLightP2.GetComponent<Animation>()["light_02"].wrapMode = WrapMode.Loop;
							m_SearchLightP2.GetComponent<Animation>().Play("light_02");
						}
					}
				}
				else
				{
					m_GameSceneUI.StopAlarmScreen(iZombieSniperGameUI.AlarmScreenSide.Right);
					StopAudio("FxAlarmLoop01");
					if (m_SearchLightL1_1 != null && m_SearchLightL1_2 != null && m_SearchLightP1 != null)
					{
						if (m_SearchLightP1.GetComponent<Animation>() != null && m_SearchLightP1.GetComponent<Animation>()["light_01"] != null)
						{
							m_SearchLightP1.GetComponent<Animation>().Stop("light_01");
						}
						m_SearchLightL1_1.active = false;
						m_SearchLightL1_2.active = false;
						m_SearchLightP1.active = false;
					}
					if (m_SearchLightL2_1 != null && m_SearchLightL2_2 != null && m_SearchLightP2 != null)
					{
						if (m_SearchLightP2.GetComponent<Animation>() != null && m_SearchLightP2.GetComponent<Animation>()["light_02"] != null)
						{
							m_SearchLightP2.GetComponent<Animation>().Stop("light_02");
						}
						m_SearchLightL2_1.active = false;
						m_SearchLightL2_2.active = false;
						m_SearchLightP2.active = false;
					}
				}
			}
			foreach (iZombieSniperNpc item in arrayList)
			{
				RemoveNPC(item);
				item.Destroy();
			}
			arrayList.Clear();
			foreach (iZombieSniperOilCan value2 in m_OilCanMap.Values)
			{
				value2.Update(deltaTime);
				if (value2.m_bDestroy)
				{
					arrayList.Add(value2);
				}
			}
			foreach (iZombieSniperOilCan item2 in arrayList)
			{
				RemoveOilCan(item2);
				m_OilCanEmptyList.Add(item2.m_nPointID);
				item2.Destroy();
			}
			arrayList.Clear();
			if (!m_bTutorial)
			{
				m_ZobieWaveManager.Update(deltaTime);
				m_ZobieWaveManagerLogic.Update(deltaTime);
			}
			UpdateGameEvent(deltaTime);
			UpdateCurrWeapon(deltaTime);
			UpdateAutoShoot(deltaTime);
		}
		UITouchInner[] array = iPhoneInputMgr.MockTouches();
		for (int i = 0; i < array.Length; i++)
		{
			UITouchInner touch = array[i];
			if ((m_GameSceneUI != null && m_GameSceneUI.m_UIManagerRef.HandleInput(touch)) || m_bPause || m_bSlowScale || touch.phase == TouchPhase.Began)
			{
				continue;
			}
			if (touch.phase == TouchPhase.Moved)
			{
				m_bIsDragMouse = true;
				if (!m_bAim)
				{
					m_CameraScript.YawCamera(touch.deltaPosition.x / (float)Screen.width * 4f);
					m_CameraScript.PitchCamera(touch.deltaPosition.y / (float)Screen.height * 4f);
				}
				else
				{
					m_CameraScript.AimMove(touch.deltaPosition.x * 4f, touch.deltaPosition.y * 4f);
				}
			}
			else
			{
				if (touch.phase != TouchPhase.Ended)
				{
					continue;
				}
				if (!m_bIsDragMouse)
				{
					if (!m_GameSceneUI.IsFadeIn())
					{
						if (!m_bAim)
						{
							Aim(touch.position);
						}
						else
						{
							CloseAim();
						}
					}
				}
				else
				{
					m_bIsDragMouse = false;
				}
			}
		}
	}

	public override void FireHit(Ray ray, RaycastHit hit, bool bMakeSound)
	{
		base.FireHit(ray, hit, bMakeSound);
		if (hit.transform.root.name == "truck")
		{
			AddGunHitEffect(hit.point);
			if (m_iTruckScript != null && !m_iTruckScript.IsDead())
			{
				m_iTruckScript.AddHP(0f - m_CurrWeapon.m_fSD);
			}
			PlayAudio("FxMetalHit01");
		}
	}

	public void SetFireSceneShow(bool bShow)
	{
		if (bShow)
		{
			foreach (GameObject fire in m_FireList)
			{
				fire.active = true;
			}
			foreach (GameObject unFire in m_UnFireList)
			{
				unFire.active = false;
			}
			if ((bool)m_GroundFire)
			{
				m_GroundFire.active = true;
			}
			return;
		}
		foreach (GameObject fire2 in m_FireList)
		{
			fire2.active = false;
		}
		foreach (GameObject unFire2 in m_UnFireList)
		{
			unFire2.active = true;
		}
		if ((bool)m_GroundFire)
		{
			m_GroundFire.active = false;
		}
	}

	public override void UpdateGameEvent(float deltaTime)
	{
		if (m_fAnimStopVoice > 0f)
		{
			m_fAnimStopVoice -= deltaTime;
			if (m_fAnimStopVoice <= 0f)
			{
				m_fAnimStopVoice = 0f;
			}
		}
		if (!m_bTruckBoom)
		{
			return;
		}
		if (m_TruckFire.active)
		{
			m_fSmokeCount -= Time.deltaTime;
			if (m_fSmokeCount < 0f)
			{
				m_fSmokeCount = 0f;
				m_Emitter1.emit = false;
				m_Emitter2.emit = false;
				m_Emitter3.emit = false;
				TAudioController component = m_TruckFire.GetComponent<TAudioController>();
				if (component != null)
				{
					component.StopAudio("FxFireLoop01");
				}
			}
			if (m_fSmokeCount < 10f)
			{
				m_Emitter1.minEmission = 20f * m_fSmokeCount / 10f;
				m_Emitter1.maxEmission = 22f * m_fSmokeCount / 10f;
				m_Emitter2.minEmission = 9f * m_fSmokeCount / 10f;
				m_Emitter2.maxEmission = 12f * m_fSmokeCount / 10f;
				m_Emitter3.minEmission = 8f * m_fSmokeCount / 10f;
				m_Emitter3.maxEmission = 9f * m_fSmokeCount / 10f;
			}
		}
		m_fTruckAnimTime -= deltaTime;
		if (m_fTruckAnimTime <= 0f)
		{
			m_fTruckAnimTime = 0f;
			m_Truck.SetActiveRecursively(false);
			m_TruckDestroy.SetActiveRecursively(true);
		}
	}

	public override void TruckBoom()
	{
		Boom(m_v3TruckPos, 30f, 200f);
		GameObject obj = (GameObject)Object.Instantiate(m_PerfabManager.m_TruckBoom, m_v3TruckPos, Quaternion.identity);
		Object.Destroy(obj, 2f);
		SetFireSceneShow(true);
		m_bTruckBoom = true;
		m_fTruckAnimTime = PlaySceneAnim(m_Truck, "truck", false, 1f);
		m_CameraScript.Shake(1.5f, m_fTruckAnimTime);
		m_TruckFire.SetActiveRecursively(true);
		m_fSmokeCount = m_fTruckAnimTime * 10f;
		m_Emitter1.emit = true;
		m_Emitter1.minEmission = 20f;
		m_Emitter1.maxEmission = 22f;
		m_Emitter2.emit = true;
		m_Emitter2.minEmission = 9f;
		m_Emitter2.maxEmission = 12f;
		m_Emitter3.emit = true;
		m_Emitter3.minEmission = 8f;
		m_Emitter3.maxEmission = 9f;
		TAudioController component = m_TruckFire.GetComponent<TAudioController>();
		if (component != null)
		{
			component.PlayAudio("FxFireLoop01");
		}
	}

	public override GameObject GetTNT()
	{
		return m_TNT;
	}

	public override iZombieSniperTruck GetTruckScript()
	{
		return m_iTruckScript;
	}

	public override float GetSlowTimeRate()
	{
		return m_fSlowTimeRate;
	}

	public override Vector3 GetAC130Start()
	{
		return new Vector3(-120f, 50f, -50f) + new Vector3(20f, 0f, 10f);
	}

	public override Vector2 GetAC130Range()
	{
		return new Vector2(120f, 80f);
	}

	public override Vector2 GetAC130Space()
	{
		return new Vector2(10f, 10f);
	}

	public override void SetPauseAudio(bool bPause)
	{
		if (bPause)
		{
			if (m_bAlarmScreen)
			{
				StopAudio("FxAlarmLoop01");
			}
			m_BackGroundSound.active = false;
			return;
		}
		if (m_bAlarmScreen)
		{
			PlayAudio("FxAlarmLoop01");
		}
		if (m_GameState.m_bMusicOn)
		{
			m_BackGroundSound.active = true;
		}
	}

	public override iZombieSniperGameHelp GetGameHelp()
	{
		return m_GameHelp;
	}
}
