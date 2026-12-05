namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISelfEntityT
{
	public ETargetEntityType Type { get; set; }

	public ISelfEntityT()
	{
		Type = ETargetEntityType.Target;
	}
}
