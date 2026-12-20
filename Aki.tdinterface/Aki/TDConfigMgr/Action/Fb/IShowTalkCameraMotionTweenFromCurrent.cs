using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IShowTalkCameraMotionTweenFromCurrent : IShowTalkCameraMotion
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IShowTalkCameraMotionTweenFromCurrent Instance;

	private ICameraParams? _TargetCache;

	private bool _TargetInited;

	public override EShowTalkCameraMotionType Type => (EShowTalkCameraMotionType)Instance.Type;

	public virtual ICameraParams Target
	{
		get
		{
			if (_TargetInited)
			{
				return _TargetCache;
			}
			_TargetInited = true;
			_TargetCache = ICameraParams.Create(Instance.Target);
			return _TargetCache;
		}
	}

	public virtual float Duration => Instance.Duration;

	public static IShowTalkCameraMotionTweenFromCurrent Create(Aki.UniverseEditor.Interface.Fbs.Action.IShowTalkCameraMotionTweenFromCurrent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IShowTalkCameraMotionTweenFromCurrent
		{
			Instance = instance.Value
		};
	}
}
