using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICircuitConnectLayoutBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICircuitConnectLayoutBase Instance;

	public virtual ECircuitConnectElementType Type => (ECircuitConnectElementType)Instance.Type;

	public static ICircuitConnectLayoutBase Create(Aki.UniverseEditor.Interface.Fbs.Component.ICircuitConnectLayoutBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICircuitConnectLayoutBase
		{
			Instance = instance.Value
		};
	}
}
