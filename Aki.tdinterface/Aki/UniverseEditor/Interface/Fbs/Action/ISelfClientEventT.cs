namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISelfClientEventT
{
	public EClientEventTarget Type { get; set; }

	public ISelfClientEventT()
	{
		Type = EClientEventTarget.Self;
	}
}
