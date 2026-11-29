using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPasserbyNpcNearSplineStartFirstExitOrder : IPasserbyNpcExitOrderBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcNearSplineStartFirstExitOrder Instance;

	public override EPasserbyNpcExitOrderType Type => (EPasserbyNpcExitOrderType)Instance.Type;

	public static IPasserbyNpcNearSplineStartFirstExitOrder Create(Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcNearSplineStartFirstExitOrder? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPasserbyNpcNearSplineStartFirstExitOrder
		{
			Instance = instance.Value
		};
	}
}
