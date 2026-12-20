using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using UnrealEngine;

public class BulletLogicBulletCollisionController : BulletLogicController<LogicDataBulletCollision, BulletInfo>
{
	private const float OUTER_RADIUS = 100f;

	private readonly BulletActorComponent? ActorComponent;

	private readonly BulletInfo? BulletInfo;

	private readonly HashSet<int> TriggeredBulletIds = new HashSet<int>();

	public BulletLogicBulletCollisionController(LogicDataBulletCollision logicConfig, Entity bullet)
		: base(logicConfig, bullet)
	{
		ActorComponent = bullet.GetComponent<BulletActorComponent>();
		BulletInfo = Bullet.GetBulletInfo();
	}

	public override void BulletLogicAction(BulletInfo? otherBulletInfo = null)
	{
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		if (BulletInfo.AttackerId != otherBulletInfo.AttackerId)
		{
			return;
		}
		TArray<string> triggerBulletIds = LogicController.TriggerBulletIds;
		if (triggerBulletIds != null && triggerBulletIds.Num() > 0)
		{
			string bulletRowName = otherBulletInfo.BulletRowName;
			bool flag = false;
			for (int i = 0; i < triggerBulletIds.Num(); i++)
			{
				if (triggerBulletIds.Get(i) == bulletRowName)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return;
			}
		}
		int bulletEntityId = otherBulletInfo.BulletEntityId;
		if (TriggeredBulletIds.Contains(bulletEntityId))
		{
			return;
		}
		Vector actorLocationProxy = ActorComponent.ActorLocationProxy;
		Vector val = BulletPool.CreateVector();
		switch ((EBulletCollisionSpawnPosition)LogicController.BulletPosition)
		{
		case EBulletCollisionSpawnPosition.SelfLocation:
			val.FromUeVector(actorLocationProxy);
			break;
		case EBulletCollisionSpawnPosition.CollisionPoint:
			if (!ComputeSelfRadiusPoint(otherBulletInfo, val))
			{
				BulletPool.RecycleVector(val);
				return;
			}
			break;
		default:
		{
			BulletActorComponent component = ((Entity)otherBulletInfo.Entity).GetComponent<BulletActorComponent>();
			actorLocationProxy.Addition(component.ActorLocationProxy, val);
			val.MultiplyEqual(0.5);
			break;
		}
		}
		TriggeredBulletIds.Add(bulletEntityId);
		EBulletCollisionDestroyType destroyType = (EBulletCollisionDestroyType)LogicController.DestroyType;
		if (destroyType == EBulletCollisionDestroyType.DestroySelf || destroyType == EBulletCollisionDestroyType.DestroyBoth)
		{
			BulletController.Instance.DestroyBullet(BulletInfo.BulletEntityId, summonChild: false);
		}
		if (destroyType == EBulletCollisionDestroyType.DestroyOther || destroyType == EBulletCollisionDestroyType.DestroyBoth)
		{
			BulletController.Instance.DestroyBullet(otherBulletInfo.BulletEntityId, summonChild: false);
		}
		FVectorDouble val4;
		FVector val5;
		if (LogicController.EffectCollision != (TSoftObjectPtr<UEffectModelBase>)null)
		{
			TSoftObjectPtr<UObject> val2 = LogicController.EffectCollision.As<UObject>();
			if (UKismetSystemLibrary.IsValidSoftObjectReference(ref val2))
			{
				Vector val3 = BulletPool.CreateVector();
				if (LogicController.PositionOffset != default(FVector))
				{
					val3.Set(val.X + (double)LogicController.PositionOffset.X, val.Y + (double)LogicController.PositionOffset.Y, val.Z + (double)LogicController.PositionOffset.Z);
				}
				else
				{
					val3.Set(val.X, val.Y, val.Z);
				}
				FRotator rotationOffset = LogicController.RotationOffset;
				val4 = val3.ToUeVector(false);
				val5 = FVectorDouble.op_Implicit(ref Vector.OneVectorDouble);
				FTransformDouble transform = new FTransformDouble(ref rotationOffset, ref val4, ref val5);
				BulletStaticFunction.PlayBulletEffect((UObject)(object)BulletInfo.Actor, ((FSoftObjectPtr)LogicController.EffectCollision).ToAssetPathName(), transform, BulletInfo, "BulletCollision");
				BulletPool.RecycleVector(val3);
			}
		}
		if (LogicController.ScreenShake != (TSoftClassPtr<UCameraShakeBase>)null)
		{
			TSoftClassPtr<UObject> val6 = LogicController.ScreenShake.As<UObject>();
			if (UKismetSystemLibrary.IsValidSoftClassReference(ref val6) && CharacterUtils.CanCharacterMonsterOrSummonedDisplayEffect(BulletInfo.AttackerHandle) && BulletUtil.CheckAttackerAiControlEffective(BulletInfo))
			{
				ResourceSystem.Instance.LoadAsync<UClass>(((FSoftObjectPtr)LogicController.ScreenShake).ToAssetPathName(), (Action<UClass, string>)((UClass? shakeType, string path) =>
				{
					//IL_0005: Unknown result type (might be due to invalid IL or missing references)
					//IL_000a: Unknown result type (might be due to invalid IL or missing references)
					//IL_0011: Unknown result type (might be due to invalid IL or missing references)
					//IL_001b: Unknown result type (might be due to invalid IL or missing references)
					FVectorDouble value2 = Global.CharacterCameraManager.D_GetCameraLocation();
					CameraController.Instance.PlayWorldCameraShake(TSubclassOf<UCameraShakeBase>.op_Implicit(shakeType), value2, 0f, 100f, 1f, shakeTowardsEpicenter: false);
				}), 100, "js_undefined");
			}
		}
		if ((UnrealScriptStructProxy)(object)LogicController.CameraModified != (UnrealScriptStructProxy)null && (LogicController.CameraModified.摄像机配置.IsAiControlModifier || !CameraUtility.CheckIsAiControlRole((Entity?)(object)BulletInfo.AttackerHandle?.Entity)))
		{
			((Entity)CameraController.Instance.MainModel.FightCamera).GetComponent<FightCameraLogicComponent>().ApplyCameraModify(null, LogicController.CameraModified.持续时间, LogicController.CameraModified.淡入时间, LogicController.CameraModified.淡出时间, LogicController.CameraModified.摄像机配置, null);
		}
		int num = LogicController.BulletRowName?.Num() ?? 0;
		long? contextId = BulletInfo.ContextId;
		FRotator rotationOffset2 = LogicController.RotationOffset;
		val4 = val.ToUeVector(false);
		val5 = FVectorDouble.op_Implicit(ref Vector.OneVectorDouble);
		FTransformDouble value = new FTransformDouble(ref rotationOffset2, ref val4, ref val5);
		for (int num2 = 0; num2 < num; num2++)
		{
			string bulletRowName2 = LogicController.BulletRowName.Get(num2);
			HashSet<string> parentIds = BulletUtil.CollectParentsId(BulletInfo);
			BulletEntity bulletEntity = BulletController.Instance.CreateBulletCustomTarget(BulletInfo.Attacker, bulletRowName2, value, new BulletController.BulletCreateParams
			{
				SyncType = EBulletSyncType.SyncCreate,
				ParentId = ((ObjectBase)Bullet).Id,
				SkillId = BulletInfo.BulletInitParams.SkillId,
				SkillContextId = BulletInfo.BulletInitParams.SkillContextId,
				Source = (EBulletCreateSource)2,
				BattleContext = BulletInfo.BulletInitParams.BattleContext,
				ParentIds = parentIds
			}, contextId);
			if (bulletEntity != null && ((ObjectBase)bulletEntity).Valid)
			{
				BulletInfo bulletInfo = bulletEntity.GetBulletInfo();
				if (bulletInfo.BulletDataMain.Render.HandOverParentEffect)
				{
					BulletStaticFunction.HandOverEffects(BulletInfo, bulletInfo);
				}
			}
		}
		BulletPool.RecycleVector(val);
	}

	public override void OnBulletDestroy()
	{
		TriggeredBulletIds.Clear();
	}

	private bool ComputeSelfRadiusPoint(BulletInfo otherBulletInfo, Vector outLocation)
	{
		EBulletShape shape = BulletInfo.BulletDataMain.Base.Shape;
		if (shape != EBulletShape.Sphere && shape != EBulletShape.Cylinder)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("BulletId", BulletInfo.BulletRowName);
			buffer[1] = ("Shape", shape);
			instance.Error((ELogModule)74, (ELogAuthor)21, "子弹互撞：生成位置配置为“GB外径上朝向引信方向的点”时，子弹形状必须为球形或圆柱", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		double x = BulletInfo.Size.X;
		Vector val = BulletPool.CreateVector();
		Vector centerLocation = BulletInfo.CenterLocation;
		val.Set(centerLocation.X, centerLocation.Y, centerLocation.Z);
		Vector val2 = BulletPool.CreateVector();
		otherBulletInfo.CenterLocation.Subtraction(val, val2);
		bool result = false;
		if (shape == EBulletShape.Cylinder)
		{
			double num = val2.Size2D();
			if (num >= x)
			{
				double num2 = x / num;
				double z = BulletInfo.Size.Z;
				double num3 = Math.Max(0.0 - z, Math.Min(z, val2.Z));
				outLocation.Set(val.X + val2.X * num2, val.Y + val2.Y * num2, val.Z + num3);
				result = true;
			}
		}
		else if (val2.Size() >= x && val2.Normalize(9.99999993922529E-09))
		{
			val2.MultiplyEqual(x);
			outLocation.Set(val.X + val2.X, val.Y + val2.Y, val.Z + val2.Z);
			result = true;
		}
		BulletPool.RecycleVector(val);
		BulletPool.RecycleVector(val2);
		return result;
	}
}
