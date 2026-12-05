using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class HonamiStoryGetItem : ActionParams
{
	private IHonamiStoryGetItem Instance;

	private List<int> _ItemIdCache;

	private bool _ItemIdInited;

	public virtual int ActivityId => Instance.ActivityId;

	public virtual List<int> ItemId
	{
		get
		{
			if (_ItemIdInited)
			{
				return _ItemIdCache;
			}
			_ItemIdInited = true;
			int itemIdLength = Instance.ItemIdLength;
			_ItemIdCache = new List<int>(itemIdLength);
			for (int i = 0; i < itemIdLength; i++)
			{
				_ItemIdCache.Add(Instance.ItemId(i));
			}
			return _ItemIdCache;
		}
	}

	public static HonamiStoryGetItem Create(IHonamiStoryGetItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new HonamiStoryGetItem
		{
			Instance = instance.Value
		};
	}
}
