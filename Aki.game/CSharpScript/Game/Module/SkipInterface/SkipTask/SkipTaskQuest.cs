using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipTaskQuest : global::SkipTask
{
	private const string DEFAULT_PARAM = "0";

	protected override void OnRun(params object?[] data)
	{
		object obj = data[0];
		string text = ((data.Length > 1) ? ((string)data[1]) : null);
		int num = 0;
		if (obj is int num2)
		{
			num = num2;
		}
		else if (obj is string text2)
		{
			num = ((!string.IsNullOrEmpty(text2)) ? int.Parse(text2) : 0);
		}
		bool flag = false;
		if (num != 0)
		{
			Quest quest = QuestNewModel.Instance.GetQuest(num);
			if (quest != null && quest.CanShowInUiPanel())
			{
				flag = true;
			}
		}
		UiManager.Instance.OpenView(EUiViewName.QuestView, num);
		if (!flag && text != "0")
		{
			ScrollingTipsController.Instance.ShowTipsByTextId(text);
		}
		Finish();
	}
}
