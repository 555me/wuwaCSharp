using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICircuitConnectPowerPortLayout : ICircuitConnectLayoutBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICircuitConnectPowerPortLayout Instance;

	public override ECircuitConnectElementType Type => (ECircuitConnectElementType)Instance.Type;

	public virtual ETurntableConnectorDisk Disk => (ETurntableConnectorDisk)Instance.Disk;

	public static ICircuitConnectPowerPortLayout Create(Aki.UniverseEditor.Interface.Fbs.Component.ICircuitConnectPowerPortLayout? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICircuitConnectPowerPortLayout
		{
			Instance = instance.Value
		};
	}
}
