using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class TimeStopComponent : IComponentBase
{
	private ITimeStopComponent Instance;

	private ITimeStopTarget? _TargetCache;

	private bool _TargetInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual string ActiveState => Instance.ActiveState;

	public virtual int StopTime => Instance.StopTime;

	public virtual ITimeStopTarget Target
	{
		get
		{
			if (_TargetInited)
			{
				return _TargetCache;
			}
			_TargetInited = true;
			_TargetCache = ITimeStopTarget.Create(Instance.Target);
			return _TargetCache;
		}
	}

	public static TimeStopComponent Create(ITimeStopComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TimeStopComponent
		{
			Instance = instance.Value
		};
	}
}
