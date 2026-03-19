using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class MonsterObject : MonoBehaviour
{
	private Animator MonsterAnimator;

	private NavMeshAgent Agent;

	private MonsterInfo MonsterInfo;

	private int Hp;

	public bool isDead;

	public float frontTime;

	private void Awake()
	{
		MonsterAnimator = GetComponent<Animator>();
		Agent = GetComponent<NavMeshAgent>();
	}

	public void InitInfo(MonsterInfo info)
	{
		MonsterInfo = info;

		MonsterAnimator.runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>(info.animator);

		Hp = info.hp;

		Agent.speed = Agent.acceleration = info.moveSpeed;

		Agent.angularSpeed = info.roundSpeed;
	}

	public void Wound(int dmg)
	{
		if (isDead) return;
		Hp -= dmg;
		if (Hp < 0)
		{
			Hp = 0;
			Dead();
		}
		else
		{
			//²¥·ÅÊÜÉËÒôÐ§
			GameDataMgr.Instance.PlaySound("Music/Wound");
		}
	}

	public void Dead()
	{
		isDead = true;

		Agent.enabled = false;

		MonsterAnimator.SetBool("Dead", true);

		GameLevelMgr.Instance.player.AddMoney(20);

		GameDataMgr.Instance.PlaySound("Music/dead");
	}

	public void DeadEvent()
	{
		GameLevelMgr.Instance.RemoveMonster(this);

		Destroy(this.gameObject);

		if (GameLevelMgr.Instance.CheckOver())
		{
			OverPanel panel=UIManager.Instance.ShowPanel<OverPanel>();
			panel.InitInfo(GameLevelMgr.Instance.player.Money, true);
		}
	}

	public void BornOver()
	{
		Agent.SetDestination(MainTowerObject.Instance.transform.position);

		MonsterAnimator.SetBool("Run", true);
	}

	private void Update()
	{
		if (isDead) return;

		MonsterAnimator.SetBool("Run", Agent.velocity != Vector3.zero);

		if (Vector3.Distance(transform.position, MainTowerObject.Instance.transform.position) < 5 && 
			(Time.time - frontTime) >= MonsterInfo.atkOffset)
		{
			frontTime = Time.time;
			MonsterAnimator.SetTrigger("Atk");
		}
	}

	public void AtkEvent()
	{
		Collider[] hits = Physics.OverlapSphere(this.transform.position + transform.forward + transform.up, 1, 1 << LayerMask.NameToLayer("MainTower"));

		for(int i=0;i<hits.Length; i++)
		{
			if (MainTowerObject.Instance.gameObject == hits[i].gameObject)
			{
				MainTowerObject.Instance.Wound(MonsterInfo.atk);
				GameDataMgr.Instance.PlaySound("Music/Eat");
			}
		}
	}


}
