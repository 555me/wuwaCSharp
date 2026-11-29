using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICircuitConnectStraightLayout : ICircuitConnectLayoutBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICircuitConnectStraightLayout Instance;

	public override ECircuitConnectElementType Type => (ECircuitConnectElementType)Instance.Type;

	public virtual ETurntableConnectorDisk Disk => (ETurntableConnectorDisk)Instance.Disk;

	public static ICircuitConnectStraightLayout Create(Aki.UniverseEditor.Interface.Fbs.Component.ICircuitConnectStraightLayout? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICircuitConnectStraightLayout
		{
			Instance = instance.Value
		};
	}
}
