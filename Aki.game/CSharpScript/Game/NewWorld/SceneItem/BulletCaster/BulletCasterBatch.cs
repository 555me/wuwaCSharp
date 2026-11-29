using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.NewWorld.Pawn.Component;

namespace CSharpScript.Game.NewWorld.SceneItem.BulletCaster;

public class BulletCasterBatch : IBulletCaster
{
	public readonly List<IBulletCaster> BulletCasters = new List<IBulletCaster>();

	private TimerHandle? BatchDelayStartTimer;

	private TimerHandle? BatchLoopTimer;

	public Entity OwnerEntity;

	public float LoopInterval;

	public float DelayTime;

	public BulletCasterBatch(Entity ownerEntity, float loopInterval, float delayTime, List<IBatchBulletCaster> casterList, string warmingEffect, long contextMessageId, List<Transform> casterTransformList, Nullable movementType)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		OwnerEntity = ownerEntity;
		LoopInterval = loopInterval;
		DelayTime = delayTime;
		foreach (IBatchBulletCaster caster in casterList)
		{
			int index = caster.BulletIndex - 1;
			BulletCasterInitParam bulletCasterInitParam = new BulletCasterInitParam(ownerEntity, caster, casterTransformList[index], contextMessageId, warmingEffect);
			IBulletCaster instance = BulletCasterClassFactory.Instance.GetInstance(movementType.GetValueOrDefault(), bulletCasterInitParam);
			if (instance != null)
			{
				BulletCasters.Add(instance);
				continue;
			}
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("movementType", movementType);
			buffer[1] = ("bulletCasterInitParam", bulletCasterInitParam);
			instance2.Error((ELogModule)9, (ELogAuthor)73, "构建批量发射子弹的时候工厂里面没拿出来", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void Start()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		if (DelayTime < 20f)
		{
			StartImmediately();
		}
		else
		{
			BatchDelayStartTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				StartImmediately();
			}), DelayTime, (Stat)null, (string)null, true, 1f);
		}
		SetTimeDilationRespectOwnerEntity();
	}

	public void Stop()
	{
		foreach (IBulletCaster bulletCaster in BulletCasters)
		{
			bulletCaster.Stop();
		}
		TimerHandle? batchLoopTimer = BatchLoopTimer;
		if (batchLoopTimer != null && batchLoopTimer.Valid())
		{
			BatchLoopTimer.Remove();
		}
		BatchLoopTimer = null;
		TimerHandle? batchDelayStartTimer = BatchDelayStartTimer;
		if (batchDelayStartTimer != null && batchDelayStartTimer.Valid())
		{
			BatchDelayStartTimer.Remove();
		}
		BatchDelayStartTimer = null;
	}

	public void SetTimeDilationRespectOwnerEntity()
	{
		PawnTimeScaleComponent component = OwnerEntity.GetComponent<PawnTimeScaleComponent>();
		float timeDilation = OwnerEntity.TimeDilation * (component?.CurrentTimeScale ?? 1f);
		SetTimeDilation(timeDilation);
	}

	public void SetTimeDilation(float timeDilation)
	{
		TimerHandle? batchDelayStartTimer = BatchDelayStartTimer;
		if (batchDelayStartTimer != null && batchDelayStartTimer.Valid())
		{
			BulletCasterUtils.SetTimerHandleTimeDilation(BatchDelayStartTimer, timeDilation);
		}
		TimerHandle? batchLoopTimer = BatchLoopTimer;
		if (batchLoopTimer != null && batchLoopTimer.Valid())
		{
			BulletCasterUtils.SetTimerHandleTimeDilation(BatchLoopTimer, timeDilation);
		}
		foreach (IBulletCaster bulletCaster in BulletCasters)
		{
			bulletCaster.SetTimeDilation(timeDilation);
		}
	}

	private void StartImmediately()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		if (LoopInterval < 20f)
		{
			TriggerCasters();
		}
		else
		{
			TriggerCasters();
			BatchLoopTimer = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
			{
				TriggerCasters();
			}), LoopInterval, 1f, (Stat)null, (string)null, true);
		}
		SetTimeDilationRespectOwnerEntity();
	}

	private void TriggerCasters()
	{
		foreach (IBulletCaster bulletCaster in BulletCasters)
		{
			bulletCaster.Start();
		}
	}
}
