using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITurntableConnectorDiskSocketsBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITurntableConnectorDiskSocketsBase Instance;

	public virtual ETurntableConnectorDiskLayout Type => (ETurntableConnectorDiskLayout)Instance.Type;

	public static ITurntableConnectorDiskSocketsBase Create(Aki.UniverseEditor.Interface.Fbs.Component.ITurntableConnectorDiskSocketsBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITurntableConnectorDiskSocketsBase
		{
			Instance = instance.Value
		};
	}
}
