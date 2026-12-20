using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPostAkEventMusicSubtitle : IPostAkEventType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPostAkEventMusicSubtitle Instance;

	private IMusicSubtitleFadeInOutEffect? _SubtitleFadeEffectCache;

	private bool _SubtitleFadeEffectInited;

	public override EPostAkEvent Type => (EPostAkEvent)Instance.Type;

	public virtual string MusicSubtitleGroupTag => Instance.MusicSubtitleGroupTag;

	public virtual string AkEvent => Instance.AkEvent;

	public virtual bool? IsLoop
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsLoop;
		}
	}

	public virtual bool? IsEndAkEvent
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsEndAkEvent;
		}
	}

	public virtual IMusicSubtitleFadeInOutEffect? SubtitleFadeEffect
	{
		get
		{
			if (_SubtitleFadeEffectInited)
			{
				return _SubtitleFadeEffectCache;
			}
			_SubtitleFadeEffectInited = true;
			_SubtitleFadeEffectCache = IMusicSubtitleFadeInOutEffect.Create(Instance.SubtitleFadeEffect);
			return _SubtitleFadeEffectCache;
		}
	}

	public static IPostAkEventMusicSubtitle Create(Aki.UniverseEditor.Interface.Fbs.Action.IPostAkEventMusicSubtitle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPostAkEventMusicSubtitle
		{
			Instance = instance.Value
		};
	}
}
