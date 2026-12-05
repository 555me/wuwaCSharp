using System;
using UnrealEngine;

public class BulletActionUpdateLiveTime : BulletActionBase
{
	public BulletActionUpdateLiveTime(EBulletAction type)
		: base(type)
	{
	}

	protected override void OnExecute()
	{
		BulletInfo.LiveTime = 0f;
		BulletInfo.LiveTimeAddDelta = 0f;
		BulletInfo.CreateFrame = 0;
	}

	public override void AfterTick(float delta)
	{
		if (BulletInfo.CreateFrame == 0)
		{
			BulletInfo.CreateFrame = Time.Instance.Frame;
		}
		BulletInfo.LiveTime = BulletInfo.LiveTimeAddDelta;
		if (BulletInfo.NeedDestroy)
		{
			_ = BulletConstant.Instance.OpenDestroyLog;
			return;
		}
		AActor actor = BulletInfo.Actor;
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			DestroyBullet();
			Log.Instance.Error((ELogModule)72, (ELogAuthor)17, "子弹Actor被意外销毁", new ReadOnlySpan<(string, object)>(("子弹Id", (object)BulletInfo.BulletRowName)));
			return;
		}
		if (actor.IsActorBeingDestroyed())
		{
			DestroyBullet();
			Log.Instance.Error((ELogModule)72, (ELogAuthor)17, "子弹Actor.IsActorBeingDestroyed为true", new ReadOnlySpan<(string, object)>(("子弹Id", (object)BulletInfo.BulletRowName)));
			return;
		}
		float duration = BulletInfo.Duration;
		if (!(duration < 0f))
		{
			if (BulletInfo.LiveTime >= duration * (float)TimeUtil.Instance.InverseMillisecond)
			{
				BulletInfo.IsTimeNotEnough = true;
				DestroyBullet();
			}
			else if (BulletInfo.AttackerHandle == null)
			{
				DestroyBullet();
			}
		}
	}

	private void DestroyBullet()
	{
		BulletController.Instance.DestroyBullet(BulletInfo.BulletEntityId, summonChild: false);
		IsFinish = true;
	}
}
