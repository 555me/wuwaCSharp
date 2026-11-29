using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPasserbyNpcPerNpcRandomExitInterval : IPasserbyNpcExitIntervalBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcPerNpcRandomExitInterval Instance;

	private IPasserbyNpcNearSplineStartFirstExitOrder? _MoveOrderCache;

	private bool _MoveOrderInited;

	public override EPasserbyNpcExitIntervalType Type => (EPasserbyNpcExitIntervalType)Instance.Type;

	public virtual IPasserbyNpcNearSplineStartFirstExitOrder MoveOrder
	{
		get
		{
			if (_MoveOrderInited)
			{
				return _MoveOrderCache;
			}
			_MoveOrderInited = true;
			_MoveOrderCache = IPasserbyNpcNearSplineStartFirstExitOrder.Create(Instance.MoveOrder);
			return _MoveOrderCache;
		}
	}

	public virtual float MaxInterval => Instance.MaxInterval;

	public virtual float MinInterval => Instance.MinInterval;

	public static IPasserbyNpcPerNpcRandomExitInterval Create(Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcPerNpcRandomExitInterval? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPasserbyNpcPerNpcRandomExitInterval
		{
			Instance = instance.Value
		};
	}
}
