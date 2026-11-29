using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class FixGetItem : ActionParams
{
	private IFixGetItem Instance;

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
			int itemsLength = Instance.ItemsLength;
			_ItemsCache = new List<IItemData>(itemsLength);
			for (int i = 0; i < itemsLength; i++)
			{
				_ItemsCache.Add(IItemData.Create(Instance.Items(i)));
			}
			return _ItemsCache;
		}
	}

	public static FixGetItem Create(IFixGetItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new FixGetItem
		{
			Instance = instance.Value
		};
	}
}
