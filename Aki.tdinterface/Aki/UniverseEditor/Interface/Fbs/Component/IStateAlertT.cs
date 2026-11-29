namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IStateAlertT
{
	public string State { get; set; }

	public int Alert { get; set; }

	public IStateAlertT()
	{
		State = null;
		Alert = 0;
	}
}
