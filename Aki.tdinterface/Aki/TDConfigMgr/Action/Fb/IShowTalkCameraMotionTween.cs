using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IShowTalkCameraMotionTween : IShowTalkCameraMotion
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IShowTalkCameraMotionTween Instance;

	private ICameraParams? _StartCache;

	private bool _StartInited;

	private ICameraParams? _EndCache;

	private bool _EndInited;

	private IFlowCameraShake? _CamShakeCache;

	private bool _CamShakeInited;

	public override EShowTalkCameraMotionType Type => (EShowTalkCameraMotionType)Instance.Type;

	public virtual ICameraParams Start
	{
		get
		{
			if (_StartInited)
			{
				return _StartCache;
			}
			_StartInited = true;
			_StartCache = ICameraParams.Create(Instance.Start);
			return _StartCache;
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
			_EndCache = ICameraParams.Create(Instance.End);
			return _EndCache;
		}
	}

	public virtual float Duration => Instance.Duration;

	public virtual EEaseType? EaseType
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EEaseType)Instance.EaseType;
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
			_CamShakeCache = IFlowCameraShake.Create(Instance.CamShake);
			return _CamShakeCache;
		}
	}

	public static IShowTalkCameraMotionTween Create(Aki.UniverseEditor.Interface.Fbs.Action.IShowTalkCameraMotionTween? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IShowTalkCameraMotionTween
		{
			Instance = instance.Value
		};
	}
}
