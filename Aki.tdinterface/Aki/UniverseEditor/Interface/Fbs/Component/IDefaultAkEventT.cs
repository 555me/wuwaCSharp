namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDefaultAkEventT
{
	public EAkEventType Type { get; set; }

	public IDefaultAkEventT()
	{
		Type = EAkEventType.Point;
	}
}
