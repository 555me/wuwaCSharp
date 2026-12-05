using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDestroyItemData : IItemData
{
	protected new Aki.TDConfigMgr.Action.Fb.IDestroyItemData? FbInstance;

	protected new IDestroyItemData_SetValue? PocoInterface;

	public override int ItemId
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

	public override int Count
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

	public virtual bool IsAll
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsAll;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsAll;
		}
		set
		{
			GetOrCreatePoco().IsAll = value;
		}
	}

	private IDestroyItemData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDestroyItemData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDestroyItemData_SetValue());
	}

	public static IDestroyItemData Create(Aki.TDConfigMgr.Action.Fb.IDestroyItemData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDestroyItemData
		{
			FbInstance = instance
		};
	}

	public static IDestroyItemData CreateFromSetValue(IDestroyItemData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDestroyItemData
		{
			PocoInterface = value
		};
	}

	public new IDestroyItemData_SetValue ToSetValue()
	{
		return new IDestroyItemData_SetValue
		{
			ItemId = ItemId,
			Count = Count,
			IsAll = IsAll
		};
	}
}
