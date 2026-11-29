namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayerNewSplineMoveTargetT
{
	public ENewSplineMoveTargetType Type { get; set; }

	public IPlayerNewSplineMoveTargetT()
	{
		Type = ENewSplineMoveTargetType.Player;
	}
}
