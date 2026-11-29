using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMechStuntBurrow : IMechStuntConfigType
{
	protected new Aki.TDConfigMgr.Action.Fb.IMechStuntBurrow? FbInstance;

	protected new IMechStuntBurrow_SetValue? PocoInterface;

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

	private IMechStuntBurrow_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMechStuntBurrow 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMechStuntBurrow_SetValue());
	}

	public static IMechStuntBurrow Create(Aki.TDConfigMgr.Action.Fb.IMechStuntBurrow? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMechStuntBurrow
		{
			FbInstance = instance
		};
	}

	public static IMechStuntBurrow CreateFromSetValue(IMechStuntBurrow_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMechStuntBurrow
		{
			PocoInterface = value
		};
	}

	public new IMechStuntBurrow_SetValue ToSetValue()
	{
		return new IMechStuntBurrow_SetValue
		{
			Type = Type
		};
	}
}
