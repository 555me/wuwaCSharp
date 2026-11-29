using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IChargeSlashControl : ICurveControlConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.IChargeSlashControl? FbInstance;

	protected new IChargeSlashControl_SetValue? PocoInterface;

	public override ECurveControlType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECurveControlType.ChargeSlash;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int UpHeight
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UpHeight;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.UpHeight;
		}
		set
		{
			GetOrCreatePoco().UpHeight = value;
		}
	}

	public virtual string? UpCurvePath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UpCurvePath;
			}
			return PocoInterface?.UpCurvePath;
		}
		set
		{
			GetOrCreatePoco().UpCurvePath = value;
		}
	}

	private IChargeSlashControl_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IChargeSlashControl 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IChargeSlashControl_SetValue());
	}

	public static IChargeSlashControl Create(Aki.TDConfigMgr.Component.Fb.IChargeSlashControl? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IChargeSlashControl
		{
			FbInstance = instance
		};
	}

	public static IChargeSlashControl CreateFromSetValue(IChargeSlashControl_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IChargeSlashControl
		{
			PocoInterface = value
		};
	}

	public new IChargeSlashControl_SetValue ToSetValue()
	{
		return new IChargeSlashControl_SetValue
		{
			Type = Type,
			UpHeight = UpHeight,
			UpCurvePath = UpCurvePath
		};
	}
}
