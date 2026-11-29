using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDarkTideDropItemItem : IDarkTideDropItemBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IDarkTideDropItemItem? FbInstance;

	protected new IDarkTideDropItemItem_SetValue? PocoInterface;

	public override EDarkTideDropItemType Type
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

	private IDarkTideDropItemItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDarkTideDropItemItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDarkTideDropItemItem_SetValue());
	}

	public static IDarkTideDropItemItem Create(Aki.TDConfigMgr.Component.Fb.IDarkTideDropItemItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDarkTideDropItemItem
		{
			FbInstance = instance
		};
	}

	public static IDarkTideDropItemItem CreateFromSetValue(IDarkTideDropItemItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDarkTideDropItemItem
		{
			PocoInterface = value
		};
	}

	public new IDarkTideDropItemItem_SetValue ToSetValue()
	{
		return new IDarkTideDropItemItem_SetValue
		{
			Type = Type
		};
	}
}
