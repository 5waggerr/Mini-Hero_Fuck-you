using UnityEngine;

public class iZombieSniperInnocence : iZombieSniperNpc
{
	private GameObject m_Help;

	private bool m_bHelp;

	private float m_fHelpTimeCount;

	private float m_fHelpTimeRemain;

	private float m_fNextHelpTime;

	public override void SetDefaultState()
	{
		stMoveState.Initialize(this, m_ModelTransForm.position);
		SetStateDirectly(stMoveState);
	}

	public override bool Create(int nID, int nUID, string sName, Vector3 v3Pos)
	{
		if (!Initialize(nID, nUID, sName, v3Pos))
		{
			return false;
		}
		SetDefaultState();
		m_bHelp = false;
		m_fHelpTimeCount = 0f;
		m_fHelpTimeRemain = 2f;
		m_fNextHelpTime = Random.Range(3f, 7f);
		return true;
	}

	public override void Destroy()
	{
		if (m_Help != null)
		{
			Object.Destroy(m_Help);
			m_Help = null;
		}
		base.Destroy();
	}

	public override void UpdateLogic(float deltaTime)
	{
		base.UpdateLogic(deltaTime);
	}

	public override void OnDead()
	{
		base.OnDead();
		if (m_Help != null)
		{
			Object.Destroy(m_Help);
			m_Help = null;
		}
		m_bHelp = false;
		m_fHelpTimeCount = 0f;
		m_fHelpTimeRemain = 2f;
		m_fNextHelpTime = 0f;
	}

	public void SetHelp(bool bShow)
	{
		m_bHelp = bShow;
		if (bShow)
		{
			m_Help = (GameObject)Object.Instantiate(m_GameScene.m_PerfabManager.HelpAnim, Vector3.zero, Quaternion.identity);
			if (m_Help != null)
			{
				m_Help.transform.parent = m_ModelTransForm;
				m_Help.transform.localPosition = Vector3.zero;
				m_Help.transform.eulerAngles = new Vector3(270f, 0f, 0f);
				m_Help.GetComponent<Animation>()["help"].wrapMode = WrapMode.Loop;
				m_Help.GetComponent<Animation>().Play("help");
			}
		}
		else if (m_Help != null)
		{
			Object.Destroy(m_Help);
			m_Help = null;
		}
	}
}
