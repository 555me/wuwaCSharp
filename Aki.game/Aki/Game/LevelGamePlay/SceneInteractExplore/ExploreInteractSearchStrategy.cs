using System.Collections.Generic;
using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;

namespace Aki.Game.LevelGamePlay.SceneInteractExplore;

public class ExploreInteractSearchStrategy : SceneInteractSearchStrategy
{
	private const string PROFILE_KEY = "ExploreInteractSearchStrategy_SelectBest";

	private readonly int SearchPriority;

	private readonly SphereTraceBlockChecker BlockChecker = new SphereTraceBlockChecker("ExploreInteractSearchStrategy_SelectBest");

	public override int Priority => SearchPriority;

	public ExploreInteractSearchStrategy(int priority = 50)
	{
		SearchPriority = priority;
	}

	public override ISceneInteractPoint? SelectBest(IReadOnlyList<ISceneInteractPoint> points, ISceneInteractSearchParams @params)
	{
		Vector currentRoleLocation = @params.CurrentRoleLocation;
		bool enabled = SceneInteractDebugDraw.Enabled;
		bool rangeDrawEnabled = SceneInteractDebugDraw.RangeDrawEnabled;
		double num = -3.402823466E+38;
		ExploreInteractPoint exploreInteractPoint = null;
		IEntitySceneInteractPointConditionParam conditionParam = new IEntitySceneInteractPointConditionParam
		{
			CurrentRoleEntityHandle = @params.CurrentRoleEntityHandle,
			PlayerLocation = currentRoleLocation
		};
		foreach (ISceneInteractPoint point in points)
		{
			if (!(point is ExploreInteractPoint exploreInteractPoint2))
			{
				continue;
			}
			exploreInteractPoint2.ClearResolvedSplineLanding();
			if (rangeDrawEnabled)
			{
				SceneInteractDebugDraw.DrawEntityTriggerRange(exploreInteractPoint2.GetEntityHandle());
			}
			if (!@params.IsInteractingPoint(point) && exploreInteractPoint2.CheckPointCondition(conditionParam))
			{
				double lockWeight = exploreInteractPoint2.GetLockWeight(currentRoleLocation);
				if (enabled && exploreInteractPoint2.UseTwoPhaseBlockCheck())
				{
					SceneInteractDebugDraw.DrawInRangePoint(currentRoleLocation, exploreInteractPoint2, lockWeight, null);
				}
				if (lockWeight > num)
				{
					num = lockWeight;
					exploreInteractPoint = exploreInteractPoint2;
				}
			}
		}
		if (exploreInteractPoint == null || num == -3.402823466E+38)
		{
			return null;
		}
		if (!SceneInteractScreenCheckUtils.IsLocationInScreen(exploreInteractPoint.GetLocation()))
		{
			if (enabled && exploreInteractPoint.UseTwoPhaseBlockCheck())
			{
				SceneInteractDebugDraw.DrawSelectedPoint(currentRoleLocation, exploreInteractPoint, num, "不在屏幕内");
			}
			return null;
		}
		if (CheckInteractStateBlocked(exploreInteractPoint, @params))
		{
			if (enabled && exploreInteractPoint.UseTwoPhaseBlockCheck())
			{
				SceneInteractDebugDraw.DrawSelectedPoint(currentRoleLocation, exploreInteractPoint, num, "被遮挡");
			}
			return null;
		}
		exploreInteractPoint.TryResolveSplineLanding(@params);
		if (enabled && exploreInteractPoint.UseTwoPhaseBlockCheck())
		{
			SceneInteractDebugDraw.DrawSelectedPoint(currentRoleLocation, exploreInteractPoint, num, null);
		}
		return exploreInteractPoint;
	}

	public override void Dispose()
	{
		BlockChecker.Dispose();
	}

	public override bool CheckInteractStateBlocked(ISceneInteractPoint point, ISceneInteractSearchParams searchParams)
	{
		if (!(point is ExploreInteractPoint exploreInteractPoint))
		{
			return false;
		}
		Vector raycastDestLocation = exploreInteractPoint.GetRaycastDestLocation();
		if (raycastDestLocation == null)
		{
			return false;
		}
		bool flag = exploreInteractPoint.UseTwoPhaseBlockCheck();
		return BlockChecker.IsBlocked(raycastDestLocation, searchParams, flag, exploreInteractPoint.FilterTraceResult, flag && SceneInteractDebugDraw.Enabled);
	}
}
