using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICircuitConnectModeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICircuitConnectModeBase Instance;

	public virtual ECircuitConnectMode Type => (ECircuitConnectMode)Instance.Type;

	public static ICircuitConnectModeBase Create(Aki.UniverseEditor.Interface.Fbs.Component.ICircuitConnectModeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICircuitConnectModeBase
		{
			Instance = instance.Value
		};
	}
}
