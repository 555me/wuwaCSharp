using System;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class LockOnUtils : IStaticVariableResetter
{
	private const string SCENE_ITEM_ACTOR_KEY = "Center";

	private const string PROFILE_KEY = "LockOnUtils_TraceDetectBlock";

	private static int _lockOnIgnoreBlockTag;

	private static UTraceLineElement? _lineTrace;

	static LockOnUtils()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_lockOnIgnoreBlockTag = GameplayTagDefine.EGameplayTagId["角色.Common.索敌无视遮挡"];
	}

	public static void ResetStaticDefaultValue()
	{
		_lockOnIgnoreBlockTag = 0;
		_lineTrace = null;
	}

	public static bool CheckFriendCamp(int camp)
	{
		if (camp != 0 && camp != 2)
		{
			return camp == 4;
		}
		return true;
	}

	public static UTraceLineElement GetLockOnLineTrace(UObject? worldContextObject, bool showLine = false)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (_lineTrace == null)
		{
			_lineTrace = UE.NewObject<UTraceLineElement>((UnrealUObject)null, (string)null, (EObjectFlags)0);
			((UTraceBaseElement)_lineTrace).bIsSingle = true;
			((UTraceBaseElement)_lineTrace).bIgnoreSelf = true;
			((UTraceBaseElement)_lineTrace).SetTraceTypeQuery(KuroTraceTypeQuery.IkGround);
		}
		((UTraceBaseElement)_lineTrace).WorldContextObject = worldContextObject;
		if (showLine)
		{
			((UTraceBaseElement)_lineTrace).DrawTime = 5f;
			((UTraceBaseElement)_lineTrace).SetDrawDebugTrace((EDrawDebugTrace)2);
			TraceElementCommon.Instance.SetTraceColor((UTraceBaseElement)(object)_lineTrace, ColorUtils.LinearGreen);
			TraceElementCommon.Instance.SetTraceHitColor((UTraceBaseElement)(object)_lineTrace, ColorUtils.LinearRed);
		}
		else
		{
			((UTraceBaseElement)_lineTrace).SetDrawDebugTrace((EDrawDebugTrace)0);
		}
		return _lineTrace;
	}

	public static bool TraceDetectBlock(UObject? worldContextObject, FVector from, FVector to, AActor? targetActor, bool showLine = false, BaseTagComponent? tagComp = null)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (tagComp != null && tagComp.HasTag(_lockOnIgnoreBlockTag))
		{
			return false;
		}
		UTraceLineElement lockOnLineTrace = GetLockOnLineTrace(worldContextObject, showLine);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)lockOnLineTrace, (IVector)(object)from);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)lockOnLineTrace, (IVector)(object)to);
		if (!TraceElementCommon.Instance.LineTrace(lockOnLineTrace, "LockOnUtils_TraceDetectBlock") || !((UTraceBaseElement)lockOnLineTrace).HitResult.bBlockingHit)
		{
			return false;
		}
		AActor val = ((UTraceBaseElement)lockOnLineTrace).HitResult.Actors.Get(0).Get();
		AActor entityActorByChildActor = CreatureModel.Instance.GetEntityActorByChildActor(val);
		if (val != targetActor)
		{
			return entityActorByChildActor != targetActor;
		}
		return false;
	}

	public static bool IsValidLockOnTarget(EntityHandle? handle, FGameplayTagContainer? lockOnGameplayTags = null, FGameplayTagContainer? ignoreLockOnGameplayTagContainer = null, bool forceCheckTag = false)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		if (handle == null || !handle.Valid || handle == null || !handle.IsInit)
		{
			return false;
		}
		WorldEntity? entity = handle.Entity;
		if (entity == null || !((Entity)entity).Active)
		{
			return false;
		}
		CreatureDataComponent component = ((Entity)handle.Entity).GetComponent<CreatureDataComponent>();
		if (component != null && component.GetRemoveState())
		{
			return false;
		}
		if (component == null || !component.GetVisible())
		{
			return false;
		}
		BaseTagComponent component2 = ((Entity)handle.Entity).GetComponent<BaseTagComponent>();
		if ((component2 == null) & forceCheckTag)
		{
			return false;
		}
		if (component2 != null)
		{
			int num = (((UnrealScriptStructProxy)(object)ignoreLockOnGameplayTagContainer != (UnrealScriptStructProxy)null) ? ignoreLockOnGameplayTagContainer.GameplayTags.Num() : 0);
			if (num > 0)
			{
				for (int i = 0; i < num; i++)
				{
					FGameplayTag val = ignoreLockOnGameplayTagContainer.GameplayTags.Get(i);
					if (component2.HasTag(GameplayTagExtensions.TagId(val)))
					{
						return false;
					}
				}
			}
			else
			{
				_003C_003Ey__InlineArray2<int> buffer = default;
				buffer[0] = GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"];
				buffer[1] = GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.隐身.不可锁定"];
				if (component2.HasAnyTag((ReadOnlySpan<int>)buffer))
				{
					return false;
				}
			}
			int num2 = (((UnrealScriptStructProxy)(object)lockOnGameplayTags != (UnrealScriptStructProxy)null) ? lockOnGameplayTags.GameplayTags.Num() : 0);
			if (num2 > 0)
			{
				bool result = false;
				for (int j = 0; j < num2; j++)
				{
					FGameplayTag val2 = lockOnGameplayTags.GameplayTags.Get(j);
					if (component2.HasTag(GameplayTagExtensions.TagId(val2)))
					{
						result = true;
						break;
					}
				}
				return result;
			}
		}
		return true;
	}

	public static Nullable GetLockOnTargetLocation(AActor? target)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		Nullable result = null;
		if (target == null || !((UnrealObject)target).IsValid())
		{
			return result;
		}
		EntityHandle entityByActor = ActorUtils.GetEntityByActor(target, showLog: false);
		if (entityByActor != null)
		{
			WorldEntity? entity = entityByActor.Entity;
			SceneItemActorComponent sceneItemActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<SceneItemActorComponent>() : null);
			if (sceneItemActorComponent != null && sceneItemActorComponent.GetInteractionMainActor() is SceneInteractionActor sceneInteractionActor)
			{
				AActor actorByKey = sceneInteractionActor.GetActorByKey("Center");
				if (actorByKey != null)
				{
					result = actorByKey.D_K2_GetActorLocation();
				}
			}
			FVectorDouble valueOrDefault = result.GetValueOrDefault();
			if (!result.HasValue)
			{
				valueOrDefault = ((Entity)entityByActor.Entity).GetComponent<BaseActorComponent>().ActorLocation;
				result = valueOrDefault;
			}
		}
		else
		{
			result = target.D_K2_GetActorLocation();
		}
		return result;
	}
}
