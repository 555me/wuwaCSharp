using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDarkTideDropItemBase
{
	protected Aki.TDConfigMgr.Component.Fb.IDarkTideDropItemBase? FbInstance;

	protected IDarkTideDropItemBase_SetValue? PocoInterface;

	public virtual EDarkTideDropItemType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDarkTideDropItemType.Item;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IDarkTideDropItemBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDarkTideDropItemBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDarkTideDropItemBase_SetValue());
	}

	public static IDarkTideDropItemBase Create(Aki.TDConfigMgr.Component.Fb.IDarkTideDropItemBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDarkTideDropItemBase
		{
			FbInstance = instance
		};
	}

	public static IDarkTideDropItemBase CreateFromSetValue(IDarkTideDropItemBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDarkTideDropItemBase
		{
			PocoInterface = value
		};
	}

	public IDarkTideDropItemBase_SetValue ToSetValue()
	{
		return new IDarkTideDropItemBase_SetValue
		{
			Type = Type
		};
	}
}
