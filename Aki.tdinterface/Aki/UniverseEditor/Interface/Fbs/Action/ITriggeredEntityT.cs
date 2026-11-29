namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITriggeredEntityT
{
	public ETargetEntityType Type { get; set; }

	public ITriggeredEntityT()
	{
		Type = ETargetEntityType.Target;
	}
}
