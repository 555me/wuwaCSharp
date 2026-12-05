using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPasserbyNpcExitOrderBase
{
	protected Aki.TDConfigMgr.Component.Fb.IPasserbyNpcExitOrderBase? FbInstance;

	protected IPasserbyNpcExitOrderBase_SetValue? PocoInterface;

	public virtual EPasserbyNpcExitOrderType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPasserbyNpcExitOrderType.NearSplineStartFirst;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPasserbyNpcExitOrderBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPasserbyNpcExitOrderBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPasserbyNpcExitOrderBase_SetValue());
	}

	public static IPasserbyNpcExitOrderBase Create(Aki.TDConfigMgr.Component.Fb.IPasserbyNpcExitOrderBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPasserbyNpcExitOrderBase
		{
			FbInstance = instance
		};
	}

	public static IPasserbyNpcExitOrderBase CreateFromSetValue(IPasserbyNpcExitOrderBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPasserbyNpcExitOrderBase
		{
			PocoInterface = value
		};
	}

	public IPasserbyNpcExitOrderBase_SetValue ToSetValue()
	{
		return new IPasserbyNpcExitOrderBase_SetValue
		{
			Type = Type
		};
	}
}
