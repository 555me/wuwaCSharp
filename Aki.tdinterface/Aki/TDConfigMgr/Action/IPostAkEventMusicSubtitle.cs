using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPostAkEventMusicSubtitle : IPostAkEventType
{
	protected new Aki.TDConfigMgr.Action.Fb.IPostAkEventMusicSubtitle? FbInstance;

	protected new IPostAkEventMusicSubtitle_SetValue? PocoInterface;

	private IMusicSubtitleFadeInOutEffect _SubtitleFadeEffectCache;

	private bool _SubtitleFadeEffectInited;

	public override EPostAkEvent Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPostAkEvent.Global;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string MusicSubtitleGroupTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MusicSubtitleGroupTag;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.MusicSubtitleGroupTag;
		}
		set
		{
			GetOrCreatePoco().MusicSubtitleGroupTag = value;
		}
	}

	public virtual string AkEvent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AkEvent;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.AkEvent;
		}
		set
		{
			GetOrCreatePoco().AkEvent = value;
		}
	}

	public virtual bool? IsLoop
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsLoop;
			}
			return PocoInterface?.IsLoop;
		}
		set
		{
			GetOrCreatePoco().IsLoop = value;
		}
	}

	public virtual bool? IsEndAkEvent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsEndAkEvent;
			}
			return PocoInterface?.IsEndAkEvent;
		}
		set
		{
			GetOrCreatePoco().IsEndAkEvent = value;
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
			if (FbInstance != null)
			{
				_SubtitleFadeEffectCache = IMusicSubtitleFadeInOutEffect.Create(FbInstance.SubtitleFadeEffect);
			}
			else
			{
				_SubtitleFadeEffectCache = PocoInterface?.SubtitleFadeEffect;
			}
			return _SubtitleFadeEffectCache;
		}
		set
		{
			GetOrCreatePoco().SubtitleFadeEffect = value;
			_SubtitleFadeEffectInited = false;
		}
	}

	private IPostAkEventMusicSubtitle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IPostAkEventMusicSubtitle_SetValue());
	}

	public static IPostAkEventMusicSubtitle Create(Aki.TDConfigMgr.Action.Fb.IPostAkEventMusicSubtitle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPostAkEventMusicSubtitle
		{
			FbInstance = instance
		};
	}

	public static IPostAkEventMusicSubtitle CreateFromSetValue(IPostAkEventMusicSubtitle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPostAkEventMusicSubtitle
		{
			PocoInterface = value
		};
	}

	public new IPostAkEventMusicSubtitle_SetValue ToSetValue()
	{
		return new IPostAkEventMusicSubtitle_SetValue
		{
			Type = Type,
			MusicSubtitleGroupTag = MusicSubtitleGroupTag,
			AkEvent = AkEvent,
			IsLoop = IsLoop,
			IsEndAkEvent = IsEndAkEvent,
			SubtitleFadeEffect = SubtitleFadeEffect
		};
	}
}
