namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayMapMusicT
{
	public EAkEventMap Type { get; set; }

	public IPlayMapMusicT()
	{
		Type = EAkEventMap.PlayMapMusic;
	}
}
