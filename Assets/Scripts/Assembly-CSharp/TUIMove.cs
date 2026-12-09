using UnityEngine;

public class TUIMove : MonoBehaviour
{
	public float m_fAnimTime;

	public Vector2 m_v2Scr;

	public Vector2 m_v2Dst;

	private float m_fTimeCount;

	private Transform m_Transform;

	private void Start()
	{
		m_Transform = base.transform;
		m_fTimeCount = 0f;
		m_Transform.position = new Vector3(m_v2Scr.x, m_v2Scr.y, m_Transform.position.z);
	}

	private void FixedUpdate()
	{
		m_fTimeCount += Time.deltaTime;
		if (m_fTimeCount >= m_fAnimTime)
		{
			m_fTimeCount = 0f;
		}
		Vector2 vector = Vector2.Lerp(m_v2Scr, m_v2Dst, m_fTimeCount / m_fAnimTime);
		m_Transform.position = new Vector3(vector.x, vector.y, m_Transform.position.z);
	}
}
