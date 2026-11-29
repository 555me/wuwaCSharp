using CSharpScript.Game.Module.QuestMultiLine;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipToQuestMultiLineView : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Finish();
		if (!UiManager.Instance.IsViewOpen(EUiViewName.QuestMultiLineView))
		{
			QuestMultiLineController.Instance.OpenQuestMultiLineView();
		}
	}
}
