namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPatrolPositionRefreshT
{
	public EPatrolPositionRefreshType Type { get; set; }

	public IPatrolPositionRefreshT()
	{
		Type = EPatrolPositionRefreshType.NearestSplinePointToPlayer;
	}
}
