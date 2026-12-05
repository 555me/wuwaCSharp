using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICurveControlConfig
{
	protected Aki.TDConfigMgr.Component.Fb.ICurveControlConfig? FbInstance;

	protected ICurveControlConfig_SetValue? PocoInterface;

	public virtual ECurveControlType Type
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

	private ICurveControlConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICurveControlConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICurveControlConfig_SetValue());
	}

	public static ICurveControlConfig Create(Aki.TDConfigMgr.Component.Fb.ICurveControlConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICurveControlConfig
		{
			FbInstance = instance
		};
	}

	public static ICurveControlConfig CreateFromSetValue(ICurveControlConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICurveControlConfig
		{
			PocoInterface = value
		};
	}

	public ICurveControlConfig_SetValue ToSetValue()
	{
		return new ICurveControlConfig_SetValue
		{
			Type = Type
		};
	}
}
