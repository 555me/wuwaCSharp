using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMechStuntDive : IMechStuntConfigType
{
	protected new Aki.TDConfigMgr.Action.Fb.IMechStuntDive? FbInstance;

	protected new IMechStuntDive_SetValue? PocoInterface;

	public override EMechStuntType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMechStuntType.Dive;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IMechStuntDive_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMechStuntDive 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMechStuntDive_SetValue());
	}

	public static IMechStuntDive Create(Aki.TDConfigMgr.Action.Fb.IMechStuntDive? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMechStuntDive
		{
			FbInstance = instance
		};
	}

	public static IMechStuntDive CreateFromSetValue(IMechStuntDive_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMechStuntDive
		{
			PocoInterface = value
		};
	}

	public new IMechStuntDive_SetValue ToSetValue()
	{
		return new IMechStuntDive_SetValue
		{
			Type = Type
		};
	}
}
