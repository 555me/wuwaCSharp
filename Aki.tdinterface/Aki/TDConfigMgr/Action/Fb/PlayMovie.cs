using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class PlayMovie : ActionParams
{
	private IPlayMovie Instance;

	private IMovieBackgroundFadeData? _BackgroundFadeCache;

	private bool _BackgroundFadeInited;

	private Aki.TDConfigMgr.Action.IProgramSpecialConfigBase _ProgramSpecialConfigCache;

	private bool _ProgramSpecialConfigInited;

	private List<Aki.TDConfigMgr.Action.IProgramSpecialConfigBase>? _ProgramSpecialConfigsCache;

	private bool _ProgramSpecialConfigsInited;

	private List<IMp4FrameEvent>? _Mp4FrameEventsCache;

	private bool _Mp4FrameEventsInited;

	private SetBlendAnim? _Mp4BlendAnimCache;

	private bool _Mp4BlendAnimInited;

	private IPlayMovieEndFadeInScreen? _EndFadeInScreenCache;

	private bool _EndFadeInScreenInited;

	public virtual string VideoName => Instance.VideoName;

	public virtual IMovieBackgroundFadeData? BackgroundFade
	{
		get
		{
			if (_BackgroundFadeInited)
			{
				return _BackgroundFadeCache;
			}
			_BackgroundFadeInited = true;
			_BackgroundFadeCache = IMovieBackgroundFadeData.Create(Instance.BackgroundFade);
			return _BackgroundFadeCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.IProgramSpecialConfigBase ProgramSpecialConfig
	{
		get
		{
			if (_ProgramSpecialConfigInited)
			{
				return _ProgramSpecialConfigCache;
			}
			_ProgramSpecialConfigInited = true;
			_ProgramSpecialConfigCache = ActionReadHelper.ReadPlayMovie_ProgramSpecialConfig(Instance);
			return _ProgramSpecialConfigCache;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.IProgramSpecialConfigBase>? ProgramSpecialConfigs
	{
		get
		{
			if (_ProgramSpecialConfigsInited)
			{
				return _ProgramSpecialConfigsCache;
			}
			_ProgramSpecialConfigsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			_ProgramSpecialConfigsCache = ActionReadHelper.ReadPlayMovie_ProgramSpecialConfigs(Instance);
			return _ProgramSpecialConfigsCache;
		}
	}

	public virtual float? Mp4FadeOutTime
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.Mp4FadeOutTime;
		}
	}

	public virtual float? Mp4FadeInTime
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.Mp4FadeInTime;
		}
	}

	public virtual float? BlackBorderFadeOutTime
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.BlackBorderFadeOutTime;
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
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			int mp4FrameEventsLength = Instance.Mp4FrameEventsLength;
			_Mp4FrameEventsCache = new List<IMp4FrameEvent>(mp4FrameEventsLength);
			for (int i = 0; i < mp4FrameEventsLength; i++)
			{
				_Mp4FrameEventsCache.Add(IMp4FrameEvent.Create(Instance.Mp4FrameEvents(i)));
			}
			return _Mp4FrameEventsCache;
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
			_Mp4BlendAnimCache = SetBlendAnim.Create(Instance.Mp4BlendAnim);
			return _Mp4BlendAnimCache;
		}
	}

	public virtual IPlayMovieEndFadeInScreen? EndFadeInScreen
	{
		get
		{
			if (_EndFadeInScreenInited)
			{
				return _EndFadeInScreenCache;
			}
			_EndFadeInScreenInited = true;
			_EndFadeInScreenCache = IPlayMovieEndFadeInScreen.Create(Instance.EndFadeInScreen);
			return _EndFadeInScreenCache;
		}
	}

	public static PlayMovie Create(IPlayMovie? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new PlayMovie
		{
			Instance = instance.Value
		};
	}
}
