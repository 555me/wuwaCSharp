using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class FixGetItem : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.FixGetItem? FbInstance;

	protected FixGetItem_SetValue? PocoInterface;

	private List<IItemData> _ItemsCache;

	private bool _ItemsInited;

	public virtual List<IItemData> Items
	{
		get
		{
			if (_ItemsInited)
			{
				return _ItemsCache;
			}
			_ItemsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IItemData> items = FbInstance.Items;
				if (items != null)
				{
					_ItemsCache = new List<IItemData>(items.Count);
					for (int i = 0; i < items.Count; i++)
					{
						_ItemsCache.Add(IItemData.Create(items[i]));
					}
				}
			}
			else
			{
				_ItemsCache = PocoInterface?.Items;
			}
			return _ItemsCache;
		}
		set
		{
			GetOrCreatePoco().Items = value;
			_ItemsInited = false;
		}
	}

	private FixGetItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("FixGetItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new FixGetItem_SetValue());
	}

	public static FixGetItem Create(Aki.TDConfigMgr.Action.Fb.FixGetItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new FixGetItem
		{
			FbInstance = instance
		};
	}

	public static FixGetItem CreateFromSetValue(FixGetItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new FixGetItem
		{
			PocoInterface = value
		};
	}

	public FixGetItem_SetValue ToSetValue()
	{
		return new FixGetItem_SetValue
		{
			Items = Items
		};
	}
}
