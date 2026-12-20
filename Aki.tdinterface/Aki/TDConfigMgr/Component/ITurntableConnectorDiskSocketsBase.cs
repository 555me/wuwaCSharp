using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITurntableConnectorDiskSocketsBase
{
	protected Aki.TDConfigMgr.Component.Fb.ITurntableConnectorDiskSocketsBase? FbInstance;

	protected ITurntableConnectorDiskSocketsBase_SetValue? PocoInterface;

	public virtual ETurntableConnectorDiskLayout Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETurntableConnectorDiskLayout.Normal;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITurntableConnectorDiskSocketsBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ITurntableConnectorDiskSocketsBase_SetValue());
	}

	public static ITurntableConnectorDiskSocketsBase Create(Aki.TDConfigMgr.Component.Fb.ITurntableConnectorDiskSocketsBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITurntableConnectorDiskSocketsBase
		{
			FbInstance = instance
		};
	}

	public static ITurntableConnectorDiskSocketsBase CreateFromSetValue(ITurntableConnectorDiskSocketsBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITurntableConnectorDiskSocketsBase
		{
			PocoInterface = value
		};
	}

	public ITurntableConnectorDiskSocketsBase_SetValue ToSetValue()
	{
		return new ITurntableConnectorDiskSocketsBase_SetValue
		{
			Type = Type
		};
	}
}
