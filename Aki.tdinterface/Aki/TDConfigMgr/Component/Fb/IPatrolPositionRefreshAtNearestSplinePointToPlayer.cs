using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPatrolPositionRefreshAtNearestSplinePointToPlayer : IPatrolPositionRefresh
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPatrolPositionRefreshAtNearestSplinePointToPlayer Instance;

	public override EPatrolPositionRefreshType Type => (EPatrolPositionRefreshType)Instance.Type;

	public static IPatrolPositionRefreshAtNearestSplinePointToPlayer Create(Aki.UniverseEditor.Interface.Fbs.Component.IPatrolPositionRefreshAtNearestSplinePointToPlayer? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPatrolPositionRefreshAtNearestSplinePointToPlayer
		{
			Instance = instance.Value
		};
	}
}
