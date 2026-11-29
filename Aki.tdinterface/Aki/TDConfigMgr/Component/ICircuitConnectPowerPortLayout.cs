using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICircuitConnectPowerPortLayout : ICircuitConnectLayoutBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ICircuitConnectPowerPortLayout? FbInstance;

	protected new ICircuitConnectPowerPortLayout_SetValue? PocoInterface;

	public override ECircuitConnectElementType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECircuitConnectElementType.Straight;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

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

	private ICircuitConnectPowerPortLayout_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICircuitConnectPowerPortLayout 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICircuitConnectPowerPortLayout_SetValue());
	}

	public static ICircuitConnectPowerPortLayout Create(Aki.TDConfigMgr.Component.Fb.ICircuitConnectPowerPortLayout? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICircuitConnectPowerPortLayout
		{
			FbInstance = instance
		};
	}

	public static ICircuitConnectPowerPortLayout CreateFromSetValue(ICircuitConnectPowerPortLayout_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICircuitConnectPowerPortLayout
		{
			PocoInterface = value
		};
	}

	public new ICircuitConnectPowerPortLayout_SetValue ToSetValue()
	{
		return new ICircuitConnectPowerPortLayout_SetValue
		{
			Type = Type,
			Disk = Disk
		};
	}
}
