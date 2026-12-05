namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientUiEventT
{
	public EClientEventTarget Type { get; set; }

	public TClientEventUiUnion Ui { get; set; }

	public IClientUiEventT()
	{
		Type = EClientEventTarget.Self;
		Ui = null;
	}
}
