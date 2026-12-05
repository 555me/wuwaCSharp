namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPatrolPositionRefreshAtNearestSplinePointToPlayerT
{
	public EPatrolPositionRefreshType Type { get; set; }

	public IPatrolPositionRefreshAtNearestSplinePointToPlayerT()
	{
		Type = EPatrolPositionRefreshType.NearestSplinePointToPlayer;
	}
}
