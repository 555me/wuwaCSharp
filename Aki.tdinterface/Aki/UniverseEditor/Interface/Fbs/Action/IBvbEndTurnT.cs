namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBvbEndTurnT
{
	public EBvbPlayerOperationType Type { get; set; }

	public IBvbEndTurnT()
	{
		Type = EBvbPlayerOperationType.BvbDeploy;
	}
}
