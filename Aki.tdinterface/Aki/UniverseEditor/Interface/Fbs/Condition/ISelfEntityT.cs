namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ISelfEntityT
{
	public ETargetEntityType Type { get; set; }

	public ISelfEntityT()
	{
		Type = ETargetEntityType.Target;
	}
}
