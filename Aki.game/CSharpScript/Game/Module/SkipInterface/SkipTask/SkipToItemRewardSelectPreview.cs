using System;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipToItemRewardSelectPreview : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		if (UiManager.Instance.IsViewShow(EUiViewName.ItemTipsView))
		{
			UiManager.Instance.CloseView(EUiViewName.ItemTipsView);
		}
		int num = Convert.ToInt32(data[0]);
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(num);
		if (itemConfigData == null || !itemConfigData.Parameters.TryGetValue(2, out var value))
		{
			Log.Instance.Error((ELogModule)53, (ELogAuthor)28, "自选道具预览:未找到礼包id", new ReadOnlySpan<(string, object)>(("ItemId", (object)num)));
			Finish();
			return;
		}
		UiManager.Instance.OpenView(EUiViewName.ItemRewardSelectView, new ItemRewardSelectViewOpenParam
		{
			GiftPackageId = value,
			IsPreview = true
		});
		Finish();
	}
}
