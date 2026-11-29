using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IItemObtain : IShowUi
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IItemObtain Instance;

	private List<int>? _ItemIdsCache;

	private bool _ItemIdsInited;

	public override EShowUiType Type => (EShowUiType)Instance.Type;

	public virtual List<int>? ItemIds
	{
		get
		{
			if (_ItemIdsInited)
			{
				return _ItemIdsCache;
			}
			_ItemIdsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int itemIdsLength = Instance.ItemIdsLength;
			_ItemIdsCache = new List<int>(itemIdsLength);
			for (int i = 0; i < itemIdsLength; i++)
			{
				_ItemIdsCache.Add(Instance.ItemIds(i));
			}
			return _ItemIdsCache;
		}
	}

	public static IItemObtain Create(Aki.UniverseEditor.Interface.Fbs.Quest.IItemObtain? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IItemObtain
		{
			Instance = instance.Value
		};
	}
}
