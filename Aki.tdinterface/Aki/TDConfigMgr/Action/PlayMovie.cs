using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class PlayMovie : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.PlayMovie? FbInstance;

	protected PlayMovie_SetValue? PocoInterface;

	private IMovieBackgroundFadeData _BackgroundFadeCache;

	private bool _BackgroundFadeInited;

	private IMp4UiReplaceMaterial _ProgramSpecialConfigCache;

	private bool _ProgramSpecialConfigInited;

	private List<IMp4FrameEvent>? _Mp4FrameEventsCache;

	private bool _Mp4FrameEventsInited;

	private SetBlendAnim _Mp4BlendAnimCache;

	private bool _Mp4BlendAnimInited;

	public virtual string VideoName
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.VideoName;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.VideoName;
		}
		set
		{
			GetOrCreatePoco().VideoName = value;
		}
	}

	public virtual IMovieBackgroundFadeData? BackgroundFade
	{
		get
		{
			if (_BackgroundFadeInited)
			{
				return _BackgroundFadeCache;
			}
			_BackgroundFadeInited = true;
			if (FbInstance != null)
			{
				_BackgroundFadeCache = IMovieBackgroundFadeData.Create(FbInstance.BackgroundFade);
			}
			else
			{
				_BackgroundFadeCache = PocoInterface?.BackgroundFade;
			}
			return _BackgroundFadeCache;
		}
		set
		{
			GetOrCreatePoco().BackgroundFade = value;
			_BackgroundFadeInited = false;
		}
	}

	public virtual IMp4UiReplaceMaterial? ProgramSpecialConfig
	{
		get
		{
			if (_ProgramSpecialConfigInited)
			{
				return _ProgramSpecialConfigCache;
			}
			_ProgramSpecialConfigInited = true;
			if (FbInstance != null)
			{
				_ProgramSpecialConfigCache = IMp4UiReplaceMaterial.Create(FbInstance.ProgramSpecialConfig);
			}
			else
			{
				_ProgramSpecialConfigCache = PocoInterface?.ProgramSpecialConfig;
			}
			return _ProgramSpecialConfigCache;
		}
		set
		{
			GetOrCreatePoco().ProgramSpecialConfig = value;
			_ProgramSpecialConfigInited = false;
		}
	}

	public virtual float? Mp4FadeOutTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Mp4FadeOutTime;
			}
			return PocoInterface?.Mp4FadeOutTime;
		}
		set
		{
			GetOrCreatePoco().Mp4FadeOutTime = value;
		}
	}

	public virtual float? Mp4FadeInTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Mp4FadeInTime;
			}
			return PocoInterface?.Mp4FadeInTime;
		}
		set
		{
			GetOrCreatePoco().Mp4FadeInTime = value;
		}
	}

	public virtual float? BlackBorderFadeOutTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BlackBorderFadeOutTime;
			}
			return PocoInterface?.BlackBorderFadeOutTime;
		}
		set
		{
			GetOrCreatePoco().BlackBorderFadeOutTime = value;
		}
	}

	public virtual List<IMp4FrameEvent>? Mp4FrameEvents
	{
		get
		{
			if (_Mp4FrameEventsInited)
			{
				return _Mp4FrameEventsCache;
			}
			_Mp4FrameEventsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IMp4FrameEvent> mp4FrameEvents = FbInstance.Mp4FrameEvents;
				if (mp4FrameEvents != null)
				{
					_Mp4FrameEventsCache = new List<IMp4FrameEvent>(mp4FrameEvents.Count);
					for (int i = 0; i < mp4FrameEvents.Count; i++)
					{
						_Mp4FrameEventsCache.Add(IMp4FrameEvent.Create(mp4FrameEvents[i]));
					}
				}
			}
			else
			{
				_Mp4FrameEventsCache = PocoInterface?.Mp4FrameEvents;
			}
			return _Mp4FrameEventsCache;
		}
		set
		{
			GetOrCreatePoco().Mp4FrameEvents = value;
			_Mp4FrameEventsInited = false;
		}
	}

	public virtual SetBlendAnim? Mp4BlendAnim
	{
		get
		{
			if (_Mp4BlendAnimInited)
			{
				return _Mp4BlendAnimCache;
			}
			_Mp4BlendAnimInited = true;
			if (FbInstance != null)
			{
				_Mp4BlendAnimCache = SetBlendAnim.Create(FbInstance.Mp4BlendAnim);
			}
			else
			{
				_Mp4BlendAnimCache = PocoInterface?.Mp4BlendAnim;
			}
			return _Mp4BlendAnimCache;
		}
		set
		{
			GetOrCreatePoco().Mp4BlendAnim = value;
			_Mp4BlendAnimInited = false;
		}
	}

	private PlayMovie_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("PlayMovie 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new PlayMovie_SetValue());
	}

	public static PlayMovie Create(Aki.TDConfigMgr.Action.Fb.PlayMovie? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new PlayMovie
		{
			FbInstance = instance
		};
	}

	public static PlayMovie CreateFromSetValue(PlayMovie_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new PlayMovie
		{
			PocoInterface = value
		};
	}

	public PlayMovie_SetValue ToSetValue()
	{
		return new PlayMovie_SetValue
		{
			VideoName = VideoName,
			BackgroundFade = BackgroundFade,
			ProgramSpecialConfig = ProgramSpecialConfig,
			Mp4FadeOutTime = Mp4FadeOutTime,
			Mp4FadeInTime = Mp4FadeInTime,
			BlackBorderFadeOutTime = BlackBorderFadeOutTime,
			Mp4FrameEvents = Mp4FrameEvents,
			Mp4BlendAnim = Mp4BlendAnim
		};
	}
}
