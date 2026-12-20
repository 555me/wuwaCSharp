using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITurntableConnectorDiskSocket
{
	protected Aki.TDConfigMgr.Component.Fb.ITurntableConnectorDiskSocket? FbInstance;

	protected ITurntableConnectorDiskSocket_SetValue? PocoInterface;

	public virtual ETurntableConnectorDisk Disk
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disk;
			}
			if (PocoInterface == null)
			{
				return ETurntableConnectorDisk.Disk0;
			}
			return PocoInterface.Disk;
		}
		set
		{
			GetOrCreatePoco().Disk = value;
		}
	}

	public virtual string Socket
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Socket;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Socket;
		}
		set
		{
			GetOrCreatePoco().Socket = value;
		}
	}

	private ITurntableConnectorDiskSocket_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ITurntableConnectorDiskSocket_SetValue());
	}

	public static ITurntableConnectorDiskSocket Create(Aki.TDConfigMgr.Component.Fb.ITurntableConnectorDiskSocket? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITurntableConnectorDiskSocket
		{
			FbInstance = instance
		};
	}

	public static ITurntableConnectorDiskSocket CreateFromSetValue(ITurntableConnectorDiskSocket_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITurntableConnectorDiskSocket
		{
			PocoInterface = value
		};
	}

	public ITurntableConnectorDiskSocket_SetValue ToSetValue()
	{
		return new ITurntableConnectorDiskSocket_SetValue
		{
			Disk = Disk,
			Socket = Socket
		};
	}
}
