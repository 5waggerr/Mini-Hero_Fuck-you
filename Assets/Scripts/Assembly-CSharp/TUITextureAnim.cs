using UnityEngine;

public class TUITextureAnim : MonoBehaviour
{
	public float m_fAnimTime = 1f;

	public GameObject[] m_AnimArray;

	private int m_nIndex;

	private bool m_bAnim;

	private float m_fTimeCount;

	private float m_fStepTime;

	private void Awake()
	{
		m_bAnim = false;
	}

	private void Start()
	{
		StartAnim();
	}

	private void FixedUpdate()
	{
		if (!m_bAnim)
		{
			return;
		}
		m_fTimeCount += Time.deltaTime;
		if (!(m_fTimeCount < m_fStepTime))
		{
			m_fTimeCount = 0f;
			if (++m_nIndex >= m_AnimArray.Length)
			{
				m_nIndex = 0;
			}
			SetFrame(m_nIndex);
		}
	}

	public void StartAnim()
	{
		if (m_AnimArray.Length >= 1)
		{
			m_nIndex = 0;
			SetFrame(m_nIndex);
			m_bAnim = true;
			m_fStepTime = m_fAnimTime / (float)m_AnimArray.Length;
			m_fTimeCount = 0f;
		}
	}

	public void StopAnim()
	{
		SetFrame(0);
		m_bAnim = false;
	}

	public void SetFrame(int nFrame)
	{
		for (int i = 0; i < m_AnimArray.Length; i++)
		{
			m_AnimArray[i].SetActiveRecursively(i == nFrame);
		}
	}
}
