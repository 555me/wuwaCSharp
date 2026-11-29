namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IClientEventTargetT
{
	public EClientEventTarget Type { get; set; }

	public IClientEventTargetT()
	{
		Type = EClientEventTarget.Self;
	}
}
