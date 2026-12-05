using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Data.Fight.Struct;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;
using CSharpScript.Game.NewWorld.SceneItem;
using UnrealEngine;

public class FollowShootAutoAimHandle : HudUnitHandleBase
{
	private const string PROFILE_KEY = "FollowShootAutoAimHandle_IsBlock";

	[StaticVariableRuleIgnore]
	private static readonly Stat TickStatsObject = Stat.Create("[BattleView]FollowShootAimHandleTick", "", "");

	private HudUnitBase? AimUnit;

	private EntityHandle? EntityHandle;

	private BaseActorComponent? ActorComponent;

	private FollowShooterComponent? FollowShooterComponent;

	private readonly Vector2D ScreenPos = new Vector2D();

	private EFollowType FollowType;

	private WeakReference<AActor>? LockOnTargetWeakRef;

	private UTraceLineElement? AimedLineTraceElement;

	private float TimeCount;

	protected override void OnInitialize()
	{
		base.OnInitialize();
		EntityHandle entityHandle = BattleUiModel.Instance.FormationData?.GetFollowerEntityHandle();
		RefreshEntity(entityHandle);
	}

	private void RefreshEntity(EntityHandle? entityHandle)
	{
		if (entityHandle != EntityHandle)
		{
			RemoveEntityEvents();
			if (entityHandle == null || !entityHandle.Valid)
			{
				EntityHandle = null;
				ActorComponent = null;
				FollowShooterComponent = null;
				return;
			}
			EntityHandle = entityHandle;
			WorldEntity? entity = EntityHandle.Entity;
			ActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
			WorldEntity? entity2 = EntityHandle.Entity;
			FollowShooterComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<FollowShooterComponent>() : null);
			AddEntityEvents();
			RefreshUnit();
		}
	}

	private void RefreshUnit()
	{
	}

	protected override void OnDestroyed()
	{
		DestroyCameraAimUnit();
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<bool>(EEventName.SetFollowShootAutoAimVisible, OnSetAimVisible);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.RemoveAllTargetUseKey(this);
		EventSystem.Instance.Remove<bool>(EEventName.SetFollowShootAutoAimVisible, OnSetAimVisible);
	}

	private void AddEntityEvents()
	{
		EventSystem.Instance.AddWithTargetUseHoldKey<ERemoveEntityType, EntityHandle>(this, EntityHandle, EEventName.RemoveEntity, OnRemoveEntity);
	}

	private void RemoveEntityEvents()
	{
		if (EntityHandle != null)
		{
			EventSystem.Instance.RemoveWithTargetUseKey<ERemoveEntityType, EntityHandle>(this, EntityHandle, EEventName.RemoveEntity, OnRemoveEntity);
		}
	}

	protected override void OnTick(float delta)
	{
		RefreshLockOnTarget(delta);
		RefreshAimStatus(delta);
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		if (EntityHandle == handle)
		{
			RemoveEntityEvents();
		}
	}

	private void OnSetAimVisible(bool bVisible)
	{
		if (bVisible)
		{
			EntityHandle entityHandle = BattleUiModel.Instance.FormationData?.GetFollowerEntityHandle();
			RefreshEntity(entityHandle);
			EFollowType followType = BattleUiModel.Instance.FormationData.GetFollowType();
			if (followType != FollowType && AimUnit != null)
			{
				DestroyHudUnit(AimUnit);
				AimUnit = null;
			}
			FollowType = followType;
			if (AimUnit == null)
			{
				NewCameraAimUnit();
				return;
			}
		}
		if (AimUnit != null)
		{
			AimUnit.SetVisible(bVisible);
		}
	}

	private void NewCameraAimUnit()
	{
		string sightResId = BattleUiModel.Instance.FormationData.GetSightResId();
		string.IsNullOrEmpty(sightResId);
		switch (FollowType)
		{
		case EFollowType.FollowAutoAim:
			NewHudUnitWithReturn(typeof(FollowShootAutoAimUnit), string.IsNullOrEmpty(sightResId) ? "UiView_SightB" : sightResId, out AimUnit, showAfterCreate: true, (HudUnitBase _) =>
			{
				RefreshUnit();
			});
			break;
		case EFollowType.FollowVisionCar:
			NewHudUnitWithReturn(typeof(FollowShootVisionCarUnit), string.IsNullOrEmpty(sightResId) ? "UiView_VisionCarSight" : sightResId, out AimUnit, showAfterCreate: true, (HudUnitBase _) =>
			{
				AimUnit?.SetActive(visibility: true);
				RefreshUnit();
			});
			break;
		case EFollowType.FollowOnlyAutoAim:
			NewHudUnitWithReturn(typeof(FollowShootOnlyAutoAimUnit), string.IsNullOrEmpty(sightResId) ? "UiView_VisionCarSight" : sightResId, out AimUnit, showAfterCreate: true, (HudUnitBase _) =>
			{
				AimUnit?.SetActive(visibility: true);
				RefreshUnit();
			});
			break;
		case EFollowType.FollowAutoAimNoRing:
			NewHudUnitWithReturn(typeof(FollowShootAutoAimUnit), string.IsNullOrEmpty(sightResId) ? "UiView_SightB" : sightResId, out AimUnit, showAfterCreate: true, (HudUnitBase _) =>
			{
				RefreshUnit();
				if (AimUnit is FollowShootAutoAimUnit followShootAutoAimUnit)
				{
					followShootAutoAimUnit.SetRingAimVisible(isVisible: false);
				}
			});
			break;
		}
		AimUnit?.SetVisible(bVisible: true);
	}

	private void DestroyCameraAimUnit()
	{
		if (AimUnit != null)
		{
			DestroyHudUnit(AimUnit);
			AimUnit = null;
		}
	}

	private void RefreshAimStatus(float deltaTime)
	{
		HudUnitBase? aimUnit = AimUnit;
		if (aimUnit == null || !aimUnit.GetVisible())
		{
			return;
		}
		WeakReference<AActor> weakReference = FollowShooterComponent?.LockOnTarget;
		bool flag = weakReference != null && RefreshTargetPosition(weakReference, deltaTime);
		AActor val = null;
		WeakReference<AActor>? lockOnTargetWeakRef = LockOnTargetWeakRef;
		if (lockOnTargetWeakRef != null && lockOnTargetWeakRef.TryGetTarget(out AActor target))
		{
			val = target;
		}
		AActor val2 = null;
		if (weakReference != null && weakReference.TryGetTarget(out var target2))
		{
			val2 = target2;
		}
		bool isTargetChanged = val != val2;
		if (flag)
		{
			LockOnTargetWeakRef = weakReference;
		}
		HudUnitBase aimUnit2 = AimUnit;
		if (!(aimUnit2 is FollowShootAutoAimUnit followShootAutoAimUnit))
		{
			if (!(aimUnit2 is FollowShootVisionCarUnit followShootVisionCarUnit))
			{
				if (aimUnit2 is FollowShootOnlyAutoAimUnit followShootOnlyAutoAimUnit)
				{
					followShootOnlyAutoAimUnit.SetTargetAimVisible(flag, isTargetChanged);
				}
			}
			else
			{
				followShootVisionCarUnit.SetTargetAimVisible(flag, isTargetChanged);
			}
		}
		else
		{
			followShootAutoAimUnit.SetTargetAimVisible(flag, isTargetChanged);
		}
	}

	private void RefreshLockOnTarget(float delta)
	{
		SLockOnFollowShooter sLockOnFollowShooter = FollowShooterComponent?.FollowShooterConfig?.LockOnConfig;
		FollowShooterComponent? followShooterComponent = FollowShooterComponent;
		if (followShooterComponent == null || !followShooterComponent.GetEnable() || (UnrealScriptStructProxy)(object)sLockOnFollowShooter == (UnrealScriptStructProxy)null || !sLockOnFollowShooter.Enable || sLockOnFollowShooter.GapTime <= 0f)
		{
			return;
		}
		if (sLockOnFollowShooter.ArrayAutoAimConfig.Num() > 0)
		{
			bool flag = false;
			for (int i = 0; i < sLockOnFollowShooter.ArrayAutoAimConfig.Num(); i++)
			{
				if (FollowShooterDrone.ShouldUpdateRotationToAimAtLockOnTarget(sLockOnFollowShooter.ArrayAutoAimConfig.Get(i), ((ObjectBase)((EntityComponent)FollowShooterComponent).Entity).Id))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				FollowShooterComponent.LockOnTarget = null;
				return;
			}
		}
		int? bulletAttackerEntityId = FollowUtils.GetPlayerFollowHandler<IPlayerFollowerFollowShooterHandler>(FollowShooterComponent.PlayerId)?.GetFollowShooterCustomEntityId(sLockOnFollowShooter.CustomEntityKey);
		if (TimeCount == 0f)
		{
			AActor val = LockOnCircle(sLockOnFollowShooter, ActorComponent.Owner, sLockOnFollowShooter.Distance, sLockOnFollowShooter.WorldDistanceWeight, sLockOnFollowShooter.Radius, sLockOnFollowShooter.ScreenDistanceWeight, sLockOnFollowShooter.CharacterExtraWeight, sLockOnFollowShooter.SceneItemExtraWeight, sLockOnFollowShooter.LockOnGameplayTagContainer, sLockOnFollowShooter.IgnoreLockOnGameplayTagContainer, FollowShooterComponent.LockableCategories, new int[2] { 64, 256 }, bulletAttackerEntityId);
			FollowShooterComponent.LockOnTarget = ((val != null) ? new WeakReference<AActor>(val) : null);
		}
		TimeCount += delta;
		if (TimeCount > sLockOnFollowShooter.GapTime * (float)TimeUtil.Instance.InverseMillisecond)
		{
			TimeCount = 0f;
		}
	}

	private UKuroHitResult? AimTrace(AActor fromWhom, FVectorDouble startLocation, FVectorDouble endLocation)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (AimedLineTraceElement == null)
		{
			AimedLineTraceElement = UE.NewObject<UTraceLineElement>((UnrealUObject)null, (string)null, (EObjectFlags)0);
			((UTraceBaseElement)AimedLineTraceElement).bIsSingle = true;
			((UTraceBaseElement)AimedLineTraceElement).bIgnoreSelf = true;
			((UTraceBaseElement)AimedLineTraceElement).SetTraceTypeQuery(KuroTraceTypeQuery.IkGround);
		}
		((UTraceBaseElement)AimedLineTraceElement).WorldContextObject = (UObject)(object)fromWhom;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)AimedLineTraceElement, (IVector)(object)startLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)AimedLineTraceElement, (IVector)(object)endLocation);
		if (!TraceElementCommon.Instance.LineTrace(AimedLineTraceElement, "FollowShootAutoAimHandle_IsBlock"))
		{
			return null;
		}
		return ((UTraceBaseElement)AimedLineTraceElement).HitResult;
	}

	private bool RefreshTargetPosition(WeakReference<AActor> target, float deltaTime)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (!target.TryGetTarget(out AActor target2) || target2 == null || !((UnrealObject)target2).IsValid())
		{
			return false;
		}
		Nullable lockOnTargetLocation = LockOnUtils.GetLockOnTargetLocation(target2);
		if (!lockOnTargetLocation.HasValue)
		{
			return false;
		}
		if (!HudUnitUtils.PositionUtil.ProjectWorldToScreen(lockOnTargetLocation.Value, ScreenPos))
		{
			return false;
		}
		HudUnitBase aimUnit = AimUnit;
		if (!(aimUnit is FollowShootAutoAimUnit followShootAutoAimUnit))
		{
			if (!(aimUnit is FollowShootVisionCarUnit followShootVisionCarUnit))
			{
				if (aimUnit is FollowShootOnlyAutoAimUnit followShootOnlyAutoAimUnit)
				{
					followShootOnlyAutoAimUnit.SetTargetItemOffset((float)ScreenPos.X, (float)ScreenPos.Y);
				}
			}
			else
			{
				followShootVisionCarUnit.SetTargetItemOffset((float)ScreenPos.X, (float)ScreenPos.Y);
			}
		}
		else
		{
			followShootAutoAimUnit.SetTargetItemOffset((float)ScreenPos.X, (float)ScreenPos.Y);
		}
		return true;
	}

	private AActor? LockOnCircle(SLockOnFollowShooter lockOnConfig, AActor fromWhom, float distance, float distanceWeight, float radius, float screenDistanceWeight, float characterExtraWeight, float sceneItemExtraWeight, FGameplayTagContainer lockOnGameplayTagContainer, FGameplayTagContainer ignoreLockOnGameplayTagContainer, List<IEntityCategory>? lockableEntityCategories, int[]? lockablePartitionObjectTypes, int? bulletAttackerEntityId)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Expected I4, but got Unknown
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Invalid comparison between Unknown and I4
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		double num = double.MinValue;
		AActor val = null;
		FVectorDouble startLocation = fromWhom.D_K2_GetActorLocation();
		FVectorDouble val2;
		if (bulletAttackerEntityId.HasValue)
		{
			IReadOnlyCollection<BulletEntity> bulletSetByAttacker = BulletModel.Instance.GetBulletSetByAttacker(bulletAttackerEntityId.Value);
			if (bulletSetByAttacker == null)
			{
				return null;
			}
			double num2 = distance;
			foreach (BulletEntity item in bulletSetByAttacker)
			{
				string bulletRowName = item.GetBulletInfo().BulletRowName;
				if (!lockOnConfig.CustomBulletTargetRowNameSet.Contains(bulletRowName))
				{
					continue;
				}
				BulletActorComponent bulletActorComponent = ((Entity)item).CheckGetComponent<BulletActorComponent>();
				if (bulletActorComponent != null)
				{
					FVectorDouble actorLocation = bulletActorComponent.ActorLocation;
					val2 = (ref startLocation) - (ref actorLocation);
					double num3 = val2.Size();
					if (num3 < num2)
					{
						num2 = num3;
						val = ((Entity)item).CheckGetComponent<BulletActorComponent>()?.Owner;
					}
				}
			}
			if (val != null)
			{
				return val;
			}
		}
		List<EntityHandle> list = new List<EntityHandle>();
		CreatureModel.Instance.GetEntitiesInRange(distance, (EEntityTypeQuery)511, list);
		foreach (EntityHandle item2 in list)
		{
			if (!LockOnUtils.IsValidLockOnTarget(item2, lockOnGameplayTagContainer, ignoreLockOnGameplayTagContainer))
			{
				continue;
			}
			float num4 = 0f;
			CreatureDataComponent component = ((Entity)item2.Entity).GetComponent<CreatureDataComponent>();
			AActor owner = ((Entity)item2.Entity).GetComponent<BaseActorComponent>().Owner;
			switch (component?.GetEntityType())
			{
			case (EEntityType)5L:
				if (((Entity)item2.Entity).GetComponent<SceneItemHitComponent>() == null || (int)component.GetBaseInfo().Camp != 7)
				{
					continue;
				}
				num4 = sceneItemExtraWeight;
				break;
			case (EEntityType)2L:
			case (EEntityType)8L:
			{
				BaseCharacterComponent component2 = ((Entity)item2.Entity).GetComponent<BaseCharacterComponent>();
				if (component2 != null && LockOnUtils.CheckFriendCamp((int)component2.Actor.Camp))
				{
					continue;
				}
				num4 = characterExtraWeight;
				break;
			}
			case (EEntityType)0L:
			case (EEntityType)1L:
				continue;
			}
			object category;
			if (component == null)
			{
				category = null;
			}
			else
			{
				BaseInfoComponent? baseInfo = component.GetBaseInfo();
				category = ((baseInfo != null) ? baseInfo.Category : null);
			}
			if (!CheckEntityCategoryMatch(lockableEntityCategories, (IEntityCategory?)category))
			{
				continue;
			}
			Nullable lockOnTargetLocation = LockOnUtils.GetLockOnTargetLocation(owner);
			if (!lockOnTargetLocation.HasValue)
			{
				continue;
			}
			bool flag = HudUnitUtils.PositionUtil.ProjectWorldToScreen(lockOnTargetLocation.Value, ScreenPos);
			double num5 = ScreenPos.Size();
			if (!flag || num5 > (double)radius)
			{
				continue;
			}
			UKuroHitResult val3 = AimTrace(fromWhom, startLocation, lockOnTargetLocation.Value);
			if (val3 != null && val3.bBlockingHit)
			{
				AActor val4 = val3.Actors.Get(0).Get();
				if (val4 == null)
				{
					continue;
				}
				AActor entityActorByChildActor = CreatureModel.Instance.GetEntityActorByChildActor(val4);
				if (owner != val4 && owner != entityActorByChildActor)
				{
					continue;
				}
			}
			FVectorDouble actorLocation = lockOnTargetLocation.Value;
			val2 = (ref startLocation) - (ref actorLocation);
			double num6 = val2.Size();
			double num7 = (1.0 - num6 / (double)distance) * (double)distanceWeight;
			double num8 = (1.0 - num5 / (double)radius) * (double)screenDistanceWeight;
			double num9 = num7 + num8 + (double)num4;
			if (!(num9 < num))
			{
				num = num9;
				val = owner;
			}
		}
		if (lockablePartitionObjectTypes != null && lockablePartitionObjectTypes.Length != 0)
		{
			UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)Global.BaseCharacter, TSubclassOf<UWorldSubsystem>.op_Implicit(UGamePartitionSubsystem.StaticClass()));
			UWorldSubsystem obj = ((subsystem is UGamePartitionSubsystem) ? subsystem : null);
			UGamePartition val5 = ((obj != null) ? ((UGamePartitionSubsystem)obj).GetGamePartition((EGamePartitionCellSizeType)0) : null);
			if (val5 != null && ((UnrealObject)val5).IsValid())
			{
				foreach (int num10 in lockablePartitionObjectTypes)
				{
					TArray<FGamePartitionObject> val6 = val5.RangeQuery(ref startLocation, (double)distance, num10, 0, true);
					int j = 0;
					for (int num11 = val6.Num(); j < num11; j++)
					{
						AActor val7 = val6.Get(j).Actor.Get();
						if (val7 == null || !((UnrealObject)val7).IsValid() || val7.bHidden)
						{
							continue;
						}
						Nullable lockOnTargetLocation2 = LockOnUtils.GetLockOnTargetLocation(val7);
						if (!lockOnTargetLocation2.HasValue)
						{
							continue;
						}
						bool flag2 = HudUnitUtils.PositionUtil.ProjectWorldToScreen(lockOnTargetLocation2.Value, ScreenPos);
						double num12 = ScreenPos.Size();
						if (flag2 && !(num12 > (double)radius))
						{
							FVectorDouble actorLocation = lockOnTargetLocation2.Value;
							val2 = (ref startLocation) - (ref actorLocation);
							double num13 = val2.Size();
							double num14 = MathUtils.Instance.Clamp((1.0 - num13 / (double)distance) * (double)distanceWeight, 0.0, 1.0);
							double num15 = MathUtils.Instance.Clamp((1.0 - num12 / (double)radius) * (double)screenDistanceWeight, 0.0, 1.0);
							double num16 = num14 + num15;
							if (!(num16 < num))
							{
								num = num16;
								val = val7;
							}
						}
					}
				}
			}
		}
		return val;
	}

	private bool CheckEntityCategoryMatch(List<IEntityCategory>? lockableCategories, IEntityCategory? category)
	{
		if (lockableCategories == null || lockableCategories.Count == 0)
		{
			return true;
		}
		if (category != null)
		{
			foreach (IEntityCategory lockableCategory in lockableCategories)
			{
				if (category.MatchConfig(lockableCategory))
				{
					return true;
				}
			}
		}
		return false;
	}

	public FollowShootAutoAimHandle()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
	}
}
