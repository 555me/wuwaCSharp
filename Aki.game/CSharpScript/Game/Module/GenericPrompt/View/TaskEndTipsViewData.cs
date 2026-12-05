using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.GenericPrompt.View;

public class TaskEndTipsViewData : UiViewData
{
	public EQuestCommonTipType QuestType;

	public string TipTextKey = "";

	public int? Duration;
}
