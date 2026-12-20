using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICircuitConnectPowerOutputDirectionBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICircuitConnectPowerOutputDirectionBase Instance;

	public virtual ECircuitConnectPowerOutputDirection Type => (ECircuitConnectPowerOutputDirection)Instance.Type;

	public static ICircuitConnectPowerOutputDirectionBase Create(Aki.UniverseEditor.Interface.Fbs.Component.ICircuitConnectPowerOutputDirectionBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICircuitConnectPowerOutputDirectionBase
		{
			Instance = instance.Value
		};
	}
}
