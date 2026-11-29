namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDarkTideExecutePoisonCircleT
{
	public EPoisonCircleOperationType OperationType { get; set; }

	public IDarkTideExecutePoisonCircleT()
	{
		OperationType = EPoisonCircleOperationType.Start;
	}
}
