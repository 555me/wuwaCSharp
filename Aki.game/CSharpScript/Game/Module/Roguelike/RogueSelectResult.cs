using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Roguelike;

public class RogueSelectResult
{
	public RogueGainEntry NewRogueGainEntry;

	public RogueGainEntry? OldRogueGainEntry;

	public RogueGainEntry? SelectRogueGainEntry;

	public RogueGainEntry? ExtraRogueGainEntry;

	public bool IsShowCommon;

	public Action? CallBack;

	public RogueSelectResult(RogueGainEntry newRogueGainEntry, RogueGainEntry? oldRogueGainEntry, RogueGainEntry? selectRogueGainEntry, bool isShowCommon = false)
	{
		NewRogueGainEntry = newRogueGainEntry;
		OldRogueGainEntry = oldRogueGainEntry;
		SelectRogueGainEntry = selectRogueGainEntry;
		IsShowCommon = isShowCommon;
	}

	public HashSet<long> GetNewUnlockAffixEntry()
	{
		HashSet<long> hashSet = new HashSet<long>();
		List<AffixEntry> affixEntryList = NewRogueGainEntry.AffixEntryList;
		List<AffixEntry> affixEntryList2 = OldRogueGainEntry.AffixEntryList;
		if (affixEntryList != null && affixEntryList2 != null)
		{
			int num = Math.Min(affixEntryList.Count, affixEntryList2.Count);
			for (int i = 0; i < num; i++)
			{
				AffixEntry affixEntry = affixEntryList[i];
				AffixEntry affixEntry2 = affixEntryList2[i];
				if (affixEntry.IsUnlock == true && affixEntry2.IsUnlock != true)
				{
					hashSet.Add(affixEntry.Id.Value);
				}
			}
		}
		return hashSet;
	}
}
