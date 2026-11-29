namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayerNewSplineStopTargetT
{
	public ENewSplineMoveTargetType Type { get; set; }

	public IPlayerNewSplineStopTargetT()
	{
		Type = ENewSplineMoveTargetType.Player;
	}
}
