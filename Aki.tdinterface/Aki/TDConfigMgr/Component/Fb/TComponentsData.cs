using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class TComponentsData
{
	private Aki.UniverseEditor.Interface.Fbs.Component.TComponentsData Instance;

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
			int itemsLength = Instance.ItemsLength;
			_ItemsCache = new List<TComponentData>(itemsLength);
			for (int i = 0; i < itemsLength; i++)
			{
				_ItemsCache.Add(TComponentData.Create(Instance.Items(i)));
			}
			return _ItemsCache;
		}
	}

	public static TComponentsData Create(Aki.UniverseEditor.Interface.Fbs.Component.TComponentsData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TComponentsData
		{
			Instance = instance.Value
		};
	}
}
