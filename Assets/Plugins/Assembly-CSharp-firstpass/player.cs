using UnityEngine;

public class player : MonoBehaviour
{
	public GameObject[] enemyObj;

	public string[] ctl_move = new string[4] { "w", "a", "s", "d" };

	public string ctl_attack = "j";

	public string anim_idle = "Idle01";

	public string anim_run = "Run01";

	public string[] anim_attack = new string[3] { "Attack01", "Attack02", "Attack03" };

	public string anim_damage = "Damage01";

	public float speed = 1f;

	private float chainCount;

	private int chainIndex;

	private void Start()
	{
		if (anim_idle != string.Empty && base.GetComponent<Animation>()[anim_idle] != null)
		{
			base.GetComponent<Animation>().Play(anim_idle);
		}
		if (anim_attack != null)
		{
			for (int i = 0; i < anim_attack.Length; i++)
			{
				if (base.GetComponent<Animation>()[anim_attack[i]] != null)
				{
					base.GetComponent<Animation>()[anim_attack[i]].layer = 1;
				}
				else
				{
					Debug.LogError(anim_attack[i] + " is NOT exit in animation list!! -- djzhu");
				}
			}
		}
		if (anim_damage != string.Empty && base.GetComponent<Animation>()[anim_damage] != null)
		{
			base.GetComponent<Animation>()[anim_damage].layer = 1;
		}
	}

	private void Update()
	{
		Vector3 zero = Vector3.zero;
		if (Input.GetKey(ctl_move[0]))
		{
			zero.z += speed;
		}
		if (Input.GetKey(ctl_move[1]))
		{
			zero.x -= speed;
		}
		if (Input.GetKey(ctl_move[2]))
		{
			zero.z -= speed;
		}
		if (Input.GetKey(ctl_move[3]))
		{
			zero.x += speed;
		}
		if (anim_run != string.Empty && base.GetComponent<Animation>()[anim_run] != null)
		{
			if (Mathf.Abs(zero.x) > 0.01f || Mathf.Abs(zero.z) > 0.01f)
			{
				base.GetComponent<Animation>().Play(anim_run);
				base.transform.transform.forward = zero;
			}
			else
			{
				base.GetComponent<Animation>().Play(anim_idle);
			}
		}
		base.transform.position += zero * Time.deltaTime;
		if (chainCount > 0f)
		{
			chainCount -= Time.deltaTime;
		}
		else
		{
			chainIndex = 0;
		}
		if (Input.GetKeyDown(ctl_attack))
		{
			if (chainIndex >= anim_attack.Length)
			{
				chainIndex = 0;
			}
			base.GetComponent<Animation>().Stop(anim_attack[chainIndex]);
			base.GetComponent<Animation>().CrossFade(anim_attack[chainIndex]);
			chainCount = 0.6f;
			chainIndex++;
		}
	}

	private void OnHit()
	{
		if (enemyObj == null)
		{
			return;
		}
		for (int i = 0; i < enemyObj.Length; i++)
		{
			if (enemyObj[i].GetComponent<Animation>()[anim_damage] != null)
			{
				enemyObj[i].GetComponent<Animation>().Play(anim_damage);
			}
		}
	}
}
