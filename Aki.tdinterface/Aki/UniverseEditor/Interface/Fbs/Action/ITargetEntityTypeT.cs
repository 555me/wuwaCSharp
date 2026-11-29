namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITargetEntityTypeT
{
	public ETargetEntityType Type { get; set; }

	public ITargetEntityTypeT()
	{
		Type = ETargetEntityType.Target;
	}
}
