using Aki.Config;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipTaskPayShop : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		_ = (string)data[0];
		_ = (string)data[1];
		string goodIdString = ((data.Length > 2) ? ((string)data[2]) : null);
		Finish();
		if (UiManager.Instance.IsViewShow(EUiViewName.PayShopRootView))
		{
			GenericPromptController.Instance.ShowPromptByCode("IsInView");
			return;
		}
		PayShopViewData payShopViewData = new PayShopViewData();
		payShopViewData.PayShopId = PayShopDefine.EPayShopTabType.ExchangeEntry;
		PayShopController.Instance.OpenPayShopView(payShopViewData, (bool success, int viewId) =>
		{
			if (success)
			{
				if (!UiManager.Instance.IsViewOpen(EUiViewName.PayShopRootView))
				{
					Finish();
				}
				else if (StringUtils.IsEmpty(goodIdString) || (goodIdString != null && int.Parse(goodIdString) == 0))
				{
					ItemTipsData currentItemTipsData = ItemTipsModel.Instance.GetCurrentItemTipsData();
					if (currentItemTipsData == null)
					{
						Finish();
					}
					else
					{
						PayShopGoods goodsInTab = PayShopModel.Instance.GetGoodsInTab(PayShopDefine.EPayShopTabType.ExchangeEntry, currentItemTipsData.ConfigId);
						if (goodsInTab == null)
						{
							ScrollingTipsController.Instance.ShowTipsByText(ConfigMultiTextLang.GetLocalTextNew("Shop_UnableBuy_Desc01", (string)null));
							Finish();
						}
						else
						{
							PayShopController.Instance.OpenExchangePopView(goodsInTab.GetGoodsId());
						}
					}
				}
				else
				{
					PayShopController.Instance.OpenExchangePopView(int.Parse(goodIdString));
				}
			}
		});
	}
}
