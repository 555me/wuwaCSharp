using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class TriggerDeadeyeMode : ActionParams
{
	private ITriggerDeadeyeMode Instance;

	private IDeadeyeFollowShooterConfig? _FollowShooterConfigCache;

	private bool _FollowShooterConfigInited;

	private List<int> _FocusOnTagsCache;

	private bool _FocusOnTagsInited;

	private IDeadeyeFadeOutConfig? _FadeOutConfigCache;

	private bool _FadeOutConfigInited;

	private IDeadeyeEnergyConfig? _EnergyConfigCache;

	private bool _EnergyConfigInited;

	private IDeadeyeCameraConfig? _DefaultLookAtCache;

	private bool _DefaultLookAtInited;

	private IDeadEyeEffectConfig? _EffectConfigCache;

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
			_FollowShooterConfigCache = IDeadeyeFollowShooterConfig.Create(Instance.FollowShooterConfig);
			return _FollowShooterConfigCache;
		}
	}

	public virtual List<int> FocusOnTags
	{
		get
		{
			if (_FocusOnTagsInited)
			{
				return _FocusOnTagsCache;
			}
			_FocusOnTagsInited = true;
			int focusOnTagsLength = Instance.FocusOnTagsLength;
			_FocusOnTagsCache = new List<int>(focusOnTagsLength);
			for (int i = 0; i < focusOnTagsLength; i++)
			{
				_FocusOnTagsCache.Add(Instance.FocusOnTags(i));
			}
			return _FocusOnTagsCache;
		}
	}

	public virtual float FocusRadius => Instance.FocusRadius;

	public virtual float? TimeScale
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.TimeScale;
		}
	}

	public virtual float? TimeScaleTransitionTime
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.TimeScaleTransitionTime;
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
			_FadeOutConfigCache = IDeadeyeFadeOutConfig.Create(Instance.FadeOutConfig);
			return _FadeOutConfigCache;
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
			_EnergyConfigCache = IDeadeyeEnergyConfig.Create(Instance.EnergyConfig);
			return _EnergyConfigCache;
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
			_DefaultLookAtCache = IDeadeyeCameraConfig.Create(Instance.DefaultLookAt);
			return _DefaultLookAtCache;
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
			_EffectConfigCache = IDeadEyeEffectConfig.Create(Instance.EffectConfig);
			return _EffectConfigCache;
		}
	}

	public virtual string? FinishSendSelfEvent => Instance.FinishSendSelfEvent;

	public static TriggerDeadeyeMode Create(ITriggerDeadeyeMode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TriggerDeadeyeMode
		{
			Instance = instance.Value
		};
	}
}
