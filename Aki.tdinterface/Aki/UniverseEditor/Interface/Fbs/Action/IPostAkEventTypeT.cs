namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPostAkEventTypeT
{
	public EPostAkEvent Type { get; set; }

	public IPostAkEventTypeT()
	{
		Type = EPostAkEvent.Global;
	}
}
