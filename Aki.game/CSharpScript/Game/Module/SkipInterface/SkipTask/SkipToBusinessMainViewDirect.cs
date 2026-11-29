using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipToBusinessMainViewDirect : SkipToMoonChasingBase
{
	protected override void OnRun(params object?[] data)
	{
		string s = (string)data[0];
		if (!CheckMainViewOpen())
		{
			SkipToMap(int.Parse(s));
			return;
		}
		if (UiManager.Instance.IsViewShow(EUiViewName.ItemTipsView))
		{
			UiManager.Instance.CloseView(EUiViewName.ItemTipsView);
		}
		if (!UiManager.Instance.IsViewOpen(EUiViewName.BusinessMainView))
		{
			MoonChasingController.Instance.OpenBusinessMainView();
		}
	}
}
