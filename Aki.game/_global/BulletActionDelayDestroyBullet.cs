using UnrealEngine;

public class BulletActionDelayDestroyBullet : BulletActionBase
{
	private float RemainingTime;

	public BulletActionDelayDestroyBullet(EBulletAction type)
		: base(type)
	{
	}

	protected override void OnExecute()
	{
		BulletActionInfoDelayDestroyBullet bulletActionInfoDelayDestroyBullet = (BulletActionInfoDelayDestroyBullet)ActionInfo;
		if (bulletActionInfoDelayDestroyBullet.DelayTime <= 0f)
		{
			DestroyBullet();
		}
		else
		{
			RemainingTime = bulletActionInfoDelayDestroyBullet.DelayTime;
		}
	}

	protected override void OnTick(float delta)
	{
		BulletInfo bulletInfo = BulletInfo;
		if (BulletInfo.NeedDestroy)
		{
			return;
		}
		BulletActionInfoDelayDestroyBullet bulletActionInfoDelayDestroyBullet = (BulletActionInfoDelayDestroyBullet)ActionInfo;
		float timeDilation = ((Entity)bulletInfo.Entity).TimeDilation;
		if (bulletActionInfoDelayDestroyBullet.IgnoreBulletActorTimeScale)
		{
			RemainingTime -= delta * timeDilation;
		}
		else
		{
			AActor actor = bulletInfo.Actor;
			if (actor == null || !((UnrealObject)actor).IsValid())
			{
				RemainingTime -= delta * timeDilation;
			}
			else
			{
				RemainingTime -= delta * actor.CustomTimeDilation * timeDilation;
			}
		}
		if (RemainingTime <= 0f)
		{
			DestroyBullet();
		}
	}

	private void DestroyBullet()
	{
		BulletActionInfoDelayDestroyBullet bulletActionInfoDelayDestroyBullet = (BulletActionInfoDelayDestroyBullet)ActionInfo;
		BulletController.Instance.DestroyBullet(BulletInfo.BulletEntityId, bulletActionInfoDelayDestroyBullet.SummonChild);
		IsFinish = true;
	}

	public override void Clear()
	{
		base.Clear();
		RemainingTime = 0f;
	}
}
