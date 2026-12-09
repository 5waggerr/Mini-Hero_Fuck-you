using UnityEngine;

public class iZombieSniperIAP : MonoBehaviour
{
	public iZombieSniperIAPUI m_GameIAPUI;

	public iZombieSniperGameState m_GameState;

	public Vector2 m_v2TouchPos = Vector2.zero;

	public bool m_bDragMouse;

	public bool m_bNowBuying;

	public string m_sIapBuyingID;

	public float m_fDelayTime;

	private void Start()
	{
		GameObject gameObject = GameObject.Find("Main Camera");
		m_GameIAPUI = gameObject.GetComponent<iZombieSniperIAPUI>();
		m_GameState = iZombieSniperGameApp.GetInstance().m_GameState;
		m_bDragMouse = false;
		m_bNowBuying = false;
		m_sIapBuyingID = string.Empty;
	}

	private void Update()
	{
		if (m_bNowBuying)
		{
			UpdateBuying(Time.deltaTime);
		}
		UITouchInner[] array = iPhoneInputMgr.MockTouches();
		for (int i = 0; i < array.Length; i++)
		{
			UITouchInner touch = array[i];
			if (m_GameIAPUI != null)
			{
				m_GameIAPUI.m_UIManagerRef.HandleInput(touch);
			}
			if (touch.phase == TouchPhase.Began)
			{
				m_v2TouchPos = touch.position;
				if (!m_bNowBuying)
				{
					m_bDragMouse = false;
					if (!Utils.PtInRect(m_v2TouchPos, new Rect(0f, 75 * m_GameState.m_nHDFactor, 480 * m_GameState.m_nHDFactor, 165 * m_GameState.m_nHDFactor)))
					{
						break;
					}
					if (m_GameIAPUI.m_IAPCell.m_bAnim)
					{
						m_GameIAPUI.m_IAPCell.m_bAnim = false;
					}
				}
			}
			else if (touch.phase == TouchPhase.Moved)
			{
				if (!m_bNowBuying)
				{
					m_bDragMouse = true;
					if (!Utils.PtInRect(m_v2TouchPos, new Rect(0f, 75 * m_GameState.m_nHDFactor, 480 * m_GameState.m_nHDFactor, 165 * m_GameState.m_nHDFactor)))
					{
						break;
					}
					float num = Mathf.Abs(touch.deltaPosition.x);
					m_GameIAPUI.m_IAPCell.Move(num * 5f, num * 5f, (touch.deltaPosition.x > 0f) ? 1 : (-1));
				}
			}
			else if (touch.phase != TouchPhase.Ended)
			{
			}
		}
	}

	public void Buy(string iapid)
	{
		if (!m_bNowBuying)
		{
			if (!MiscPlugin.CheckOSIsIAPCrack())
			{
				IAPPlugin.NowPurchaseProduct(iapid, "1");
				m_bNowBuying = true;
				m_sIapBuyingID = iapid;
				m_fDelayTime = 10f;
			}
			m_GameIAPUI.ShowDialog(true, "Connecting...");
		}
	}

	public void BuyCancel()
	{
		m_bNowBuying = false;
		m_sIapBuyingID = string.Empty;
		m_GameIAPUI.ShowDialog(false, string.Empty);
	}

	public bool IsBuying()
	{
		return m_bNowBuying;
	}

	public void UpdateBuying(float deltaTime)
	{
		if (!m_bNowBuying)
		{
			return;
		}
		IAPPlugin.Status purchaseStatus = IAPPlugin.GetPurchaseStatus();
		if (purchaseStatus == IAPPlugin.Status.kSuccess)
		{
			bool bGodPrice = false;
			int nAdd = 0;
			GetPriceFromIAPID(m_sIapBuyingID, ref bGodPrice, ref nAdd);
			if (bGodPrice)
			{
				m_GameState.m_nPlayerTotalGod += nAdd;
				m_GameIAPUI.SetPlayerGodGold(m_GameState.m_nPlayerTotalGod);
			}
			else
			{
				m_GameState.m_nPlayerTotalCash += nAdd;
				m_GameIAPUI.SetPlayerGold(m_GameState.m_nPlayerTotalCash);
			}
			m_GameState.SaveData();
			BuyCancel();
		}
		else if (purchaseStatus < IAPPlugin.Status.kBuying)
		{
			BuyCancel();
		}
	}

	public void GetPriceFromIAPID(string sIap, ref bool bGodPrice, ref int nAdd)
	{
		switch (sIap)
		{
		case "com.trinitigame.callofminisniper.099cents1":
			bGodPrice = true;
			nAdd = 10;
			break;
		case "com.trinitigame.callofminisniper.099cents2new":
			bGodPrice = false;
			nAdd = 10000;
			break;
		case "com.trinitigame.callofminisniper.199cents1":
			bGodPrice = true;
			nAdd = 21;
			break;
		case "com.trinitigame.callofminisniper.199cents2":
			bGodPrice = false;
			nAdd = 21000;
			break;
		case "com.trinitigame.callofminisniper.299cents1":
			bGodPrice = true;
			nAdd = 32;
			break;
		case "com.trinitigame.callofminisniper.299cents2":
			bGodPrice = false;
			nAdd = 32000;
			break;
		case "com.trinitigame.callofminisniper.499cents1":
			bGodPrice = true;
			nAdd = 54;
			break;
		case "com.trinitigame.callofminisniper.499cents2new":
			bGodPrice = false;
			nAdd = 54000;
			break;
		case "com.trinitigame.callofminisniper.999cents1":
			bGodPrice = true;
			nAdd = 110;
			break;
		case "com.trinitigame.callofminisniper.999cents2":
			bGodPrice = false;
			nAdd = 110000;
			break;
		case "com.trinitigame.callofminisniper.1999cents1":
			bGodPrice = true;
			nAdd = 225;
			break;
		case "com.trinitigame.callofminisniper.1999cents2":
			bGodPrice = false;
			nAdd = 224000;
			break;
		case "com.trinitigame.callofminisniper.4999cents1":
			bGodPrice = true;
			nAdd = 585;
			break;
		case "com.trinitigame.callofminisniper.4999cents2":
			bGodPrice = false;
			nAdd = 585000;
			break;
		case "com.trinitigame.callofminisniper.9999cents1":
			bGodPrice = true;
			nAdd = 1200;
			break;
		case "com.trinitigame.callofminisniper.9999cents2":
			bGodPrice = false;
			nAdd = 1200000;
			break;
		}
	}
}
