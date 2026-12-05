using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICircuitConnectOutputPortLayout : ICircuitConnectLayoutBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICircuitConnectOutputPortLayout Instance;

	public override ECircuitConnectElementType Type => (ECircuitConnectElementType)Instance.Type;

	public static ICircuitConnectOutputPortLayout Create(Aki.UniverseEditor.Interface.Fbs.Component.ICircuitConnectOutputPortLayout? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICircuitConnectOutputPortLayout
		{
			Instance = instance.Value
		};
	}
}
