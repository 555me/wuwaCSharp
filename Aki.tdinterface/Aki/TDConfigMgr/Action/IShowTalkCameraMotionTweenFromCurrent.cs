using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IShowTalkCameraMotionTweenFromCurrent : IShowTalkCameraMotion
{
	protected new Aki.TDConfigMgr.Action.Fb.IShowTalkCameraMotionTweenFromCurrent? FbInstance;

	protected new IShowTalkCameraMotionTweenFromCurrent_SetValue? PocoInterface;

	private ICameraParams _TargetCache;

	private bool _TargetInited;

	public override EShowTalkCameraMotionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EShowTalkCameraMotionType.Preset;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ICameraParams Target
	{
		get
		{
			if (_TargetInited)
			{
				return _TargetCache;
			}
			_TargetInited = true;
			if (FbInstance != null)
			{
				_TargetCache = ICameraParams.Create(FbInstance.Target);
			}
			else
			{
				_TargetCache = PocoInterface?.Target;
			}
			return _TargetCache;
		}
		set
		{
			GetOrCreatePoco().Target = value;
			_TargetInited = false;
		}
	}

	public virtual float Duration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Duration;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Duration;
		}
		set
		{
			GetOrCreatePoco().Duration = value;
		}
	}

	private IShowTalkCameraMotionTweenFromCurrent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IShowTalkCameraMotionTweenFromCurrent_SetValue());
	}

	public static IShowTalkCameraMotionTweenFromCurrent Create(Aki.TDConfigMgr.Action.Fb.IShowTalkCameraMotionTweenFromCurrent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IShowTalkCameraMotionTweenFromCurrent
		{
			FbInstance = instance
		};
	}

	public static IShowTalkCameraMotionTweenFromCurrent CreateFromSetValue(IShowTalkCameraMotionTweenFromCurrent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IShowTalkCameraMotionTweenFromCurrent
		{
			PocoInterface = value
		};
	}

	public new IShowTalkCameraMotionTweenFromCurrent_SetValue ToSetValue()
	{
		return new IShowTalkCameraMotionTweenFromCurrent_SetValue
		{
			Type = Type,
			Target = Target,
			Duration = Duration
		};
	}
}
