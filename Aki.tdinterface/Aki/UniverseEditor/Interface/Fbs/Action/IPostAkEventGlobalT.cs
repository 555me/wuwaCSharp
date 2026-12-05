namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPostAkEventGlobalT
{
	public EPostAkEvent Type { get; set; }

	public string AkEvent { get; set; }

	public IPostAkEventGlobalT()
	{
		Type = EPostAkEvent.Global;
		AkEvent = null;
	}
}
