namespace Aki.TDConfigMgr.Action;

public class IPostAkEventMusicSubtitle_SetValue
{
	public EPostAkEvent Type;

	public string MusicSubtitleGroupTag;

	public string AkEvent;

	public bool? IsLoop;

	public bool? IsEndAkEvent;

	public IMusicSubtitleFadeInOutEffect? SubtitleFadeEffect;
}
