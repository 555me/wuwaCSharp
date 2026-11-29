using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class GetItem : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.GetItem? FbInstance;

	protected GetItem_SetValue? PocoInterface;

	private List<IItemData> _ItemsCache;

	private bool _ItemsInited;

	private IItemGetUiConfigSpecialQuest _UiConfigCache;

	private bool _UiConfigInited;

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

	public virtual EItemGetUiType? UiType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UiType;
			}
			return PocoInterface?.UiType;
		}
		set
		{
			GetOrCreatePoco().UiType = value;
		}
	}

	public virtual IItemGetUiConfigSpecialQuest? UiConfig
	{
		get
		{
			if (_UiConfigInited)
			{
				return _UiConfigCache;
			}
			_UiConfigInited = true;
			if (FbInstance != null)
			{
				_UiConfigCache = IItemGetUiConfigSpecialQuest.Create(FbInstance.UiConfig);
			}
			else
			{
				_UiConfigCache = PocoInterface?.UiConfig;
			}
			return _UiConfigCache;
		}
		set
		{
			GetOrCreatePoco().UiConfig = value;
			_UiConfigInited = false;
		}
	}

	private GetItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("GetItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new GetItem_SetValue());
	}

	public static GetItem Create(Aki.TDConfigMgr.Action.Fb.GetItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new GetItem
		{
			FbInstance = instance
		};
	}

	public static GetItem CreateFromSetValue(GetItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new GetItem
		{
			PocoInterface = value
		};
	}

	public GetItem_SetValue ToSetValue()
	{
		return new GetItem_SetValue
		{
			Items = Items,
			UiType = UiType,
			UiConfig = UiConfig
		};
	}
}
