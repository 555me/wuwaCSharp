using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICircuitConnectPowerOutputOutward : ICircuitConnectPowerOutputDirectionBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICircuitConnectPowerOutputOutward Instance;

	public override ECircuitConnectPowerOutputDirection Type => (ECircuitConnectPowerOutputDirection)Instance.Type;

	public static ICircuitConnectPowerOutputOutward Create(Aki.UniverseEditor.Interface.Fbs.Component.ICircuitConnectPowerOutputOutward? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICircuitConnectPowerOutputOutward
		{
			Instance = instance.Value
		};
	}
}
