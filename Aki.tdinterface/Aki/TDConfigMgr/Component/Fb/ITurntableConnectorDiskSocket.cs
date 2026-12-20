using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITurntableConnectorDiskSocket
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITurntableConnectorDiskSocket Instance;

	public virtual ETurntableConnectorDisk Disk => (ETurntableConnectorDisk)Instance.Disk;

	public virtual string Socket => Instance.Socket;

	public static ITurntableConnectorDiskSocket Create(Aki.UniverseEditor.Interface.Fbs.Component.ITurntableConnectorDiskSocket? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITurntableConnectorDiskSocket
		{
			Instance = instance.Value
		};
	}
}
