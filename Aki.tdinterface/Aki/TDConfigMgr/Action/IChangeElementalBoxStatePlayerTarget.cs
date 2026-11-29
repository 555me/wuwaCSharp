using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IChangeElementalBoxStatePlayerTarget : IChangeElementalBoxStateTarget
{
	protected new Aki.TDConfigMgr.Action.Fb.IChangeElementalBoxStatePlayerTarget? FbInstance;

	protected new IChangeElementalBoxStatePlayerTarget_SetValue? PocoInterface;

	public override EChangeElementalBoxStateTargetType Type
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

	private IChangeElementalBoxStatePlayerTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IChangeElementalBoxStatePlayerTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IChangeElementalBoxStatePlayerTarget_SetValue());
	}

	public static IChangeElementalBoxStatePlayerTarget Create(Aki.TDConfigMgr.Action.Fb.IChangeElementalBoxStatePlayerTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IChangeElementalBoxStatePlayerTarget
		{
			FbInstance = instance
		};
	}

	public static IChangeElementalBoxStatePlayerTarget CreateFromSetValue(IChangeElementalBoxStatePlayerTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IChangeElementalBoxStatePlayerTarget
		{
			PocoInterface = value
		};
	}

	public new IChangeElementalBoxStatePlayerTarget_SetValue ToSetValue()
	{
		return new IChangeElementalBoxStatePlayerTarget_SetValue
		{
			Type = Type
		};
	}
}
