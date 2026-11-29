namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INewSplineMoveTargetT
{
	public ENewSplineMoveTargetType Type { get; set; }

	public INewSplineMoveTargetT()
	{
		Type = ENewSplineMoveTargetType.Player;
	}
}
