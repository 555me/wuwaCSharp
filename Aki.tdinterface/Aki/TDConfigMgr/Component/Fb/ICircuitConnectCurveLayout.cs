using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICircuitConnectCurveLayout : ICircuitConnectLayoutBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICircuitConnectCurveLayout Instance;

	public override ECircuitConnectElementType Type => (ECircuitConnectElementType)Instance.Type;

	public virtual ETurntableConnectorDisk Disk => (ETurntableConnectorDisk)Instance.Disk;

	public static ICircuitConnectCurveLayout Create(Aki.UniverseEditor.Interface.Fbs.Component.ICircuitConnectCurveLayout? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICircuitConnectCurveLayout
		{
			Instance = instance.Value
		};
	}
}
