using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Effect;
using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.BulletCaster;

public abstract class BulletCasterBase : IBulletCaster
{
	public Entity? OwnerEntity;

	public IBatchBulletCaster? CasterConfig;

	public Transform? CasterRelTransform;

	public long BulletContextId;

	public string WarningEffect = "";

	private readonly List<TimerHandle> CasterWaitStartTimers = new List<TimerHandle>();

	protected BulletCasterInitParam BulletCasterInitParam;

	public BulletCasterBase(BulletCasterInitParam bulletCasterInitParam)
	{
		BulletCasterInitParam = bulletCasterInitParam;
		OwnerEntity = bulletCasterInitParam.OwnerEntity;
		CasterConfig = bulletCasterInitParam.CasterConfig;
		CasterRelTransform = bulletCasterInitParam.CasterRelTransform;
		BulletContextId = bulletCasterInitParam.BulletContextId;
		WarningEffect = bulletCasterInitParam.WarningEffect;
	}

	public virtual void Start()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected Obj, but got Unknown
		int? delayTime = CasterConfig.DelayTime;
		bool flag = ((!delayTime.HasValue || delayTime.GetValueOrDefault() == 0) ? true : false);
		if (flag || CasterConfig.DelayTime <= 20)
		{
			StartImmediately();
		}
		else
		{
			TimerHandle val = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				CasterWaitStartTimers.RemoveAt(CasterWaitStartTimers.Count - 1);
				StartImmediately();
			}), (float)CasterConfig.DelayTime.Value, (Stat)null, (string)null, true, 1f);
			if (val != null)
			{
				CasterWaitStartTimers.Add(val);
			}
		}
		SetTimeDilationRespectOwnerEntity();
		OnStart();
	}

	protected abstract void OnStart();

	public virtual void Stop()
	{
		foreach (TimerHandle casterWaitStartTimer in CasterWaitStartTimers)
		{
			if (casterWaitStartTimer.Valid())
			{
				casterWaitStartTimer.Remove();
			}
		}
		CasterWaitStartTimers.Clear();
		OnStop();
	}

	protected abstract void OnStop();

	public virtual void SetTimeDilationRespectOwnerEntity()
	{
		PawnTimeScaleComponent component = OwnerEntity.GetComponent<PawnTimeScaleComponent>();
		float timeDilation = OwnerEntity.TimeDilation * (component?.CurrentTimeScale ?? 1f);
		SetTimeDilation(timeDilation);
	}

	public virtual void SetTimeDilation(float timeDilation)
	{
		foreach (TimerHandle casterWaitStartTimer in CasterWaitStartTimers)
		{
			if (casterWaitStartTimer.Valid())
			{
				BulletCasterUtils.SetTimerHandleTimeDilation(casterWaitStartTimer, timeDilation);
			}
		}
		OnSetTimeDilation(timeDilation);
	}

	protected abstract void OnSetTimeDilation(float timeDilation);

	protected abstract void StartImmediately();

	protected int PlayWarningEffect()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (WarningEffect.Length == 0)
		{
			return 0;
		}
		FTransformDouble actorTransform = OwnerEntity.GetComponent<BaseActorComponent>().ActorTransform;
		FTransformDouble val = CasterRelTransform.ToUeTransform();
		FTransformDouble value = (ref val) * (ref actorTransform);
		int num = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(value), WarningEffect, "[BatchBulletCasterComponent] PlayWarningEffect", new EffectContext(((ObjectBase)OwnerEntity).Id));
		SetEffectParam(num);
		return num;
	}

	protected abstract void SetEffectParam(int effectHandleId);
}
