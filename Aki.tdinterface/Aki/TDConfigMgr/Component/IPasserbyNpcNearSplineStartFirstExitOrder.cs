using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPasserbyNpcNearSplineStartFirstExitOrder : IPasserbyNpcExitOrderBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IPasserbyNpcNearSplineStartFirstExitOrder? FbInstance;

	protected new IPasserbyNpcNearSplineStartFirstExitOrder_SetValue? PocoInterface;

	public override EPasserbyNpcExitOrderType Type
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

	private IPasserbyNpcNearSplineStartFirstExitOrder_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPasserbyNpcNearSplineStartFirstExitOrder 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPasserbyNpcNearSplineStartFirstExitOrder_SetValue());
	}

	public static IPasserbyNpcNearSplineStartFirstExitOrder Create(Aki.TDConfigMgr.Component.Fb.IPasserbyNpcNearSplineStartFirstExitOrder? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPasserbyNpcNearSplineStartFirstExitOrder
		{
			FbInstance = instance
		};
	}

	public static IPasserbyNpcNearSplineStartFirstExitOrder CreateFromSetValue(IPasserbyNpcNearSplineStartFirstExitOrder_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPasserbyNpcNearSplineStartFirstExitOrder
		{
			PocoInterface = value
		};
	}

	public new IPasserbyNpcNearSplineStartFirstExitOrder_SetValue ToSetValue()
	{
		return new IPasserbyNpcNearSplineStartFirstExitOrder_SetValue
		{
			Type = Type
		};
	}
}
