using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;

public class RedDotQuestViewTab : RedDotBase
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
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		foreach (QuestType item in QuestNewConfig.Instance.GetQuesTypesByMainType(uId))
		{
			QuestType current = item;
			List<Quest> questsByType = QuestNewModel.Instance.GetQuestsByType(current.Id);
			if (questsByType == null)
			{
				continue;
			}
			foreach (Quest item2 in questsByType)
			{
				if (item2.CanShowInUiPanel() && QuestNewModel.Instance.CheckQuestRedDotDataState(item2.Id) == true)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("mainTypeId", uId);
					buffer[1] = ("questId", item2.Id);
					instance.Info((ELogModule)104, (ELogAuthor)19, "RedDotQuestViewTab：任务红点显示", (ReadOnlySpan<(string, object)>)buffer);
					return true;
				}
			}
		}
		return false;
	}

	protected override bool IsMultiple()
	{
		return true;
	}

	protected override bool IsAllEventParamAsUId()
	{
		return false;
	}
}
