using System.Collections.Generic;

public class VersionPreheatQuestDetailRewardData
{
	public required string QuestContentTextId;

	public required List<TItem> ItemListData;

	public bool IsReceived;

	public required TVersionPreheatQuestDetailClickFunc ClickFunc;

	public int ClickPassData;
}
