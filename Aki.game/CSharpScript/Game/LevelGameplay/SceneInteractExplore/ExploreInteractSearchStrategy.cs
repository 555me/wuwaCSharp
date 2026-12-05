using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay.SceneInteract;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SceneInteractExplore;

public class ExploreInteractSearchStrategy : SceneInteractSearchStrategy
{
	private const string PROFILE_KEY = "ExploreInteractSearchStrategy_SelectBest";

	private readonly SphereTraceBlockChecker BlockChecker = new SphereTraceBlockChecker("ExploreInteractSearchStrategy_SelectBest");

	public override int Priority => 50;

	public override ISceneInteractPoint? SelectBest(IReadOnlyList<ISceneInteractPoint> points, ISceneInteractSearchParams @params)
	{
		if (!CheckCurrentRoleGate(@params))
		{
			return null;
		}
		Vector currentRoleLocation = @params.CurrentRoleLocation;
		bool enabled = SceneInteractDebugDraw.Enabled;
		bool rangeDrawEnabled = SceneInteractDebugDraw.RangeDrawEnabled;
		double num = -3.402823466E+38;
		ExploreInteractPoint exploreInteractPoint = null;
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
			if (!@params.IsInteractingPoint(point) && exploreInteractPoint2.CheckEntityCondition())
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
		if (IsBlocked(exploreInteractPoint, @params))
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

	private bool CheckCurrentRoleGate(ISceneInteractSearchParams @params)
	{
		WorldEntity worldEntity = @params.CurrentRoleEntityHandle?.Entity;
		if (worldEntity == null)
		{
			return false;
		}
		BaseTagComponent component = ((Entity)worldEntity).GetComponent<BaseTagComponent>();
		if (component == null)
		{
			return false;
		}
		if (component.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.技能限制.禁止探索幻象技能"]))
		{
			return false;
		}
		if (!component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.地面"]))
		{
			return false;
		}
		return true;
	}

	private bool IsBlocked(ExploreInteractPoint point, ISceneInteractSearchParams @params)
	{
		Vector raycastDestLocation = point.GetRaycastDestLocation();
		if (raycastDestLocation == null)
		{
			return false;
		}
		bool flag = point.UseTwoPhaseBlockCheck();
		return BlockChecker.IsBlocked(raycastDestLocation, @params, flag, (bool checkResult, UTraceBaseElement element) => point.FilterTraceResult(checkResult, element), flag && SceneInteractDebugDraw.Enabled);
	}
}
