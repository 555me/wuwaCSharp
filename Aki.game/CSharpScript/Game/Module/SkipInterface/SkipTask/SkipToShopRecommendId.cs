using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipToShopRecommendId : global::SkipTask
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
		if (UiManager.Instance.IsViewShow(EUiViewName.PayShopRootView) || UiManager.Instance.IsViewShow(EUiViewName.MechaSkinBuyDetailView))
		{
			GenericPromptController.Instance.ShowPromptByCode("IsInView");
			return;
		}
		PayShopViewData payShopViewData = new PayShopViewData();
		payShopViewData.PayShopId = (PayShopDefine.EPayShopTabType)int.Parse(s);
		payShopViewData.RecommendId = int.Parse(s2);
		PayShopController.Instance.OpenPayShopView(payShopViewData);
	}
}
