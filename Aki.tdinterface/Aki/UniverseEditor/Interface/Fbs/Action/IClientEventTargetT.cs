namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientEventTargetT
{
	public EClientEventTarget Type { get; set; }

	public IClientEventTargetT()
	{
		Type = EClientEventTarget.Self;
	}
}
