namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISceneNewItemSplineStopTargetT
{
	public ENewSplineMoveTargetType Type { get; set; }

	public int EntityId { get; set; }

	public ISceneNewItemSplineStopTargetT()
	{
		Type = ENewSplineMoveTargetType.Player;
		EntityId = 0;
	}
}
