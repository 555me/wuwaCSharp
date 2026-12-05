namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IPlayerEntityT
{
	public ETargetEntityType Type { get; set; }

	public IPlayerEntityT()
	{
		Type = ETargetEntityType.Target;
	}
}
