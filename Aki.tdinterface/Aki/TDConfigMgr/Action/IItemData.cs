using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IItemData
{
	protected Aki.TDConfigMgr.Action.Fb.IItemData? FbInstance;

	protected IItemData_SetValue? PocoInterface;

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

	public virtual int Count
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Count;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Count;
		}
		set
		{
			GetOrCreatePoco().Count = value;
		}
	}

	private IItemData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IItemData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IItemData_SetValue());
	}

	public static IItemData Create(Aki.TDConfigMgr.Action.Fb.IItemData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IItemData
		{
			FbInstance = instance
		};
	}

	public static IItemData CreateFromSetValue(IItemData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IItemData
		{
			PocoInterface = value
		};
	}

	public IItemData_SetValue ToSetValue()
	{
		return new IItemData_SetValue
		{
			ItemId = ItemId,
			Count = Count
		};
	}
}
