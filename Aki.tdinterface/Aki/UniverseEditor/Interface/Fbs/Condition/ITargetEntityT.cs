namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ITargetEntityT
{
	public ETargetEntityType Type { get; set; }

	public int EntityId { get; set; }

	public ITargetEntityT()
	{
		Type = ETargetEntityType.Target;
		EntityId = 0;
	}
}
