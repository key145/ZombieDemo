using UnityEngine;

public class PlayerObject : MonoBehaviour
{
	private int Atk;

	public int Money;

	private Animator PlayerAnimator;

	private float RoundSpeed = 50f;

	public Transform FirePoint;

	private void Awake()
	{
		PlayerAnimator = GetComponent<Animator>();
	}

	public void InitPlayerInfo(int atk,int money)
	{
		Atk = atk;
		Money = money;
		UpdateMoney();
	}

	private void Update()
	{
		PlayerAnimator.SetFloat("VSpeed", Input.GetAxis("Vertical"));
		PlayerAnimator.SetFloat("HSpeed", Input.GetAxis("Horizontal"));

		this.transform.Rotate(Vector3.up, Input.GetAxis("Mouse X") * RoundSpeed * Time.deltaTime);

		if (Input.GetKeyDown(KeyCode.LeftShift))
		{
			PlayerAnimator.SetLayerWeight(1, 1);
		}
		else if (Input.GetKeyUp(KeyCode.LeftShift))
		{
			PlayerAnimator.SetLayerWeight(1, 0);
		}

		if (Input.GetKeyDown(KeyCode.R))
		{
			PlayerAnimator.SetTrigger("Roll");
		}

		if (Input.GetMouseButtonDown(0))
		{
			PlayerAnimator.SetTrigger("Fire");
		}
	}

	public void UpdateMoney()
	{
		UIManager.Instance.GetPanel<GamePanel>().UpdateMoney(Money);
	}

	public void AddMoney(int money)
	{
		Money += money;
		UpdateMoney();
	}

	public void KnifeEvent()
	{
		GameDataMgr.Instance.PlaySound("Music/Knife");
		Collider[] colliders=Physics.OverlapSphere(this.transform.position + this.transform.forward + Vector3.up, 1, 1 << LayerMask.NameToLayer("Monster"));
		foreach(Collider collider in colliders)
		{
			//得到碰撞到的对象上的怪物脚本 让其受伤
			MonsterObject monster = collider.gameObject.GetComponent<MonsterObject>();
			if (monster != null)
			{
				monster.Wound(this.Atk);
				break;
			}
		}
	}

	public void ShootEvent()
	{
		GameDataMgr.Instance.PlaySound("Music/Gun");
		RaycastHit[] hits=Physics.RaycastAll(new Ray(FirePoint.position,this.transform.forward),1000,1<<LayerMask.NameToLayer("Monster"));

		foreach (RaycastHit hit in hits)
		{
			//得到碰撞到的对象上的怪物脚本 让其受伤
			MonsterObject monster = hit.collider.gameObject.GetComponent<MonsterObject>();
			if (monster != null)
			{
				monster.Wound(this.Atk);
				GameObject hitEff = Instantiate(Resources.Load<GameObject>(GameDataMgr.Instance.nowSelRole.hitEff));
				hitEff.transform.position = hit.point;
				hitEff.transform.rotation = Quaternion.LookRotation(hit.normal);
				Destroy(hitEff, 1);

				break;
			}
		}
	}
}
