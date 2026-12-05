using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class RedDotBattleViewQuestBtn : RedDotBase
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
		Dictionary<int, bool> allRedDotData = QuestNewModel.Instance.GetAllRedDotData();
		Log instance = Log.Instance;
		(string, object) reference = ("红点数据量", allRedDotData?.Count);
		instance.Info((ELogModule)104, (ELogAuthor)19, "开始检测主界面任务红点", new ReadOnlySpan<(string, object)>(in reference));
		foreach (KeyValuePair<int, bool> item in allRedDotData)
		{
			int key = item.Key;
			Quest quest = QuestNewModel.Instance.GetQuest(key);
			if (quest != null && quest.CanShowInUiPanel())
			{
				Log.Instance.Info((ELogModule)104, (ELogAuthor)19, "主界面任务红点", new ReadOnlySpan<(string, object)>(("红点任务", (object)quest.Id)));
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
