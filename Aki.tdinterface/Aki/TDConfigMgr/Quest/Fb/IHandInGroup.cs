using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IHandInGroup : IHandInItem
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IHandInGroup Instance;

	private List<int> _ItemIdsCache;

	private bool _ItemIdsInited;

	private IHandInItemRange? _ChoiceRangeCache;

	private bool _ChoiceRangeInited;

	public override EHandInItemType HandInType => (EHandInItemType)Instance.HandInType;

	public override List<int> ItemIds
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

	public override int Count => Instance.Count;

	public virtual int Slot => Instance.Slot;

	public virtual IHandInItemRange? ChoiceRange
	{
		get
		{
			if (_ChoiceRangeInited)
			{
				return _ChoiceRangeCache;
			}
			_ChoiceRangeInited = true;
			_ChoiceRangeCache = IHandInItemRange.Create(Instance.ChoiceRange);
			return _ChoiceRangeCache;
		}
	}

	public static IHandInGroup Create(Aki.UniverseEditor.Interface.Fbs.Quest.IHandInGroup? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHandInGroup
		{
			Instance = instance.Value
		};
	}
}
