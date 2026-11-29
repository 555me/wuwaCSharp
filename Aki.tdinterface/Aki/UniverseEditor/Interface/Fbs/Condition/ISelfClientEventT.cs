namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ISelfClientEventT
{
	public EClientEventTarget Type { get; set; }

	public ISelfClientEventT()
	{
		Type = EClientEventTarget.Self;
	}
}
