namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPostAkEventMapT
{
	public EPostAkEvent Type { get; set; }

	public IPlayMapMusicT MapEventType { get; set; }

	public string AkEvent { get; set; }

	public IPostAkEventMapT()
	{
		Type = EPostAkEvent.Global;
		MapEventType = null;
		AkEvent = null;
	}
}
