using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.WuwaGo.Model;
using CSharpScript.Game.Module.WuwaGo.Model.GameplayEntity;
using CSharpScript.Game.Module.WuwaGo.Model.Role;
using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo.Movement;

public class WuWaGoActorMoveHelper
{
	[StaticVariableRuleIgnore]
	private static readonly Vector InterpLocation = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector FromWorldPosition = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector ToWorldPosition = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector WorldDelta = Vector.Create();

	public static void SnapMoveTargetsByGridCoordinateDelta(Transform originTransform, Vector fromCoordinate, Vector toCoordinate, IReadOnlyList<IWuWaGoWorldMoveTarget> moveTargets)
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		if (moveTargets.Count == 0)
		{
			return;
		}
		WuWaGoUtil.GetWorldPositionByCoordinate(originTransform, fromCoordinate, FromWorldPosition);
		WuWaGoUtil.GetWorldPositionByCoordinate(originTransform, toCoordinate, ToWorldPosition);
		WorldDelta.Set(ToWorldPosition.X - FromWorldPosition.X, ToWorldPosition.Y - FromWorldPosition.Y, ToWorldPosition.Z - FromWorldPosition.Z);
		if (WorldDelta.IsNearlyZero(9.999999747378752E-05))
		{
			return;
		}
		foreach (IWuWaGoWorldMoveTarget moveTarget in moveTargets)
		{
			if (moveTarget.Unit != null)
			{
				if (moveTarget.Unit.IsActorValid())
				{
					Nullable worldLocation = moveTarget.Unit.GetWorldLocation();
					if (worldLocation.HasValue)
					{
						InterpLocation.Set(worldLocation.Value.X, worldLocation.Value.Y, worldLocation.Value.Z);
						InterpLocation.AdditionEqual(WorldDelta);
						moveTarget.Unit.SetActorWorldLocation(InterpLocation);
					}
				}
			}
			else
			{
				AActor actor = moveTarget.Actor;
				if (actor != null && ((UnrealObject)actor).IsValid())
				{
					Vector interpLocation = InterpLocation;
					FVectorDouble val = actor.D_K2_GetActorLocation();
					interpLocation.DeepCopy(ref val);
					InterpLocation.AdditionEqual(WorldDelta);
					actor.D_K2_SetActorLocation(InterpLocation.ToUeVector(false), false, ref WorldGlobal.SweepHitResult, false);
				}
			}
		}
	}

	public static List<IWuWaGoWorldMoveTarget> BuildGridMoveTargets(WuWaGoGrid grid, WuWaGoGameplayEntityBase? gameplayEntity = null, WuWaGoRole? role = null, IReadOnlyList<IWuWaGoWorldMoveTarget>? extraTargets = null)
	{
		List<IWuWaGoWorldMoveTarget> list = new List<IWuWaGoWorldMoveTarget>();
		HashSet<WuWaGoBaseUnit> seenUnits = new HashSet<WuWaGoBaseUnit>();
		HashSet<AActor> seenActors = new HashSet<AActor>();
		AppendUnitMoveTarget(list, seenUnits, grid);
		AppendActorMoveTarget(list, seenActors, grid.Applique);
		AppendUnitMoveTarget(list, seenUnits, gameplayEntity);
		AppendUnitMoveTarget(list, seenUnits, role);
		if (extraTargets != null)
		{
			foreach (IWuWaGoWorldMoveTarget extraTarget in extraTargets)
			{
				AppendMoveTarget(list, seenUnits, seenActors, extraTarget);
			}
		}
		return list;
	}

	public static List<IWuWaGoWorldMoveTarget> BuildEntityMoveTargets(WuWaGoGameplayEntityBase? gameplayEntity = null)
	{
		List<IWuWaGoWorldMoveTarget> list = new List<IWuWaGoWorldMoveTarget>();
		AppendUnitMoveTarget(list, new HashSet<WuWaGoBaseUnit>(), gameplayEntity);
		return list;
	}

	public static List<IWuWaGoWorldMoveTarget> BuildRoleMoveTargets(WuWaGoRole? role = null)
	{
		List<IWuWaGoWorldMoveTarget> list = new List<IWuWaGoWorldMoveTarget>();
		AppendUnitMoveTarget(list, new HashSet<WuWaGoBaseUnit>(), role);
		return list;
	}

	private static void AppendUnitMoveTarget(List<IWuWaGoWorldMoveTarget> targets, HashSet<WuWaGoBaseUnit> seenUnits, WuWaGoBaseUnit? unit = null)
	{
		if (unit != null && unit.IsActorValid() && seenUnits.Add(unit))
		{
			targets.Add(new WuWaGoWorldMoveTarget
			{
				Unit = unit
			});
		}
	}

	private static void AppendActorMoveTarget(List<IWuWaGoWorldMoveTarget> targets, HashSet<AActor> seenActors, AActor? actor = null)
	{
		if (actor != null && ((UnrealObject)actor).IsValid() && seenActors.Add(actor))
		{
			targets.Add(new WuWaGoWorldMoveTarget
			{
				Actor = actor
			});
		}
	}

	private static void AppendMoveTarget(List<IWuWaGoWorldMoveTarget> targets, HashSet<WuWaGoBaseUnit> seenUnits, HashSet<AActor> seenActors, IWuWaGoWorldMoveTarget target)
	{
		if (target.Unit != null)
		{
			if (target.Unit.IsActorValid() && seenUnits.Add(target.Unit))
			{
				targets.Add(target);
			}
			return;
		}
		AActor? actor = target.Actor;
		if (actor != null && ((UnrealObject)actor).IsValid() && seenActors.Add(target.Actor))
		{
			targets.Add(target);
		}
	}
}
