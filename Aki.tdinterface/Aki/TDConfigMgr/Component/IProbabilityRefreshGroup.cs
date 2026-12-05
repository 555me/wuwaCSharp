using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IProbabilityRefreshGroup
{
	protected Aki.TDConfigMgr.Component.Fb.IProbabilityRefreshGroup? FbInstance;

	protected IProbabilityRefreshGroup_SetValue? PocoInterface;

	private List<IProbabilityRefreshItem> _RefreshItemsCache;

	private bool _RefreshItemsInited;

	public virtual string? CheckOccupation
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CheckOccupation;
			}
			return PocoInterface?.CheckOccupation;
		}
		set
		{
			GetOrCreatePoco().CheckOccupation = value;
		}
	}

	public virtual List<IProbabilityRefreshItem> RefreshItems
	{
		get
		{
			if (_RefreshItemsInited)
			{
				return _RefreshItemsCache;
			}
			_RefreshItemsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IProbabilityRefreshItem> refreshItems = FbInstance.RefreshItems;
				if (refreshItems != null)
				{
					_RefreshItemsCache = new List<IProbabilityRefreshItem>(refreshItems.Count);
					for (int i = 0; i < refreshItems.Count; i++)
					{
						_RefreshItemsCache.Add(IProbabilityRefreshItem.Create(refreshItems[i]));
					}
				}
			}
			else
			{
				_RefreshItemsCache = PocoInterface?.RefreshItems;
			}
			return _RefreshItemsCache;
		}
		set
		{
			GetOrCreatePoco().RefreshItems = value;
			_RefreshItemsInited = false;
		}
	}

	private IProbabilityRefreshGroup_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IProbabilityRefreshGroup 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IProbabilityRefreshGroup_SetValue());
	}

	public static IProbabilityRefreshGroup Create(Aki.TDConfigMgr.Component.Fb.IProbabilityRefreshGroup? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IProbabilityRefreshGroup
		{
			FbInstance = instance
		};
	}

	public static IProbabilityRefreshGroup CreateFromSetValue(IProbabilityRefreshGroup_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IProbabilityRefreshGroup
		{
			PocoInterface = value
		};
	}

	public IProbabilityRefreshGroup_SetValue ToSetValue()
	{
		return new IProbabilityRefreshGroup_SetValue
		{
			CheckOccupation = CheckOccupation,
			RefreshItems = RefreshItems
		};
	}
}
