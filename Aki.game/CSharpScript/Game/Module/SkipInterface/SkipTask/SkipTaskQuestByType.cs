using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipTaskQuestByType : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		int num = int.Parse((string)data[0]);
		if (num < 0)
		{
			UiManager.Instance.OpenView(EUiViewName.QuestView);
			return;
		}
		int? num2 = QuestNewModel.Instance.GetFirstShowQuestByType(num)?.Id;
		UiManager.Instance.OpenView(EUiViewName.QuestView, num2);
		Finish();
	}
}
