namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPostAkEventMusicSubtitleT
{
	public EPostAkEvent Type { get; set; }

	public string MusicSubtitleGroupTag { get; set; }

	public string AkEvent { get; set; }

	public bool IsLoop { get; set; }

	public bool IsEndAkEvent { get; set; }

	public byte NullMask { get; set; }

	public IPostAkEventMusicSubtitleT()
	{
		Type = EPostAkEvent.Global;
		MusicSubtitleGroupTag = null;
		AkEvent = null;
		IsLoop = false;
		IsEndAkEvent = false;
		NullMask = 0;
	}
}
