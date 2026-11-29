namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPetalGrabEventT
{
	public EPetalGrabEventType EventType { get; set; }

	public string State { get; set; }

	public IPetalGrabEventT()
	{
		EventType = EPetalGrabEventType.Grabbed;
		State = null;
	}
}
