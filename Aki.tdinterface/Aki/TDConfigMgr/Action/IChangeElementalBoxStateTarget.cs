using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IChangeElementalBoxStateTarget
{
	protected Aki.TDConfigMgr.Action.Fb.IChangeElementalBoxStateTarget? FbInstance;

	protected IChangeElementalBoxStateTarget_SetValue? PocoInterface;

	public virtual EChangeElementalBoxStateTargetType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EChangeElementalBoxStateTargetType.Player;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IChangeElementalBoxStateTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IChangeElementalBoxStateTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IChangeElementalBoxStateTarget_SetValue());
	}

	public static IChangeElementalBoxStateTarget Create(Aki.TDConfigMgr.Action.Fb.IChangeElementalBoxStateTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IChangeElementalBoxStateTarget
		{
			FbInstance = instance
		};
	}

	public static IChangeElementalBoxStateTarget CreateFromSetValue(IChangeElementalBoxStateTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IChangeElementalBoxStateTarget
		{
			PocoInterface = value
		};
	}

	public IChangeElementalBoxStateTarget_SetValue ToSetValue()
	{
		return new IChangeElementalBoxStateTarget_SetValue
		{
			Type = Type
		};
	}
}
