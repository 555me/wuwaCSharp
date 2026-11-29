using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IOnDollGrabDeliveryPerform
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IOnDollGrabDeliveryPerform Instance;

	private PlayFlow? _FlowCache;

	private bool _FlowInited;

	public virtual string? EventMontage => Instance.EventMontage;

	public virtual string? StandByMontage => Instance.StandByMontage;

	public virtual PlayFlow? Flow
	{
		get
		{
			if (_FlowInited)
			{
				return _FlowCache;
			}
			_FlowInited = true;
			_FlowCache = PlayFlow.Create(Instance.Flow);
			return _FlowCache;
		}
	}

	public virtual float? PerformDuration
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.PerformDuration;
		}
	}

	public static IOnDollGrabDeliveryPerform Create(Aki.UniverseEditor.Interface.Fbs.Component.IOnDollGrabDeliveryPerform? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IOnDollGrabDeliveryPerform
		{
			Instance = instance.Value
		};
	}
}
