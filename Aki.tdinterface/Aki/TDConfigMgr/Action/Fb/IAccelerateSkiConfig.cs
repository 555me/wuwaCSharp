using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAccelerateSkiConfig : ISkiConfigType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAccelerateSkiConfig Instance;

	private Aki.TDConfigMgr.Action.ITargetEntityType _TargetCache;

	private bool _TargetInited;

	public override ESkiConfig Type => (ESkiConfig)Instance.Type;

	public override Aki.TDConfigMgr.Action.ITargetEntityType Target
	{
		get
		{
			if (_TargetInited)
			{
				return _TargetCache;
			}
			_TargetInited = true;
			_TargetCache = ActionReadHelper.ReadIAccelerateSkiConfig_Target(Instance);
			return _TargetCache;
		}
	}

	public virtual int Duration => Instance.Duration;

	public virtual int LimitSpeed => Instance.LimitSpeed;

	public virtual int Acceleration => Instance.Acceleration;

	public virtual int? InstantSpeed
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.InstantSpeed;
		}
	}

	public static IAccelerateSkiConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IAccelerateSkiConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAccelerateSkiConfig
		{
			Instance = instance.Value
		};
	}
}
