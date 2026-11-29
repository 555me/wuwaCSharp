using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SlideRailStart : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SlideRailStart? FbInstance;

	protected SlideRailStart_SetValue? PocoInterface;

	private ISlideRailFollowConfig _SlideRailFollowConfigCache;

	private bool _SlideRailFollowConfigInited;

	private ISlideRailRTPCParams _RTPCParamsCache;

	private bool _RTPCParamsInited;

	public virtual int RailEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RailEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RailEntityId;
		}
		set
		{
			GetOrCreatePoco().RailEntityId = value;
		}
	}

	public virtual string SlidePerformDaPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SlidePerformDaPath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.SlidePerformDaPath;
		}
		set
		{
			GetOrCreatePoco().SlidePerformDaPath = value;
		}
	}

	public virtual ISlideRailFollowConfig? SlideRailFollowConfig
	{
		get
		{
			if (_SlideRailFollowConfigInited)
			{
				return _SlideRailFollowConfigCache;
			}
			_SlideRailFollowConfigInited = true;
			if (FbInstance != null)
			{
				_SlideRailFollowConfigCache = ISlideRailFollowConfig.Create(FbInstance.SlideRailFollowConfig);
			}
			else
			{
				_SlideRailFollowConfigCache = PocoInterface?.SlideRailFollowConfig;
			}
			return _SlideRailFollowConfigCache;
		}
		set
		{
			GetOrCreatePoco().SlideRailFollowConfig = value;
			_SlideRailFollowConfigInited = false;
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
			if (FbInstance != null)
			{
				_RTPCParamsCache = ISlideRailRTPCParams.Create(FbInstance.RTPCParams);
			}
			else
			{
				_RTPCParamsCache = PocoInterface?.RTPCParams;
			}
			return _RTPCParamsCache;
		}
		set
		{
			GetOrCreatePoco().RTPCParams = value;
			_RTPCParamsInited = false;
		}
	}

	private SlideRailStart_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SlideRailStart 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SlideRailStart_SetValue());
	}

	public static SlideRailStart Create(Aki.TDConfigMgr.Action.Fb.SlideRailStart? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SlideRailStart
		{
			FbInstance = instance
		};
	}

	public static SlideRailStart CreateFromSetValue(SlideRailStart_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SlideRailStart
		{
			PocoInterface = value
		};
	}

	public SlideRailStart_SetValue ToSetValue()
	{
		return new SlideRailStart_SetValue
		{
			RailEntityId = RailEntityId,
			SlidePerformDaPath = SlidePerformDaPath,
			SlideRailFollowConfig = SlideRailFollowConfig,
			RTPCParams = RTPCParams
		};
	}
}
