using System.Collections.Generic;
using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.SceneInteractExplorePlaced;

public class PlacedExploreInteractPointSearchStrategy : SceneInteractSearchStrategy
{
	private readonly SphereTraceBlockChecker BlockChecker = new SphereTraceBlockChecker("PlacedExploreInteractPointSearchStrategy_SelectBest");

	private readonly HashSet<int> HitBoxIdSet = new HashSet<int>();

	private readonly Dictionary<int, bool> EntityConditionCache = new Dictionary<int, bool>();

	private const string PROFILE_KEY = "PlacedExploreInteractPointSearchStrategy_SelectBest";

	public override int Priority => 50;

	public override ISceneInteractPoint? SelectBest(IReadOnlyList<ISceneInteractPoint> points, ISceneInteractSearchParams @params)
	{
		bool enabled = SceneInteractDebugDraw.Enabled;
		bool rangeDrawEnabled = SceneInteractDebugDraw.RangeDrawEnabled;
		HitBoxIdSet.Clear();
		InteractBoxQueryManager.Instance.QueryAll(@params.CurrentRoleLocation, HitBoxIdSet);
		if (HitBoxIdSet.Count == 0)
		{
			if (rangeDrawEnabled)
			{
				foreach (ISceneInteractPoint point in points)
				{
					if (point is PlacedExploreInteractPoint placedExploreInteractPoint)
					{
						SceneInteractDebugDraw.DrawRangeGateBoxes(placedExploreInteractPoint.GetEnableRangeId(), placedExploreInteractPoint.GetDisableRangeId(), placedExploreInteractPoint.GetEntityId());
					}
				}
			}
			return null;
		}
		EntityConditionCache.Clear();
		Vector currentRoleLocation = @params.CurrentRoleLocation;
		double num = -3.402823466E+38;
		PlacedExploreInteractPoint placedExploreInteractPoint2 = null;
		foreach (ISceneInteractPoint point2 in points)
		{
			if (!(point2 is PlacedExploreInteractPoint placedExploreInteractPoint3))
			{
				continue;
			}
			placedExploreInteractPoint3.ClearResolvedSplineLanding();
			if (rangeDrawEnabled)
			{
				SceneInteractDebugDraw.DrawRangeGateBoxes(placedExploreInteractPoint3.GetEnableRangeId(), placedExploreInteractPoint3.GetDisableRangeId(), placedExploreInteractPoint3.GetEntityId());
			}
			if (@params.IsInteractingPoint(placedExploreInteractPoint3) || !HitBoxIdSet.Contains(placedExploreInteractPoint3.GetEnableRangeId()))
			{
				continue;
			}
			if (HitBoxIdSet.Contains(placedExploreInteractPoint3.GetDisableRangeId()))
			{
				if (enabled)
				{
					SceneInteractDebugDraw.DrawInRangePoint(currentRoleLocation, placedExploreInteractPoint3, null, "禁止交互区域", placedExploreInteractPoint3.GetEnableRangeId());
				}
				continue;
			}
			if (!CheckEntityConditionCached(placedExploreInteractPoint3, EntityConditionCache))
			{
				if (enabled)
				{
					SceneInteractDebugDraw.DrawInRangePoint(currentRoleLocation, placedExploreInteractPoint3, null, "实体条件不满足", placedExploreInteractPoint3.GetEnableRangeId());
				}
				continue;
			}
			if (!placedExploreInteractPoint3.CheckPointActorValid())
			{
				if (enabled)
				{
					SceneInteractDebugDraw.DrawInRangePoint(currentRoleLocation, placedExploreInteractPoint3, null, "点位Actor无效", placedExploreInteractPoint3.GetEnableRangeId());
				}
				continue;
			}
			double lockWeight = placedExploreInteractPoint3.GetLockWeight(currentRoleLocation);
			if (enabled)
			{
				SceneInteractDebugDraw.DrawInRangePoint(currentRoleLocation, placedExploreInteractPoint3, lockWeight, null, placedExploreInteractPoint3.GetEnableRangeId());
			}
			if (lockWeight > num)
			{
				num = lockWeight;
				placedExploreInteractPoint2 = placedExploreInteractPoint3;
			}
		}
		if (placedExploreInteractPoint2 == null || num == -3.402823466E+38)
		{
			return null;
		}
		if (!SceneInteractScreenCheckUtils.IsLocationInScreen(placedExploreInteractPoint2.GetLocation()))
		{
			if (enabled)
			{
				SceneInteractDebugDraw.DrawSelectedPoint(currentRoleLocation, placedExploreInteractPoint2, num, "不在屏幕内");
			}
			return null;
		}
		if (CheckInteractStateBlocked(placedExploreInteractPoint2, @params))
		{
			if (enabled)
			{
				SceneInteractDebugDraw.DrawSelectedPoint(currentRoleLocation, placedExploreInteractPoint2, num, "被遮挡");
			}
			return null;
		}
		placedExploreInteractPoint2.TryResolveSplineLanding(@params);
		if (enabled)
		{
			SceneInteractDebugDraw.DrawSelectedPoint(currentRoleLocation, placedExploreInteractPoint2, num, null);
		}
		return placedExploreInteractPoint2;
	}

	public override void Dispose()
	{
		BlockChecker.Dispose();
	}

	private bool CheckEntityConditionCached(PlacedExploreInteractPoint point, Dictionary<int, bool> cache)
	{
		WorldEntity entity = point.GetEntityHandle().Entity;
		if (entity == null)
		{
			return false;
		}
		if (cache.TryGetValue(((ObjectBase)entity).Id, out var value))
		{
			return value;
		}
		bool flag = point.CheckPointExploreSkillInteractEntityCondition();
		cache.Add(((ObjectBase)entity).Id, flag);
		return flag;
	}

	public override bool CheckInteractStateBlocked(ISceneInteractPoint point, ISceneInteractSearchParams searchParams)
	{
		PlacedExploreInteractPoint placedPoint = point as PlacedExploreInteractPoint;
		if (placedPoint == null)
		{
			return false;
		}
		Vector raycastDestLocation = placedPoint.GetRaycastDestLocation();
		if (raycastDestLocation == null)
		{
			return false;
		}
		return BlockChecker.IsBlocked(raycastDestLocation, searchParams, placedPoint.UseTwoPhaseBlockCheck(), (bool checkResult, UTraceBaseElement element) => FilterTraceResult(placedPoint, checkResult, element), SceneInteractDebugDraw.Enabled, placedPoint.GetOwnerActor());
	}

	private bool FilterTraceResult(PlacedExploreInteractPoint point, bool checkResult, UTraceBaseElement element)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (!checkResult)
		{
			return false;
		}
		UKuroHitResult hitResult = element.HitResult;
		TArray<TWeakObjectPtr<AActor>> val = ((hitResult != null) ? hitResult.Actors : null);
		if (val == null)
		{
			return false;
		}
		AActor ownerActor = point.GetOwnerActor();
		for (int i = 0; i < val.Num(); i++)
		{
			AActor val2 = val.Get(i).Get();
			if (val2 != null && val2 != ownerActor)
			{
				return true;
			}
		}
		return false;
	}
}
