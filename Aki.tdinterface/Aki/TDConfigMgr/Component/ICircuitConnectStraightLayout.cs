using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICircuitConnectStraightLayout : ICircuitConnectLayoutBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ICircuitConnectStraightLayout? FbInstance;

	protected new ICircuitConnectStraightLayout_SetValue? PocoInterface;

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

	private ICircuitConnectStraightLayout_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICircuitConnectStraightLayout 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICircuitConnectStraightLayout_SetValue());
	}

	public static ICircuitConnectStraightLayout Create(Aki.TDConfigMgr.Component.Fb.ICircuitConnectStraightLayout? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICircuitConnectStraightLayout
		{
			FbInstance = instance
		};
	}

	public static ICircuitConnectStraightLayout CreateFromSetValue(ICircuitConnectStraightLayout_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICircuitConnectStraightLayout
		{
			PocoInterface = value
		};
	}

	public new ICircuitConnectStraightLayout_SetValue ToSetValue()
	{
		return new ICircuitConnectStraightLayout_SetValue
		{
			Type = Type,
			Disk = Disk
		};
	}
}
