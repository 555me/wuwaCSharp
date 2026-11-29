using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICircuitConnectLinkageGroup
{
	protected Aki.TDConfigMgr.Component.Fb.ICircuitConnectLinkageGroup? FbInstance;

	protected ICircuitConnectLinkageGroup_SetValue? PocoInterface;

	public virtual ETurntableConnectorDisk MainDisk
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MainDisk;
			}
			if (PocoInterface == null)
			{
				return ETurntableConnectorDisk.Disk0;
			}
			return PocoInterface.MainDisk;
		}
		set
		{
			GetOrCreatePoco().MainDisk = value;
		}
	}

	public virtual List<ETurntableConnectorDisk> LinkedDisks
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LinkedDisks;
			}
			return PocoInterface?.LinkedDisks;
		}
		set
		{
			GetOrCreatePoco().LinkedDisks = value;
		}
	}

	private ICircuitConnectLinkageGroup_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICircuitConnectLinkageGroup 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICircuitConnectLinkageGroup_SetValue());
	}

	public static ICircuitConnectLinkageGroup Create(Aki.TDConfigMgr.Component.Fb.ICircuitConnectLinkageGroup? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICircuitConnectLinkageGroup
		{
			FbInstance = instance
		};
	}

	public static ICircuitConnectLinkageGroup CreateFromSetValue(ICircuitConnectLinkageGroup_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICircuitConnectLinkageGroup
		{
			PocoInterface = value
		};
	}

	public ICircuitConnectLinkageGroup_SetValue ToSetValue()
	{
		return new ICircuitConnectLinkageGroup_SetValue
		{
			MainDisk = MainDisk,
			LinkedDisks = LinkedDisks
		};
	}
}
