using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SlideRailStart : ActionParams
{
	private ISlideRailStart Instance;

	private ISlideRailFollowConfig? _SlideRailFollowConfigCache;

	private bool _SlideRailFollowConfigInited;

	private ISlideRailRTPCParams? _RTPCParamsCache;

	private bool _RTPCParamsInited;

	public virtual int RailEntityId => Instance.RailEntityId;

	public virtual string SlidePerformDaPath => Instance.SlidePerformDaPath;

	public virtual ISlideRailFollowConfig? SlideRailFollowConfig
	{
		get
		{
			if (_SlideRailFollowConfigInited)
			{
				return _SlideRailFollowConfigCache;
			}
			_SlideRailFollowConfigInited = true;
			_SlideRailFollowConfigCache = ISlideRailFollowConfig.Create(Instance.SlideRailFollowConfig);
			return _SlideRailFollowConfigCache;
		}
	}

	public virtual ISlideRailRTPCParams? RTPCParams
	{
		get
		{
			if (_RTPCParamsInited)
			{
				return _RTPCParamsCache;
			}
			_RTPCParamsInited = true;
			_RTPCParamsCache = ISlideRailRTPCParams.Create(Instance.RTPCParams);
			return _RTPCParamsCache;
		}
	}

	public static SlideRailStart Create(ISlideRailStart? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SlideRailStart
		{
			Instance = instance.Value
		};
	}
}
