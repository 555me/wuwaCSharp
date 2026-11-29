using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDollGrabItem
{
	protected Aki.TDConfigMgr.Component.Fb.IDollGrabItem? FbInstance;

	protected IDollGrabItem_SetValue? PocoInterface;

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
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

	private IDollGrabItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDollGrabItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDollGrabItem_SetValue());
	}

	public static IDollGrabItem Create(Aki.TDConfigMgr.Component.Fb.IDollGrabItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDollGrabItem
		{
			FbInstance = instance
		};
	}

	public static IDollGrabItem CreateFromSetValue(IDollGrabItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDollGrabItem
		{
			PocoInterface = value
		};
	}

	public IDollGrabItem_SetValue ToSetValue()
	{
		return new IDollGrabItem_SetValue
		{
			Id = Id,
			ItemId = ItemId
		};
	}
}
