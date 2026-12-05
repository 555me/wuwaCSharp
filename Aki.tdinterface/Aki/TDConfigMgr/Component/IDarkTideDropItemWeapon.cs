using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDarkTideDropItemWeapon : IDarkTideDropItemBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IDarkTideDropItemWeapon? FbInstance;

	protected new IDarkTideDropItemWeapon_SetValue? PocoInterface;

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

	private IDarkTideDropItemWeapon_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDarkTideDropItemWeapon 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDarkTideDropItemWeapon_SetValue());
	}

	public static IDarkTideDropItemWeapon Create(Aki.TDConfigMgr.Component.Fb.IDarkTideDropItemWeapon? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDarkTideDropItemWeapon
		{
			FbInstance = instance
		};
	}

	public static IDarkTideDropItemWeapon CreateFromSetValue(IDarkTideDropItemWeapon_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDarkTideDropItemWeapon
		{
			PocoInterface = value
		};
	}

	public new IDarkTideDropItemWeapon_SetValue ToSetValue()
	{
		return new IDarkTideDropItemWeapon_SetValue
		{
			Type = Type
		};
	}
}
