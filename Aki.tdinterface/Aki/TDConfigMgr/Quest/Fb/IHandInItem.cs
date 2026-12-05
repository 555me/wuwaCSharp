using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IHandInItem
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IHandInItem Instance;

	private List<int> _ItemIdsCache;

	private bool _ItemIdsInited;

	public virtual EHandInItemType HandInType => (EHandInItemType)Instance.HandInType;

	public virtual List<int> ItemIds
	{
		get
		{
			if (_ItemIdsInited)
			{
				return _ItemIdsCache;
			}
			_ItemIdsInited = true;
			int itemIdsLength = Instance.ItemIdsLength;
			_ItemIdsCache = new List<int>(itemIdsLength);
			for (int i = 0; i < itemIdsLength; i++)
			{
				_ItemIdsCache.Add(Instance.ItemIds(i));
			}
			return _ItemIdsCache;
		}
	}

	public virtual int Count => Instance.Count;

	public static IHandInItem Create(Aki.UniverseEditor.Interface.Fbs.Quest.IHandInItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHandInItem
		{
			Instance = instance.Value
		};
	}
}
