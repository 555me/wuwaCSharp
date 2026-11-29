using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class BulletActionUpdateLiveTimePerformance : BulletActionUpdateLiveTime
{
	public BulletActionUpdateLiveTimePerformance(EBulletAction type)
		: base(type)
	{
	}

	protected override void OnExecute()
	{
		base.OnExecute();
		AActor actor = BulletInfo.Actor;
		if (actor != null && ((UnrealObject)actor).IsValid())
		{
			actor.K2_SetDeferedConcurrentUpdateTransform(true);
			BulletInfo.DeferredConcurrentUpdateTransform = true;
		}
	}

	public override void AfterTick(float delta)
	{
		base.AfterTick(delta);
		if (!BulletInfo.NeedDestroy)
		{
			CheckPerformanceCollision();
		}
	}

	private void CheckPerformanceCollision()
	{
		BulletDataMain bulletDataMain = BulletInfo.BulletDataMain;
		if (bulletDataMain.Logic.DestroyOnHitObstacle && BulletCollisionSystem.CheckHitGround(BulletInfo, checkInAfterTick: false))
		{
			ProcessHitGround();
		}
		else if (bulletDataMain.Execution.ReboundBitMask > 0)
		{
			CheckRebound();
		}
	}

	private void ProcessHitGround()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		BulletInfo bulletInfo = BulletInfo;
		_ = BulletConstant.Instance.OpenDestroyLog;
		BulletHitActorData bulletHitActorData = BulletPool.CreateBulletHitActorData();
		bulletHitActorData.Type = EBulletHitActorType.Obstacles;
		Vector val = BulletPool.CreateVector();
		val.FromUeVector(bulletInfo.ActorComponent.ActorLocationProxy);
		BulletUtil.SummonBullet(bulletInfo, EBulletChildrenType.OnHitObstacle, null, isStayInCharacter: false);
		bulletInfo.ActionLogicComponent?.ActionHitObstacles(bulletHitActorData);
		BulletStaticFunction.BulletHitEffect(bulletInfo, val.ToUeVector(false));
		BulletPool.RecycleVector(val);
		BulletPool.RecycleBulletHitActorData(bulletHitActorData);
		BulletController.Instance.DestroyBullet(bulletInfo.BulletEntityId, summonChild: false);
	}

	private void CheckRebound()
	{
		BulletInfo bulletInfo = BulletInfo;
		BulletDataMain bulletDataMain = bulletInfo.BulletDataMain;
		foreach (int attacker in BulletModel.Instance.GetAttackers())
		{
			if (bulletInfo.AttackerId == attacker)
			{
				continue;
			}
			IReadOnlyCollection<BulletEntity> bulletSetByAttacker = BulletModel.Instance.GetBulletSetByAttacker(attacker);
			if (bulletSetByAttacker == null)
			{
				continue;
			}
			foreach (BulletEntity item in bulletSetByAttacker)
			{
				BulletInfo bulletInfo2 = item.GetBulletInfo();
				if ((bulletDataMain.Execution.ReboundBitMask & bulletInfo2.BulletDataMain.Logic.ReboundChannel) > 0)
				{
					_ = BulletConstant.Instance.OpenDestroyLog;
					bulletInfo.ActionLogicComponent?.ActionRebound(bulletInfo2);
					BulletController.Instance.DestroyBullet(bulletInfo.BulletEntityId, summonChild: false);
					EventSystem.Instance.EmitWithTarget<Entity, int>(bulletInfo2.Attacker, EEventName.BulletRebound, bulletInfo.Attacker, bulletInfo.BulletInitParams.SkillId);
					return;
				}
			}
		}
	}
}
