using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using UnrealEngine;

public class BulletLogicReboundController : BulletLogicController<LogicDataRebound, BulletInfo>
{
	private const float OUTER_RADIUS = 100f;

	private readonly BulletActorComponent? ActorComponent;

	private readonly BulletInfo? BulletInfo;

	public BulletLogicReboundController(LogicDataRebound logicConfig, Entity bullet)
		: base(logicConfig, bullet)
	{
		ActorComponent = bullet.GetComponent<BulletActorComponent>();
		BulletInfo = Bullet.GetBulletInfo();
	}

	public override void OnInit()
	{
		Bullet.GetBulletInfo().BulletDataMain.Execution.ReboundBitMask |= LogicController.ReboundBitMask;
	}

	public override void BulletLogicAction(BulletInfo? otherBulletInfo = null)
	{
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		int reboundChannel = otherBulletInfo.BulletDataMain.Logic.ReboundChannel;
		if ((LogicController.ReboundBitMask & reboundChannel) <= 0)
		{
			return;
		}
		if (LogicController.EffectRebound != (TSoftObjectPtr<UEffectModelBase>)null)
		{
			TSoftObjectPtr<UObject> val = LogicController.EffectRebound.As<UObject>();
			if (UKismetSystemLibrary.IsValidSoftObjectReference(ref val))
			{
				Entity attacker = otherBulletInfo.Attacker;
				BaseActorComponent component = attacker.GetComponent<BaseActorComponent>();
				if (component != null)
				{
					CharacterHitComponent component2 = attacker.GetComponent<CharacterHitComponent>();
					if (component2 != null)
					{
						FVectorDouble val2 = UKismetMathLibrary.Conv_VectorToVectorDouble(LogicController.PositionOffset);
						FTransformDouble actorTransform = component.ActorTransform;
						FVectorDouble val3 = UKismetMathLibrary.D_TransformLocation(ref actorTransform, val2);
						actorTransform = component.ActorTransform;
						FRotator val4 = UKismetMathLibrary.D_TransformRotation(ref actorTransform, LogicController.RotationOffset);
						FVector val5 = FVectorDouble.op_Implicit(ref Vector.OneVectorDouble);
						FTransformDouble transform = new FTransformDouble(ref val4, ref val3, ref val5);
						component2.OnReboundSuccess(LogicController.EffectRebound, transform, otherBulletInfo.EffectInfo.DisablePostProcess);
					}
				}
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
					FVectorDouble value = Global.CharacterCameraManager.D_GetCameraLocation();
					CameraController.Instance.PlayWorldCameraShake(TSubclassOf<UCameraShakeBase>.op_Implicit(shakeType), value, 0f, 100f, 1f, shakeTowardsEpicenter: false);
				}), 100, "js_undefined");
			}
		}
		if ((UnrealScriptStructProxy)(object)LogicController.CameraModified != (UnrealScriptStructProxy)null && (LogicController.CameraModified.摄像机配置.IsAiControlModifier || !CameraUtility.CheckIsAiControlRole((Entity?)(object)BulletInfo.AttackerHandle?.Entity)))
		{
			((Entity)CameraController.Instance.MainModel.FightCamera).GetComponent<FightCameraLogicComponent>().ApplyCameraModify(null, LogicController.CameraModified.持续时间, LogicController.CameraModified.淡入时间, LogicController.CameraModified.淡出时间, LogicController.CameraModified.摄像机配置, null);
		}
		int num = LogicController.BulletRowName.Num();
		long? contextId = BulletInfo.ContextId;
		for (int num2 = 0; num2 < num; num2++)
		{
			string bulletRowName = LogicController.BulletRowName.Get(num2);
			HashSet<string> parentIds = BulletUtil.CollectParentsId(BulletInfo);
			BulletEntity bulletEntity = BulletController.Instance.CreateBulletCustomTarget(BulletInfo.Attacker, bulletRowName, ActorComponent.ActorTransform, new BulletController.BulletCreateParams
			{
				SyncType = EBulletSyncType.SyncCreate,
				ParentId = ((ObjectBase)Bullet).Id,
				SkillId = BulletInfo.BulletInitParams.SkillId,
				SkillContextId = BulletInfo.BulletInitParams.SkillContextId,
				Source = (EBulletCreateSource)1,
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
		if (LogicController.DestroyOtherBullet)
		{
			BulletController.Instance.DestroyBullet(otherBulletInfo.BulletEntityId, summonChild: false);
		}
	}
}
