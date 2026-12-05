using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipToFloroRanchWeekly : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		UiManager.Instance.OpenView(EUiViewName.FloroRanchWeeklyMainView);
		Finish();
	}
}
