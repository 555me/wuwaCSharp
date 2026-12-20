using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.NewWorld.SceneItem;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using UnrealEngine;

public class TargetSelectionEnemySelector
{
	private const string PROFILE_KEY = "TargetSelectionEnemySelector_IsBlock";

	private readonly Vector2D ScreenPos = new Vector2D();

	private FVector2D ScreenPositionRef = new FVector2D();

	private readonly List<EntityHandle> CandidateEntities = new List<EntityHandle>();

	private UTraceLineElement? AimedLineTraceElement;

	private readonly Entity OwnerEntity;

	public TargetSelectionEnemySelector(Entity ownerEntity)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		OwnerEntity = ownerEntity;
	}

	public AActor? SelectBestEnemy(STargetSelectionConfig config)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		AActor val = OwnerEntity.GetComponent<BaseActorComponent>()?.Owner;
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return null;
		}
		float num = float.MinValue;
		AActor val2 = null;
		float num2 = float.MinValue;
		AActor val3 = null;
		FVectorDouble startLocation = val.D_K2_GetActorLocation();
		CandidateEntities.Clear();
		CreatureModel.Instance.GetEntitiesInRange(config.Distance, (EEntityTypeQuery)511, CandidateEntities);
		foreach (EntityHandle candidateEntity in CandidateEntities)
		{
			if (!LockOnUtils.IsValidLockOnTarget(candidateEntity, config.TargetRequiredTags, config.TargetIgnoredTags) || (object)candidateEntity.Entity == OwnerEntity)
			{
				continue;
			}
			AActor val4 = ((Entity)candidateEntity.Entity).GetComponent<BaseActorComponent>()?.Owner;
			if (val4 == null || !((UnrealObject)val4).IsValid() || !IsValidEnemyTargetType(candidateEntity))
			{
				continue;
			}
			Nullable lockOnTargetLocation = LockOnUtils.GetLockOnTargetLocation(val4);
			if (!lockOnTargetLocation.HasValue)
			{
				continue;
			}
			bool flag = ProjectWorldToScreen(lockOnTargetLocation.Value, ScreenPos);
			double num3 = ScreenPos.Size();
			if (!flag || num3 > (double)config.ScreenRadius || IsBlocked(val, startLocation, lockOnTargetLocation.Value, val4))
			{
				continue;
			}
			FVectorDouble value = lockOnTargetLocation.Value;
			FVectorDouble val5 = (ref startLocation) - (ref value);
			double num4 = val5.Size();
			double num5 = (1.0 - num4 / (double)config.Distance) * (double)config.DistanceWeight;
			double num6 = (1.0 - num3 / (double)config.ScreenRadius) * (double)config.ScreenRadiusWeight;
			float num7 = (float)(num5 + num6);
			if (IsSceneItemType(candidateEntity))
			{
				if (num7 >= num2)
				{
					num2 = num7;
					val3 = val4;
				}
			}
			else if (num7 >= num)
			{
				num = num7;
				val2 = val4;
			}
		}
		return val2 ?? val3;
	}

	public string? ValidateSelectedTarget(STargetSelectionConfig config, AActor? targetActor, EntityHandle? targetHandle, ref FVectorDouble outLocation)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		if (targetActor == null || !((UnrealObject)targetActor).IsValid())
		{
			return "TargetActorInvalid";
		}
		if (!LockOnUtils.IsValidLockOnTarget(targetHandle, config.TargetRequiredTags, config.TargetIgnoredTags))
		{
			return "TargetInvalidOrTagChanged";
		}
		if (targetHandle == null || !IsValidEnemyTargetType(targetHandle))
		{
			return "TargetTypeOrCampChanged";
		}
		AActor val = OwnerEntity.GetComponent<BaseActorComponent>()?.Owner;
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return "OwnerActorInvalid";
		}
		Nullable lockOnTargetLocation = LockOnUtils.GetLockOnTargetLocation(targetActor);
		if (!lockOnTargetLocation.HasValue)
		{
			return "TargetLocationInvalid";
		}
		FVectorDouble startLocation = val.D_K2_GetActorLocation();
		FVectorDouble value = lockOnTargetLocation.Value;
		FVectorDouble val2 = (ref startLocation) - (ref value);
		if (val2.Size() > (double)config.Distance)
		{
			return "TargetOutOfDistance";
		}
		if (!ProjectWorldToScreen(lockOnTargetLocation.Value, ScreenPos) || ScreenPos.Size() > (double)config.ScreenRadius)
		{
			return "TargetOutOfScreen";
		}
		if (IsBlocked(val, startLocation, lockOnTargetLocation.Value, targetActor))
		{
			return "TargetBlocked";
		}
		outLocation.X = lockOnTargetLocation.Value.X;
		outLocation.Y = lockOnTargetLocation.Value.Y;
		outLocation.Z = lockOnTargetLocation.Value.Z;
		return null;
	}

	private static bool IsSceneItemType(EntityHandle handle)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		WorldEntity? entity = handle.Entity;
		CreatureDataComponent obj = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
		if (obj == null)
		{
			return false;
		}
		return (int)obj.GetEntityType() == 5;
	}

	private static bool IsValidEnemyTargetType(EntityHandle handle)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		WorldEntity entity = handle.Entity;
		CreatureDataComponent creatureDataComponent = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
		if (entity == null || creatureDataComponent == null)
		{
			return false;
		}
		EEntityType entityType = creatureDataComponent.GetEntityType();
		if ((int)entityType != 2)
		{
			if ((int)entityType == 5)
			{
				SceneItemPropertyComponent component = ((Entity)entity).GetComponent<SceneItemPropertyComponent>();
				if (component != null && component.IsLocked)
				{
					return false;
				}
				if (((Entity)entity).GetComponent<SceneItemHitComponent>() != null)
				{
					BaseInfoComponent? baseInfo = creatureDataComponent.GetBaseInfo();
					if (baseInfo == null)
					{
						return false;
					}
					return (int)baseInfo.Camp == 7;
				}
				return false;
			}
			if ((int)entityType != 8)
			{
				return false;
			}
		}
		BaseCharacterComponent component2 = ((Entity)entity).GetComponent<BaseCharacterComponent>();
		if (component2 != null)
		{
			return !LockOnUtils.CheckFriendCamp((int)component2.Actor.Camp);
		}
		return true;
	}

	public void Clear()
	{
		CandidateEntities.Clear();
		AimedLineTraceElement = null;
	}

	private bool ProjectWorldToScreen(FVectorDouble worldLocation, Vector2D outScreenPosition)
	{
		if (!UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)Global.CharacterController, ref worldLocation, ref ScreenPositionRef, false))
		{
			return false;
		}
		outScreenPosition.Set((double)ScreenPositionRef.X, (double)ScreenPositionRef.Y);
		BattleUiModel instance = BattleUiModel.Instance;
		outScreenPosition.MultiplyEqual((double)instance.ScreenPositionScale).AdditionEqual(instance.ScreenPositionOffset);
		outScreenPosition.Y = 0.0 - outScreenPosition.Y;
		return true;
	}

	private bool IsBlocked(AActor fromWhom, FVectorDouble startLocation, FVectorDouble endLocation, AActor targetActor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		UKuroHitResult val = AimTrace(fromWhom, startLocation, endLocation);
		if (val == null || !val.bBlockingHit)
		{
			return false;
		}
		AActor val2 = val.Actors.Get(0).Get();
		AActor entityActorByChildActor = CreatureModel.Instance.GetEntityActorByChildActor(val2);
		if (targetActor != val2)
		{
			return targetActor != entityActorByChildActor;
		}
		return false;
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
		if (!TraceElementCommon.Instance.LineTrace(AimedLineTraceElement, "TargetSelectionEnemySelector_IsBlock"))
		{
			return null;
		}
		return ((UTraceBaseElement)AimedLineTraceElement).HitResult;
	}
}
