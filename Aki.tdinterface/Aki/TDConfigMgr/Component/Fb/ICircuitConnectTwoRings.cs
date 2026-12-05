using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICircuitConnectTwoRings : ICircuitConnectModeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICircuitConnectTwoRings Instance;

	public override ECircuitConnectMode Type => (ECircuitConnectMode)Instance.Type;

	public static ICircuitConnectTwoRings Create(Aki.UniverseEditor.Interface.Fbs.Component.ICircuitConnectTwoRings? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICircuitConnectTwoRings
		{
			Instance = instance.Value
		};
	}
}
