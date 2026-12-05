namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBvbPlayerOperationTypeT
{
	public EBvbPlayerOperationType Type { get; set; }

	public IBvbPlayerOperationTypeT()
	{
		Type = EBvbPlayerOperationType.BvbDeploy;
	}
}
