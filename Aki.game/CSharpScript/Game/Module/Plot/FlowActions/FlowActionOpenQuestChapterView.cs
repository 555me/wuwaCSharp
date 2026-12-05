using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionOpenQuestChapterView : FlowActionBase
{
	protected override void OnExecute()
	{
		ActionParams val = ActionInfo.Params;
		PromptQuestChapterUI val2 = (PromptQuestChapterUI)(object)((val is PromptQuestChapterUI) ? val : null);
		if (val2 == null)
		{
			return;
		}
		GeneralContext context = Context.Context;
		int? num = null;
		if (val2.QuestId.HasValue)
		{
			num = val2.QuestId;
		}
		else
		{
			switch (context.Type)
			{
			case EGeneralContextType.Quest:
				num = (context as QuestContext)?.QuestId;
				break;
			case EGeneralContextType.GeneralLogicTree:
				num = (context as GeneralLogicTreeContext)?.TreeConfigId;
				break;
			}
		}
		if (!num.HasValue)
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)19, "非任务系统不可使用章节提示事件", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			GeneralLogicTreeUtil.Instance.OpenQuestChapterView(val2, num.Value, OnCloseView);
		}
	}

	private void OnCloseView()
	{
		FinishExecute(isSuccess: true);
	}
}
