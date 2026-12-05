using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IHandInItem
{
	protected Aki.TDConfigMgr.Quest.Fb.IHandInItem? FbInstance;

	protected IHandInItem_SetValue? PocoInterface;

	public virtual EHandInItemType HandInType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HandInType;
			}
			if (PocoInterface == null)
			{
				return EHandInItemType.ItemIds;
			}
			return PocoInterface.HandInType;
		}
		set
		{
			GetOrCreatePoco().HandInType = value;
		}
	}

	public virtual List<int> ItemIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ItemIds;
			}
			return PocoInterface?.ItemIds;
		}
		set
		{
			GetOrCreatePoco().ItemIds = value;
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

	private IHandInItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHandInItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHandInItem_SetValue());
	}

	public static IHandInItem Create(Aki.TDConfigMgr.Quest.Fb.IHandInItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHandInItem
		{
			FbInstance = instance
		};
	}

	public static IHandInItem CreateFromSetValue(IHandInItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHandInItem
		{
			PocoInterface = value
		};
	}

	public IHandInItem_SetValue ToSetValue()
	{
		return new IHandInItem_SetValue
		{
			HandInType = HandInType,
			ItemIds = ItemIds,
			Count = Count
		};
	}
}
