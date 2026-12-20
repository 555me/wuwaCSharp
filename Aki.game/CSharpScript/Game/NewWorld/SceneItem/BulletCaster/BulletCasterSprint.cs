using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Effect;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.BulletCaster;

public class BulletCasterSprint : BulletCasterCommon
{
	private const string WARNING_EFFECT_LENGTH_KEY = "length";

	private const string WARNING_EFFECT_WIDTH_KEY = "width";

	public BulletCasterSprint(BulletCasterInitParam bulletCasterInitParam)
		: base(bulletCasterInitParam)
	{
	}

	protected override void OnStart()
	{
	}

	protected override void StartImmediately()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Expected Obj, but got Unknown
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Expected Obj, but got Unknown
		if (CasterConfig.FlyTime < 20)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)40, "Bullet飞行时间<=0", new ReadOnlySpan<(string, object)>(("OwnerEntityId", (object)((ObjectBase)OwnerEntity).Id)));
			return;
		}
		FTransformDouble actorTransform = OwnerEntity.GetComponent<BaseActorComponent>().ActorTransform;
		FTransformDouble val = CasterRelTransform.ToUeTransform();
		FTransformDouble value = (ref val) * (ref actorTransform);
		Vector commonTempVector = MathUtils.Instance.CommonTempVector;
		CasterRelTransform.GetRotation().GetForwardVector(commonTempVector).GetSafeNormal(commonTempVector, 1E-08);
		commonTempVector.MultiplyEqual((double)CasterConfig.FlyDistance);
		FVectorDouble val2 = commonTempVector.ToUeVector(false);
		FVectorDouble val3 = actorTransform.TransformVector(ref val2);
		EntityHandle sceneBulletOwner = BulletController.Instance.GetSceneBulletOwner();
		if (sceneBulletOwner == null || !sceneBulletOwner.IsInit)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)40, "Bullet生成错误, 找不到场景子弹owner", new ReadOnlySpan<(string, object)>(("OwnerEntityId", (object)((ObjectBase)OwnerEntity).Id)));
			return;
		}
		val2 = value.GetLocation();
		FVectorDouble value2 = (ref val2) + (ref val3);
		BulletEntity bulletEntity = BulletController.Instance.CreateBulletCustomTarget((Entity?)(object)sceneBulletOwner.Entity, CasterConfig.BulletType.ToString(), value, new BulletController.BulletCreateParams
		{
			InitTargetLocation = value2
		}, BulletContextId);
		if (bulletEntity == null || !((ObjectBase)bulletEntity).Valid)
		{
			return;
		}
		int bulletId = ((ObjectBase)bulletEntity).Id;
		TimerHandle val4 = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			DestroyBulletTimers.Remove(bulletId);
			BulletController.Instance.DestroyBullet(bulletId, summonChild: false);
		}), (float)(CasterConfig.WarningTime + CasterConfig.FlyTime), (Stat)null, (string)null, true, 1f);
		if (val4 != null)
		{
			DestroyBulletTimers[bulletId] = val4;
		}
		float bulletSpeed = (float)CasterConfig.FlyDistance / ((float)CasterConfig.FlyTime * 0.001f);
		if (CasterConfig.WarningTime < 20)
		{
			BulletController.Instance.SetBulletSpeedRatio(bulletId, bulletSpeed);
		}
		else
		{
			int warningEffectHandle = PlayWarningEffect();
			if (EffectSystem.Instance.IsValid(warningEffectHandle))
			{
				WarningEffectHandles.Add(warningEffectHandle);
			}
			BulletController.Instance.SetBulletSpeedRatio(bulletId, 0f);
			TimerHandle waitWarningTimer = null;
			waitWarningTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				if (EffectSystem.Instance.IsValid(warningEffectHandle))
				{
					EffectSystem.Instance.StopEffectById(warningEffectHandle, "[BulletCaster] WarnEnd", immediately: false);
				}
				WarningEffectHandles.Remove(warningEffectHandle);
				BulletWaitWarningTimers.Remove(waitWarningTimer);
				BulletController.Instance.SetBulletSpeedRatio(bulletId, bulletSpeed);
			}), (float)CasterConfig.WarningTime, (Stat)null, (string)null, true, 1f);
			if (waitWarningTimer != null)
			{
				BulletWaitWarningTimers.Add(waitWarningTimer);
			}
		}
		SetTimeDilationRespectOwnerEntity();
	}

	protected override void SetEffectParam(int effectHandleId)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		EffectParameterNiagara effectParameterNiagara = new EffectParameterNiagara();
		int num = 2;
		List<(FName, float)> list = new List<(FName, float)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(FName, float)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (FNameUtil.GetDynamicFName("length").Value, CasterConfig.FlyDistance);
		num2++;
		span[num2] = (FNameUtil.GetDynamicFName("width").Value, CasterConfig.WarningWidth);
		effectParameterNiagara.UserParameterFloat = list;
		EffectParameterNiagara parameter = effectParameterNiagara;
		EffectSystem.Instance.SetEffectParameterNiagara(effectHandleId, parameter);
	}
}
