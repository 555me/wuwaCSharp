namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPathDrivenActorMoveBaseT
{
	public EPathDrivenActorMoveType Type { get; set; }

	public IPathDrivenActorMoveBaseT()
	{
		Type = EPathDrivenActorMoveType.Spline;
	}
}
