using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPasserbyNpcExitTimingBase
{
	protected Aki.TDConfigMgr.Component.Fb.IPasserbyNpcExitTimingBase? FbInstance;

	protected IPasserbyNpcExitTimingBase_SetValue? PocoInterface;

	public virtual EPasserbyNpcExitTimingType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPasserbyNpcExitTimingType.LiftStop;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPasserbyNpcExitTimingBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPasserbyNpcExitTimingBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPasserbyNpcExitTimingBase_SetValue());
	}

	public static IPasserbyNpcExitTimingBase Create(Aki.TDConfigMgr.Component.Fb.IPasserbyNpcExitTimingBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPasserbyNpcExitTimingBase
		{
			FbInstance = instance
		};
	}

	public static IPasserbyNpcExitTimingBase CreateFromSetValue(IPasserbyNpcExitTimingBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPasserbyNpcExitTimingBase
		{
			PocoInterface = value
		};
	}

	public IPasserbyNpcExitTimingBase_SetValue ToSetValue()
	{
		return new IPasserbyNpcExitTimingBase_SetValue
		{
			Type = Type
		};
	}
}
