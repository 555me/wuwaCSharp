using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Roguelike;

public class RogueInfoViewModel
{
	public bool ShowCurrency = true;

	public ERogueInfoViewPage DefaultPage;

	private RoguelikeInfo RogueInfoInternal;

	public RoguelikeInfo RogueInfo => RogueInfoInternal;

	public RogueGainEntry RoleEntry => RogueInfoInternal.RoleEntry;

	public RogueGainEntry? PhantomEntry => RogueInfoInternal.PhantomEntry;

	public List<RogueGainEntry> BuffEntryList => RogueInfoInternal.BuffEntryList;

	public List<RogueGainEntry> SpecialEntryList => RogueInfoInternal.SpecialEntryList;

	public RogueInfoViewModel(RoguelikeInfo rogueInfoInternal)
	{
		RogueInfoInternal = rogueInfoInternal;
	}

	public List<ElementInfo> GetElementInfoList()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		List<ElementInfo> list = new List<ElementInfo>();
		RogueParam value = RoguelikeModel.Instance.GetParamConfigBySeasonId().Value;
		int[] array = value.ElementList();
		foreach (int num in array)
		{
			int count = (RogueInfoInternal.ElementDict.ContainsKey(num) ? RogueInfoInternal.ElementDict[num] : 0);
			list.Add(new ElementInfo(num, count));
		}
		return list;
	}

	public bool IsBuffEntryEmpty()
	{
		return BuffEntryList.Count <= 0;
	}

	public bool IsSpecialEntryEmpty()
	{
		return SpecialEntryList.Count <= 0;
	}

	public List<AttrListScrollData> GetAttrList()
	{
		return RogueInfoInternal.GetShowAttrList();
	}
}
