using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDarkTideDropItemPhantom : IDarkTideDropItemBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IDarkTideDropItemPhantom? FbInstance;

	protected new IDarkTideDropItemPhantom_SetValue? PocoInterface;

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

	private IDarkTideDropItemPhantom_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDarkTideDropItemPhantom 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDarkTideDropItemPhantom_SetValue());
	}

	public static IDarkTideDropItemPhantom Create(Aki.TDConfigMgr.Component.Fb.IDarkTideDropItemPhantom? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDarkTideDropItemPhantom
		{
			FbInstance = instance
		};
	}

	public static IDarkTideDropItemPhantom CreateFromSetValue(IDarkTideDropItemPhantom_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDarkTideDropItemPhantom
		{
			PocoInterface = value
		};
	}

	public new IDarkTideDropItemPhantom_SetValue ToSetValue()
	{
		return new IDarkTideDropItemPhantom_SetValue
		{
			Type = Type
		};
	}
}
