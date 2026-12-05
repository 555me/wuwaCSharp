using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipTaskPayShopToSpecifyTab : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		string s = (string)data[0];
		string s2 = (string)data[1];
		if (data.Length > 2)
		{
			_ = (string)data[2];
		}
		Finish();
		if (UiManager.Instance.IsViewShow(EUiViewName.PayShopRootView))
		{
			GenericPromptController.Instance.ShowPromptByCode("IsInView");
			return;
		}
		PayShopViewData payShopViewData = new PayShopViewData();
		payShopViewData.PayShopId = (PayShopDefine.EPayShopTabType)int.Parse(s);
		payShopViewData.SwitchId = int.Parse(s2);
		PayShopController.Instance.OpenPayShopView(payShopViewData);
	}
}
