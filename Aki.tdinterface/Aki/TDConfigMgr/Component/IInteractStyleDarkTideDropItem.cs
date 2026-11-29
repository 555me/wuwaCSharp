using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IInteractStyleDarkTideDropItem : IInteractStyleBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IInteractStyleDarkTideDropItem? FbInstance;

	protected new IInteractStyleDarkTideDropItem_SetValue? PocoInterface;

	public override EInteractStyleType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInteractStyleType.Panorama;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IDarkTideDropItemBase DropItemType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DropItemType;
			}
			return PocoInterface?.DropItemType;
		}
		set
		{
			GetOrCreatePoco().DropItemType = value;
		}
	}

	private IInteractStyleDarkTideDropItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInteractStyleDarkTideDropItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInteractStyleDarkTideDropItem_SetValue());
	}

	public static IInteractStyleDarkTideDropItem Create(Aki.TDConfigMgr.Component.Fb.IInteractStyleDarkTideDropItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInteractStyleDarkTideDropItem
		{
			FbInstance = instance
		};
	}

	public static IInteractStyleDarkTideDropItem CreateFromSetValue(IInteractStyleDarkTideDropItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInteractStyleDarkTideDropItem
		{
			PocoInterface = value
		};
	}

	public new IInteractStyleDarkTideDropItem_SetValue ToSetValue()
	{
		return new IInteractStyleDarkTideDropItem_SetValue
		{
			Type = Type,
			DropItemType = DropItemType
		};
	}
}
