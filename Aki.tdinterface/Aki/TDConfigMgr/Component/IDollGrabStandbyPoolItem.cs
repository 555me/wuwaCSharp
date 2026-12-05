using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDollGrabStandbyPoolItem
{
	protected Aki.TDConfigMgr.Component.Fb.IDollGrabStandbyPoolItem? FbInstance;

	protected IDollGrabStandbyPoolItem_SetValue? PocoInterface;

	public virtual int UniqueId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UniqueId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.UniqueId;
		}
		set
		{
			GetOrCreatePoco().UniqueId = value;
		}
	}

	public virtual int ItemId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ItemId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ItemId;
		}
		set
		{
			GetOrCreatePoco().ItemId = value;
		}
	}

	private IDollGrabStandbyPoolItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDollGrabStandbyPoolItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDollGrabStandbyPoolItem_SetValue());
	}

	public static IDollGrabStandbyPoolItem Create(Aki.TDConfigMgr.Component.Fb.IDollGrabStandbyPoolItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDollGrabStandbyPoolItem
		{
			FbInstance = instance
		};
	}

	public static IDollGrabStandbyPoolItem CreateFromSetValue(IDollGrabStandbyPoolItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDollGrabStandbyPoolItem
		{
			PocoInterface = value
		};
	}

	public IDollGrabStandbyPoolItem_SetValue ToSetValue()
	{
		return new IDollGrabStandbyPoolItem_SetValue
		{
			UniqueId = UniqueId,
			ItemId = ItemId
		};
	}
}
