namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ITargetEntityTypeT
{
	public ETargetEntityType Type { get; set; }

	public ITargetEntityTypeT()
	{
		Type = ETargetEntityType.Target;
	}
}
