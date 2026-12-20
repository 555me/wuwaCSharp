using System;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.SceneInteractHook.FixedHook;

public class FixedHookSearchStrategy(EHookInteractorForm requiredForm) : SceneInteractHookSearchStrategyBase, IStaticVariableResetter
{
	private const string PROFILE_KEY = "FixedHookSearchStrategy_SelectBest";

	[StaticVariableRuleIgnore]
	public static bool TraceDebug;

	private readonly SphereTraceBlockChecker BlockChecker = new SphereTraceBlockChecker("FixedHookSearchStrategy_SelectBest");

	protected override ESceneInteractHookDiagnosticType DiagnosticType => ESceneInteractHookDiagnosticType.FixedHook;

	static FixedHookSearchStrategy()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public new static void CreateStaticDefaultValue()
	{
		TraceDebug = false;
	}

	public new static void ResetStaticDefaultValue()
	{
		TraceDebug = false;
	}

	protected override bool CanSearch(ISceneInteractSearchParams searchParams)
	{
		WorldEntity worldEntity = searchParams.CurrentRoleEntityHandle?.Entity;
		if (worldEntity == null)
		{
			return false;
		}
		bool flag = ((Entity)worldEntity).GetComponent<CreatureDataComponent>()?.IsMecha() ?? false;
		if (!((requiredForm == EHookInteractorForm.Mecha) ? flag : (!flag)))
		{
			return false;
		}
		if (requiredForm == EHookInteractorForm.Mecha && MechaHookDetectRestriction.Instance.IsMechaFixedHookStrategyDisabled())
		{
			return false;
		}
		return !(((Entity)worldEntity).GetComponent<BaseTagComponent>()?.HasTag(GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.驾驶载具"]) ?? false);
	}

	public override void Dispose()
	{
		BlockChecker.Dispose();
	}

	public bool IsTraceClear(FixedHookPoint point, EntityHandle currentRole, Vector currentRoleLocation)
	{
		return IsTraceClearCore(point, currentRole, currentRoleLocation);
	}

	protected override bool TryMatch(ISceneInteractPoint point, out ISceneInteractHookSelectable? hook)
	{
		if (point is FixedHookPoint fixedHookPoint)
		{
			hook = fixedHookPoint;
			return true;
		}
		hook = null;
		return false;
	}

	protected override bool IsBlocked(ISceneInteractHookSelectable point, Vector? location, ISceneInteractSearchParams searchParams)
	{
		if (location == null)
		{
			return true;
		}
		AActor owner = point.GetOwnerActor();
		return BlockChecker.IsBlocked(location, searchParams, useAscendSegment: false, (bool checkResult, UTraceBaseElement element) => IsBlockedByOtherActor(checkResult, element, point, owner), TraceDebug, owner);
	}

	private static bool IsBlockedByOtherActor(bool checkResult, UTraceBaseElement element, ISceneInteractHookSelectable point, AActor? targetOwner)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		if (checkResult)
		{
			UKuroHitResult hitResult = element.HitResult;
			if (((hitResult != null) ? hitResult.Actors : null) != null)
			{
				TArray<TWeakObjectPtr<AActor>> actors = element.HitResult.Actors;
				for (int i = 0; i < actors.Num(); i++)
				{
					AActor val = actors.Get(i).Get();
					if (val == null || IsInTargetAttachmentHierarchy(val, targetOwner))
					{
						continue;
					}
					GrapplingHookPointComponent? compatibilityBackend = point.GetCompatibilityBackend();
					if (compatibilityBackend == null || !compatibilityBackend.IsIgnorePlayerCollision)
					{
						return true;
					}
					UPrimitiveComponent val2 = element.HitResult.Components.Get(i).Get();
					Nullable val3 = ((val2 != null) ? new Nullable(val2.GetCollisionObjectType()) : ((Nullable)null));
					Nullable val4 = val3;
					TEnumAsByte<ECollisionChannel> val5 = TEnumAsByte<ECollisionChannel>.op_Implicit(KuroCollisionChannel.Pawn);
					if (!val4.HasValue || !(val4.GetValueOrDefault() == val5))
					{
						val4 = val3;
						val5 = TEnumAsByte<ECollisionChannel>.op_Implicit(KuroCollisionChannel.PawnPlayer);
						if (!val4.HasValue || !(val4.GetValueOrDefault() == val5))
						{
							return true;
						}
					}
				}
				return false;
			}
		}
		return false;
	}

	private static bool IsInTargetAttachmentHierarchy(AActor actor, AActor? targetOwner)
	{
		if (targetOwner == null)
		{
			return false;
		}
		AActor val = actor;
		int num = 0;
		while (val != null && num < 10)
		{
			if (val == targetOwner)
			{
				return true;
			}
			val = val.GetAttachParentActor();
			num++;
		}
		val = targetOwner;
		int num2 = 0;
		while (val != null && num2 < 10)
		{
			if (val == actor)
			{
				return true;
			}
			val = val.GetAttachParentActor();
			num2++;
		}
		return false;
	}
}
