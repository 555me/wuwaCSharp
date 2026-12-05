using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPasserbyNpcMoveBase
{
	protected Aki.TDConfigMgr.Component.Fb.IPasserbyNpcMoveBase? FbInstance;

	protected IPasserbyNpcMoveBase_SetValue? PocoInterface;

	public virtual EPasserbyNpcMoveType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPasserbyNpcMoveType.Spline;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPasserbyNpcMoveBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPasserbyNpcMoveBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPasserbyNpcMoveBase_SetValue());
	}

	public static IPasserbyNpcMoveBase Create(Aki.TDConfigMgr.Component.Fb.IPasserbyNpcMoveBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPasserbyNpcMoveBase
		{
			FbInstance = instance
		};
	}

	public static IPasserbyNpcMoveBase CreateFromSetValue(IPasserbyNpcMoveBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPasserbyNpcMoveBase
		{
			PocoInterface = value
		};
	}

	public IPasserbyNpcMoveBase_SetValue ToSetValue()
	{
		return new IPasserbyNpcMoveBase_SetValue
		{
			Type = Type
		};
	}
}
