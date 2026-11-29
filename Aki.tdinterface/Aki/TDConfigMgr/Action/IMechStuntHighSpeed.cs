using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMechStuntHighSpeed : IMechStuntConfigType
{
	protected new Aki.TDConfigMgr.Action.Fb.IMechStuntHighSpeed? FbInstance;

	protected new IMechStuntHighSpeed_SetValue? PocoInterface;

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

	private IMechStuntHighSpeed_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMechStuntHighSpeed 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMechStuntHighSpeed_SetValue());
	}

	public static IMechStuntHighSpeed Create(Aki.TDConfigMgr.Action.Fb.IMechStuntHighSpeed? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMechStuntHighSpeed
		{
			FbInstance = instance
		};
	}

	public static IMechStuntHighSpeed CreateFromSetValue(IMechStuntHighSpeed_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMechStuntHighSpeed
		{
			PocoInterface = value
		};
	}

	public new IMechStuntHighSpeed_SetValue ToSetValue()
	{
		return new IMechStuntHighSpeed_SetValue
		{
			Type = Type
		};
	}
}
