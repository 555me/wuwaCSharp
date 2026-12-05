using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Effect;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.BulletCaster;

public class BulletCasterStationary : BulletCasterCommon
{
	private const string WARNING_EFFECT_USER_PARAM_NAME = "radius";

	public BulletCasterStationary(BulletCasterInitParam bulletCasterInitParam)
		: base(bulletCasterInitParam)
	{
	}

	protected override void OnStart()
	{
	}

	protected override void SetEffectParam(int effectHandleId)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		EffectParameterNiagara effectParameterNiagara = new EffectParameterNiagara();
		int num = 1;
		List<(FName, float)> list = new List<(FName, float)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(FName, float)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (FNameUtil.GetDynamicFName("radius").Value, CasterConfig.WarningWidth);
		effectParameterNiagara.UserParameterFloat = list;
		EffectParameterNiagara parameter = effectParameterNiagara;
		EffectSystem.Instance.SetEffectParameterNiagara(effectHandleId, parameter);
	}

	protected override void StartImmediately()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		int warningEffectHandle = PlayWarningEffect();
		if (EffectSystem.Instance.IsValid(warningEffectHandle))
		{
			WarningEffectHandles.Add(warningEffectHandle);
		}
		TimerHandle waitWarningTimer = null;
		waitWarningTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			if (EffectSystem.Instance.IsValid(warningEffectHandle))
			{
				EffectSystem.Instance.StopEffectById(warningEffectHandle, "[BulletCaster] WarnEnd", immediately: false);
			}
			WarningEffectHandles.Remove(warningEffectHandle);
			BulletWaitWarningTimers.Remove(waitWarningTimer);
			FireBullet();
		}), (float)CasterConfig.WarningTime, (Stat)null, (string)null, true, 1f);
		if (waitWarningTimer != null)
		{
			BulletWaitWarningTimers.Add(waitWarningTimer);
		}
		SetTimeDilationRespectOwnerEntity();
	}

	private int FireBullet()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Expected Obj, but got Unknown
		FTransformDouble actorTransform = OwnerEntity.GetComponent<BaseActorComponent>().ActorTransform;
		FTransformDouble val = CasterRelTransform.ToUeTransform();
		FTransformDouble value = (ref val) * (ref actorTransform);
		EntityHandle sceneBulletOwner = BulletController.Instance.GetSceneBulletOwner();
		if (sceneBulletOwner == null || !sceneBulletOwner.IsInit)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("OwnerEntityId", ((ObjectBase)OwnerEntity).Id);
			buffer[1] = ("sceneBulletOwner", sceneBulletOwner);
			buffer[2] = ("MovementType", (object)(EBatchBulletMovementType)1);
			instance.Error((ELogModule)74, (ELogAuthor)73, "Bullet生成错误, 找场景子弹owner还未初始化", (ReadOnlySpan<(string, object)>)buffer);
			return -1;
		}
		BulletEntity bulletEntity = BulletController.Instance.CreateBulletCustomTarget((Entity?)(object)sceneBulletOwner.Entity, CasterConfig.BulletType.ToString(), value, new BulletController.BulletCreateParams
		{
			InitTargetLocation = value.GetLocation()
		}, BulletContextId);
		if (bulletEntity == null || !((ObjectBase)bulletEntity).Valid)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("OwnerEntityId", ((ObjectBase)OwnerEntity).Id);
			buffer2[1] = ("BulletContextId", BulletContextId);
			buffer2[2] = ("MovementType", (object)(EBatchBulletMovementType)1);
			instance2.Error((ELogModule)74, (ELogAuthor)73, "Bullet生成错误", (ReadOnlySpan<(string, object)>)buffer2);
			return -1;
		}
		int bulletId = ((ObjectBase)bulletEntity).Id;
		BulletController.Instance.SetBulletSpeedRatio(bulletId, 0f);
		TimerHandle val2 = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			DestroyBulletTimers.Remove(bulletId);
			BulletController.Instance.DestroyBullet(bulletId, summonChild: false);
		}), (float)CasterConfig.FlyTime, (Stat)null, (string)null, true, 1f);
		if (val2 != null)
		{
			DestroyBulletTimers[bulletId] = val2;
		}
		return bulletId;
	}
}
