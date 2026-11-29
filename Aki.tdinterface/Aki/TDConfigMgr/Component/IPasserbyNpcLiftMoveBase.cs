using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPasserbyNpcLiftMoveBase
{
	protected Aki.TDConfigMgr.Component.Fb.IPasserbyNpcLiftMoveBase? FbInstance;

	protected IPasserbyNpcLiftMoveBase_SetValue? PocoInterface;

	public virtual EPasserbyNpcLiftMoveType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPasserbyNpcLiftMoveType.RideLiftLeaveOnArrival;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPasserbyNpcLiftMoveBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPasserbyNpcLiftMoveBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPasserbyNpcLiftMoveBase_SetValue());
	}

	public static IPasserbyNpcLiftMoveBase Create(Aki.TDConfigMgr.Component.Fb.IPasserbyNpcLiftMoveBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPasserbyNpcLiftMoveBase
		{
			FbInstance = instance
		};
	}

	public static IPasserbyNpcLiftMoveBase CreateFromSetValue(IPasserbyNpcLiftMoveBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPasserbyNpcLiftMoveBase
		{
			PocoInterface = value
		};
	}

	public IPasserbyNpcLiftMoveBase_SetValue ToSetValue()
	{
		return new IPasserbyNpcLiftMoveBase_SetValue
		{
			Type = Type
		};
	}
}
