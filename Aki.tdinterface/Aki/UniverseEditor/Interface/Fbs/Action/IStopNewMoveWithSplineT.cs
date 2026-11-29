namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IStopNewMoveWithSplineT
{
	public TNewSplineStopTargetUnion StopTarget { get; set; }

	public TStopNewMoveWithSplineTypeUnion StopType { get; set; }

	public IStopNewMoveWithSplineT()
	{
		StopTarget = null;
		StopType = null;
	}
}
