namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAkEventTypeConfigT
{
	public EAkEventType Type { get; set; }

	public IAkEventTypeConfigT()
	{
		Type = EAkEventType.Point;
	}
}
