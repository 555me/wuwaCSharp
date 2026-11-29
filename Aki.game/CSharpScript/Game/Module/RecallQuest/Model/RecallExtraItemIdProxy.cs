using System;

namespace CSharpScript.Game.Module.RecallQuest.Model;

public class RecallExtraItemIdProxy : IExtraItemIdProxy
{
	private int CurrentItemId;

	public int GetExtraItemId()
	{
		return CurrentItemId;
	}

	public int? GetExtraItemIdReplaceOverride()
	{
		return CurrentItemId;
	}

	public void SetExtraItemId(int itemId, Action<bool>? callback = null)
	{
		bool flag = CurrentItemId != itemId;
		CurrentItemId = itemId;
		if (flag)
		{
			RecallQuestController.Instance.SendRecallExploreSkillRouletteSet(itemId, callback);
		}
	}

	public void ApplyServerSnapshot(int itemId)
	{
		CurrentItemId = itemId;
		RouletteController.Instance.TrySetExtraItemIdForReplace(itemId);
	}
}
