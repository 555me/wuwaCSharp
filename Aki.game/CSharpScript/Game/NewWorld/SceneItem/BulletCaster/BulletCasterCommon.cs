using System.Collections.Generic;
using CSharpScript.Game.Effect;

namespace CSharpScript.Game.NewWorld.SceneItem.BulletCaster;

public abstract class BulletCasterCommon(BulletCasterInitParam bulletCasterInitParam) : BulletCasterBase(bulletCasterInitParam)
{
	protected readonly HashSet<int> WarningEffectHandles = new HashSet<int>();

	protected readonly HashSet<TimerHandle> BulletWaitWarningTimers = new HashSet<TimerHandle>();

	protected readonly Dictionary<int, TimerHandle> DestroyBulletTimers = new Dictionary<int, TimerHandle>();

	protected override void OnStop()
	{
		foreach (TimerHandle bulletWaitWarningTimer in BulletWaitWarningTimers)
		{
			if (bulletWaitWarningTimer.Valid())
			{
				bulletWaitWarningTimer.Remove();
			}
		}
		BulletWaitWarningTimers.Clear();
		foreach (int warningEffectHandle in WarningEffectHandles)
		{
			if (EffectSystem.Instance.IsValid(warningEffectHandle))
			{
				EffectSystem.Instance.StopEffectById(warningEffectHandle, "[BulletCaster] Stop", immediately: false);
			}
		}
		WarningEffectHandles.Clear();
		foreach (var (id, val2) in DestroyBulletTimers)
		{
			if (val2.Valid())
			{
				val2.Remove();
			}
			BulletController.Instance.DestroyBullet(id, summonChild: true);
		}
		DestroyBulletTimers.Clear();
	}

	protected override void OnSetTimeDilation(float timeDilation)
	{
		foreach (TimerHandle bulletWaitWarningTimer in BulletWaitWarningTimers)
		{
			if (bulletWaitWarningTimer.Valid())
			{
				BulletCasterUtils.SetTimerHandleTimeDilation(bulletWaitWarningTimer, timeDilation);
			}
		}
		float num = ((CasterConfig.WarningTime > 0) ? (1f / ((float)CasterConfig.WarningTime * 0.001f)) : 1f);
		foreach (int warningEffectHandle in WarningEffectHandles)
		{
			if (EffectSystem.Instance.IsValid(warningEffectHandle))
			{
				EffectSystem.Instance.SetTimeScale(warningEffectHandle, timeDilation * num);
			}
		}
		foreach (var (id, val2) in DestroyBulletTimers)
		{
			BulletEntity bulletEntity = BulletModel.Instance?.GetBulletEntityById(id);
			if (bulletEntity != null && ((ObjectBase)bulletEntity).Valid)
			{
				((Entity)bulletEntity).SetTimeDilation(timeDilation);
			}
			if (val2.Valid())
			{
				BulletCasterUtils.SetTimerHandleTimeDilation(val2, timeDilation);
			}
		}
	}
}
