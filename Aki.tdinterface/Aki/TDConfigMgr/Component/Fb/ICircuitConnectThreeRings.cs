using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICircuitConnectThreeRings : ICircuitConnectModeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICircuitConnectThreeRings Instance;

	public override ECircuitConnectMode Type => (ECircuitConnectMode)Instance.Type;

	public static ICircuitConnectThreeRings Create(Aki.UniverseEditor.Interface.Fbs.Component.ICircuitConnectThreeRings? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICircuitConnectThreeRings
		{
			Instance = instance.Value
		};
	}
}
