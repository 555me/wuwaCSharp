using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventOpenChapterUi : LevelEventBase
{
	public LevelEventOpenChapterUi(int id)
		: base(id)
	{
	}

	protected override void ExecuteInGm(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		FinishExecute(value: true);
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		PromptQuestChapterUI val = (PromptQuestChapterUI)(object)((inParams is PromptQuestChapterUI) ? inParams : null);
		if (val == null)
		{
			return;
		}
		int? num = null;
		if (val.QuestId.HasValue)
		{
			num = val.QuestId;
		}
		else
		{
			switch (context.Type)
			{
			case EGeneralContextType.Quest:
				num = (context as QuestContext).QuestId;
				break;
			case EGeneralContextType.GeneralLogicTree:
				num = (context as GeneralLogicTreeContext).TreeConfigId;
				break;
			}
		}
		if (!num.HasValue)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)19, "非任务系统不可使用章节提示事件", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			GeneralLogicTreeUtil.Instance.OpenQuestChapterView(val, num.Value);
		}
	}
}
