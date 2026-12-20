using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICircuitConnectPowerOutputInward : ICircuitConnectPowerOutputDirectionBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICircuitConnectPowerOutputInward Instance;

	public override ECircuitConnectPowerOutputDirection Type => (ECircuitConnectPowerOutputDirection)Instance.Type;

	public static ICircuitConnectPowerOutputInward Create(Aki.UniverseEditor.Interface.Fbs.Component.ICircuitConnectPowerOutputInward? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICircuitConnectPowerOutputInward
		{
			Instance = instance.Value
		};
	}
}
