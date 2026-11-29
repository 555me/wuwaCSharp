namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INewSplineStopTargetT
{
	public ENewSplineMoveTargetType Type { get; set; }

	public INewSplineStopTargetT()
	{
		Type = ENewSplineMoveTargetType.Player;
	}
}
