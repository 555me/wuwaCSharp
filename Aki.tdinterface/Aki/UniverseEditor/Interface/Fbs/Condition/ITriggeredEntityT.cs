namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ITriggeredEntityT
{
	public ETargetEntityType Type { get; set; }

	public ITriggeredEntityT()
	{
		Type = ETargetEntityType.Target;
	}
}
