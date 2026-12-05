namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISplineMoveTargetTypeT
{
	public ESplineMoveTargetType Type { get; set; }

	public ISplineMoveTargetTypeT()
	{
		Type = ESplineMoveTargetType.Entity;
	}
}
