using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IProbabilityRefreshGroup
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IProbabilityRefreshGroup Instance;

	private List<IProbabilityRefreshItem> _RefreshItemsCache;

	private bool _RefreshItemsInited;

	public virtual string? CheckOccupation => Instance.CheckOccupation;

	public virtual List<IProbabilityRefreshItem> RefreshItems
	{
		get
		{
			if (_RefreshItemsInited)
			{
				return _RefreshItemsCache;
			}
			_RefreshItemsInited = true;
			int refreshItemsLength = Instance.RefreshItemsLength;
			_RefreshItemsCache = new List<IProbabilityRefreshItem>(refreshItemsLength);
			for (int i = 0; i < refreshItemsLength; i++)
			{
				_RefreshItemsCache.Add(IProbabilityRefreshItem.Create(Instance.RefreshItems(i)));
			}
			return _RefreshItemsCache;
		}
	}

	public static IProbabilityRefreshGroup Create(Aki.UniverseEditor.Interface.Fbs.Component.IProbabilityRefreshGroup? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IProbabilityRefreshGroup
		{
			Instance = instance.Value
		};
	}
}
