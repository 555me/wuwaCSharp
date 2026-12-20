using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipToMechaDiyPreview : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		if (UiManager.Instance.IsViewShow(EUiViewName.ItemTipsView))
		{
			UiManager.Instance.CloseView(EUiViewName.ItemTipsView);
		}
		int num = Convert.ToInt32(data[0]);
		ShopMechaSkinData item = ShopMechaSkinData.CreateForPreview(new List<TItem>
		{
			new TItem(new InventoryDefine.GetItemData(num, 0), 1)
		});
		MechaSkinBuyDetailViewData mechaSkinBuyDetailViewData = MechaSkinBuyDetailViewData.Create(new List<ShopMechaSkinData> { item });
		mechaSkinBuyDetailViewData.SetIndex(0);
		mechaSkinBuyDetailViewData.SetPreviewTitle("MechaSkinShopTitle_Text");
		OnClickRecommendMechaSkinButtonLogEvent onClickRecommendMechaSkinButtonLogEvent = new OnClickRecommendMechaSkinButtonLogEvent();
		onClickRecommendMechaSkinButtonLogEvent.i_operation_type = 2;
		onClickRecommendMechaSkinButtonLogEvent.i_item_id = num;
		LogReportController.Instance.LogReport(onClickRecommendMechaSkinButtonLogEvent);
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.MechaSkinBuyDetailView);
		if (viewByName is MechaSkinBuyDetailView mechaSkinBuyDetailView && viewByName.IsShow)
		{
			if (UiManager.Instance.IsViewOpen(EUiViewName.PayRewardView))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("OrnamentUiText_08");
				Finish();
				return;
			}
			mechaSkinBuyDetailView.EnterItemPreview(mechaSkinBuyDetailViewData);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.MechaSkinBuyDetailView, mechaSkinBuyDetailViewData);
		}
		Finish();
	}
}
