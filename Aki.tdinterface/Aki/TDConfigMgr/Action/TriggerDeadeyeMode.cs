using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class TriggerDeadeyeMode : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.TriggerDeadeyeMode? FbInstance;

	protected TriggerDeadeyeMode_SetValue? PocoInterface;

	private IDeadeyeFollowShooterConfig _FollowShooterConfigCache;

	private bool _FollowShooterConfigInited;

	private IDeadeyeFadeOutConfig _FadeOutConfigCache;

	private bool _FadeOutConfigInited;

	private IDeadeyeEnergyConfig _EnergyConfigCache;

	private bool _EnergyConfigInited;

	private IDeadeyeCameraConfig _DefaultLookAtCache;

	private bool _DefaultLookAtInited;

	private IDeadEyeEffectConfig _EffectConfigCache;

	private bool _EffectConfigInited;

	public virtual IDeadeyeFollowShooterConfig FollowShooterConfig
	{
		get
		{
			if (_FollowShooterConfigInited)
			{
				return _FollowShooterConfigCache;
			}
			_FollowShooterConfigInited = true;
			if (FbInstance != null)
			{
				_FollowShooterConfigCache = IDeadeyeFollowShooterConfig.Create(FbInstance.FollowShooterConfig);
			}
			else
			{
				_FollowShooterConfigCache = PocoInterface?.FollowShooterConfig;
			}
			return _FollowShooterConfigCache;
		}
		set
		{
			GetOrCreatePoco().FollowShooterConfig = value;
			_FollowShooterConfigInited = false;
		}
	}

	public virtual List<int> FocusOnTags
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FocusOnTags;
			}
			return PocoInterface?.FocusOnTags;
		}
		set
		{
			GetOrCreatePoco().FocusOnTags = value;
		}
	}

	public virtual float FocusRadius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FocusRadius;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.FocusRadius;
		}
		set
		{
			GetOrCreatePoco().FocusRadius = value;
		}
	}

	public virtual float? TimeScale
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TimeScale;
			}
			return PocoInterface?.TimeScale;
		}
		set
		{
			GetOrCreatePoco().TimeScale = value;
		}
	}

	public virtual float? TimeScaleTransitionTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TimeScaleTransitionTime;
			}
			return PocoInterface?.TimeScaleTransitionTime;
		}
		set
		{
			GetOrCreatePoco().TimeScaleTransitionTime = value;
		}
	}

	public virtual IDeadeyeFadeOutConfig? FadeOutConfig
	{
		get
		{
			if (_FadeOutConfigInited)
			{
				return _FadeOutConfigCache;
			}
			_FadeOutConfigInited = true;
			if (FbInstance != null)
			{
				_FadeOutConfigCache = IDeadeyeFadeOutConfig.Create(FbInstance.FadeOutConfig);
			}
			else
			{
				_FadeOutConfigCache = PocoInterface?.FadeOutConfig;
			}
			return _FadeOutConfigCache;
		}
		set
		{
			GetOrCreatePoco().FadeOutConfig = value;
			_FadeOutConfigInited = false;
		}
	}

	public virtual IDeadeyeEnergyConfig EnergyConfig
	{
		get
		{
			if (_EnergyConfigInited)
			{
				return _EnergyConfigCache;
			}
			_EnergyConfigInited = true;
			if (FbInstance != null)
			{
				_EnergyConfigCache = IDeadeyeEnergyConfig.Create(FbInstance.EnergyConfig);
			}
			else
			{
				_EnergyConfigCache = PocoInterface?.EnergyConfig;
			}
			return _EnergyConfigCache;
		}
		set
		{
			GetOrCreatePoco().EnergyConfig = value;
			_EnergyConfigInited = false;
		}
	}

	public virtual IDeadeyeCameraConfig? DefaultLookAt
	{
		get
		{
			if (_DefaultLookAtInited)
			{
				return _DefaultLookAtCache;
			}
			_DefaultLookAtInited = true;
			if (FbInstance != null)
			{
				_DefaultLookAtCache = IDeadeyeCameraConfig.Create(FbInstance.DefaultLookAt);
			}
			else
			{
				_DefaultLookAtCache = PocoInterface?.DefaultLookAt;
			}
			return _DefaultLookAtCache;
		}
		set
		{
			GetOrCreatePoco().DefaultLookAt = value;
			_DefaultLookAtInited = false;
		}
	}

	public virtual IDeadEyeEffectConfig? EffectConfig
	{
		get
		{
			if (_EffectConfigInited)
			{
				return _EffectConfigCache;
			}
			_EffectConfigInited = true;
			if (FbInstance != null)
			{
				_EffectConfigCache = IDeadEyeEffectConfig.Create(FbInstance.EffectConfig);
			}
			else
			{
				_EffectConfigCache = PocoInterface?.EffectConfig;
			}
			return _EffectConfigCache;
		}
		set
		{
			GetOrCreatePoco().EffectConfig = value;
			_EffectConfigInited = false;
		}
	}

	public virtual string? FinishSendSelfEvent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FinishSendSelfEvent;
			}
			return PocoInterface?.FinishSendSelfEvent;
		}
		set
		{
			GetOrCreatePoco().FinishSendSelfEvent = value;
		}
	}

	private TriggerDeadeyeMode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("TriggerDeadeyeMode 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new TriggerDeadeyeMode_SetValue());
	}

	public static TriggerDeadeyeMode Create(Aki.TDConfigMgr.Action.Fb.TriggerDeadeyeMode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TriggerDeadeyeMode
		{
			FbInstance = instance
		};
	}

	public static TriggerDeadeyeMode CreateFromSetValue(TriggerDeadeyeMode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new TriggerDeadeyeMode
		{
			PocoInterface = value
		};
	}

	public TriggerDeadeyeMode_SetValue ToSetValue()
	{
		return new TriggerDeadeyeMode_SetValue
		{
			FollowShooterConfig = FollowShooterConfig,
			FocusOnTags = FocusOnTags,
			FocusRadius = FocusRadius,
			TimeScale = TimeScale,
			TimeScaleTransitionTime = TimeScaleTransitionTime,
			FadeOutConfig = FadeOutConfig,
			EnergyConfig = EnergyConfig,
			DefaultLookAt = DefaultLookAt,
			EffectConfig = EffectConfig,
			FinishSendSelfEvent = FinishSendSelfEvent
		};
	}
}
