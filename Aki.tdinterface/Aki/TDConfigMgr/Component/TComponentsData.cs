using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class TComponentsData
{
	private Aki.TDConfigMgr.Component.Fb.TComponentsData FbInstance;

	private List<TComponentData> _ItemsCache;

	private bool _ItemsInited;

	public virtual List<TComponentData> Items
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
				List<Aki.TDConfigMgr.Component.Fb.TComponentData> items = FbInstance.Items;
				if (items != null)
				{
					_ItemsCache = new List<TComponentData>(items.Count);
					for (int i = 0; i < items.Count; i++)
					{
						_ItemsCache.Add(TComponentData.Create(items[i]));
					}
				}
			}
			return _ItemsCache;
		}
	}

	public static TComponentsData Create(Aki.TDConfigMgr.Component.Fb.TComponentsData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TComponentsData
		{
			FbInstance = instance
		};
	}
}
