using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class RedDotFunctionViewQuestBtn : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.OnQuestRedDotStateChange, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnQuestRedDotStateChange, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		foreach (KeyValuePair<int, bool> allRedDotDatum in QuestNewModel.Instance.GetAllRedDotData())
		{
			int key = allRedDotDatum.Key;
			Quest quest = QuestNewModel.Instance.GetQuest(key);
			if (quest != null && quest.CanShowInUiPanel())
			{
				return true;
			}
		}
		return false;
	}

	protected override bool IsAllEventParamAsUId()
	{
		return false;
	}
}
