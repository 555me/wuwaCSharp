namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISendClientEventT
{
	public string EventName { get; set; }

	public TClientEventUnion Target { get; set; }

	public ISendClientEventT()
	{
		EventName = null;
		Target = null;
	}
}
