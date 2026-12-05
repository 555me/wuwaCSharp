using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICircuitConnectCurveLayout : ICircuitConnectLayoutBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ICircuitConnectCurveLayout? FbInstance;

	protected new ICircuitConnectCurveLayout_SetValue? PocoInterface;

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

	private ICircuitConnectCurveLayout_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICircuitConnectCurveLayout 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICircuitConnectCurveLayout_SetValue());
	}

	public static ICircuitConnectCurveLayout Create(Aki.TDConfigMgr.Component.Fb.ICircuitConnectCurveLayout? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICircuitConnectCurveLayout
		{
			FbInstance = instance
		};
	}

	public static ICircuitConnectCurveLayout CreateFromSetValue(ICircuitConnectCurveLayout_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICircuitConnectCurveLayout
		{
			PocoInterface = value
		};
	}

	public new ICircuitConnectCurveLayout_SetValue ToSetValue()
	{
		return new ICircuitConnectCurveLayout_SetValue
		{
			Type = Type,
			Disk = Disk
		};
	}
}
