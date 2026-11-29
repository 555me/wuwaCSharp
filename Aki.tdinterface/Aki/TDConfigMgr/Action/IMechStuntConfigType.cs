using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMechStuntConfigType
{
	protected Aki.TDConfigMgr.Action.Fb.IMechStuntConfigType? FbInstance;

	protected IMechStuntConfigType_SetValue? PocoInterface;

	public virtual EMechStuntType Type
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

	private IMechStuntConfigType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMechStuntConfigType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMechStuntConfigType_SetValue());
	}

	public static IMechStuntConfigType Create(Aki.TDConfigMgr.Action.Fb.IMechStuntConfigType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMechStuntConfigType
		{
			FbInstance = instance
		};
	}

	public static IMechStuntConfigType CreateFromSetValue(IMechStuntConfigType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMechStuntConfigType
		{
			PocoInterface = value
		};
	}

	public IMechStuntConfigType_SetValue ToSetValue()
	{
		return new IMechStuntConfigType_SetValue
		{
			Type = Type
		};
	}
}
