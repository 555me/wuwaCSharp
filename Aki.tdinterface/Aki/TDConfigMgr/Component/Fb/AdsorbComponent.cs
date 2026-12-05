using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class AdsorbComponent : IComponentBase
{
	private IAdsorbComponent Instance;

	private IEntityState? _ActiveStateConditionCache;

	private bool _ActiveStateConditionInited;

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

	public virtual float Range => Instance.Range;

	public virtual float StartVelocity => Instance.StartVelocity;

	public virtual float Acceleration => Instance.Acceleration;

	public virtual IEntityState? ActiveStateCondition
	{
		get
		{
			if (_ActiveStateConditionInited)
			{
				return _ActiveStateConditionCache;
			}
			_ActiveStateConditionInited = true;
			_ActiveStateConditionCache = IEntityState.Create(Instance.ActiveStateCondition);
			return _ActiveStateConditionCache;
		}
	}

	public virtual int AdsorbLimitedTime => Instance.AdsorbLimitedTime;

	public static AdsorbComponent Create(IAdsorbComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new AdsorbComponent
		{
			Instance = instance.Value
		};
	}
}
