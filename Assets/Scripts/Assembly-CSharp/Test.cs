using UnityEngine;

public class Test : MonoBehaviour
{
	public Material m_Material;

	public GameObject m_Perfab1;

	public GameObject m_Perfab2;

	public GameObject m_Model;

	public GameObject m_ModelShadow;

	public iZombieSniperShadow m_ModelShadowScript;

	private void Start()
	{
	}

	private void Update()
	{
		if (Input.GetKeyUp(KeyCode.Alpha1))
		{
			m_Model = (GameObject)Object.Instantiate(m_Perfab1, Random.onUnitSphere, Quaternion.identity);
			m_ModelShadow = (GameObject)Object.Instantiate(m_Perfab2);
			m_ModelShadow.transform.localPosition = Vector3.zero;
			m_ModelShadowScript = m_ModelShadow.GetComponent<iZombieSniperShadow>();
			if (m_ModelShadowScript != null)
			{
				m_ModelShadowScript.Initialize(2.5f);
			}
		}
	}
}
