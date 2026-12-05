using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IShowTalkCameraMotionTween : IShowTalkCameraMotion
{
	protected new Aki.TDConfigMgr.Action.Fb.IShowTalkCameraMotionTween? FbInstance;

	protected new IShowTalkCameraMotionTween_SetValue? PocoInterface;

	private ICameraParams _StartCache;

	private bool _StartInited;

	private ICameraParams _EndCache;

	private bool _EndInited;

	private IFlowCameraShake _CamShakeCache;

	private bool _CamShakeInited;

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

	public virtual ICameraParams Start
	{
		get
		{
			if (_StartInited)
			{
				return _StartCache;
			}
			_StartInited = true;
			if (FbInstance != null)
			{
				_StartCache = ICameraParams.Create(FbInstance.Start);
			}
			else
			{
				_StartCache = PocoInterface?.Start;
			}
			return _StartCache;
		}
		set
		{
			GetOrCreatePoco().Start = value;
			_StartInited = false;
		}
	}

	public virtual ICameraParams End
	{
		get
		{
			if (_EndInited)
			{
				return _EndCache;
			}
			_EndInited = true;
			if (FbInstance != null)
			{
				_EndCache = ICameraParams.Create(FbInstance.End);
			}
			else
			{
				_EndCache = PocoInterface?.End;
			}
			return _EndCache;
		}
		set
		{
			GetOrCreatePoco().End = value;
			_EndInited = false;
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

	public virtual EEaseType? EaseType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EaseType;
			}
			return PocoInterface?.EaseType;
		}
		set
		{
			GetOrCreatePoco().EaseType = value;
		}
	}

	public virtual IFlowCameraShake? CamShake
	{
		get
		{
			if (_CamShakeInited)
			{
				return _CamShakeCache;
			}
			_CamShakeInited = true;
			if (FbInstance != null)
			{
				_CamShakeCache = IFlowCameraShake.Create(FbInstance.CamShake);
			}
			else
			{
				_CamShakeCache = PocoInterface?.CamShake;
			}
			return _CamShakeCache;
		}
		set
		{
			GetOrCreatePoco().CamShake = value;
			_CamShakeInited = false;
		}
	}

	private IShowTalkCameraMotionTween_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IShowTalkCameraMotionTween 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IShowTalkCameraMotionTween_SetValue());
	}

	public static IShowTalkCameraMotionTween Create(Aki.TDConfigMgr.Action.Fb.IShowTalkCameraMotionTween? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IShowTalkCameraMotionTween
		{
			FbInstance = instance
		};
	}

	public static IShowTalkCameraMotionTween CreateFromSetValue(IShowTalkCameraMotionTween_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IShowTalkCameraMotionTween
		{
			PocoInterface = value
		};
	}

	public new IShowTalkCameraMotionTween_SetValue ToSetValue()
	{
		return new IShowTalkCameraMotionTween_SetValue
		{
			Type = Type,
			Start = Start,
			End = End,
			Duration = Duration,
			EaseType = EaseType,
			CamShake = CamShake
		};
	}
}
