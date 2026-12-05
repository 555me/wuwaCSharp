using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Item.Data;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipToInventoryGiftView : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		_ = (string)data[0];
		_ = (string)data[1];
		_ = (string)data[2];
		int num = ((data.Length > 3 && data[3] != null) ? ((int)data[3]) : 0);
		if (UiManager.Instance.IsViewShow(EUiViewName.InventoryGiftView))
		{
			GenericPromptController.Instance.ShowPromptByCode("IsInView");
			return;
		}
		if (!ConfigItemAccessedPathById.GetConfig(num, true).HasValue)
		{
			Finish();
			return;
		}
		bool flag = false;
		List<int> giftItemGroupById = ItemAccessedFromGiftPathConfig.Instance.GetGiftItemGroupById(num);
		int? itemNeedCount = InventoryModel.Instance.GetItemNeedCount();
		foreach (int item in giftItemGroupById)
		{
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(item);
			if (itemCountByConfigId <= 0)
			{
				continue;
			}
			int giftInnerCount = GetGiftInnerCount(item, num);
			int val = 1;
			if (itemNeedCount.HasValue && itemNeedCount.Value > 0 && giftInnerCount > 0)
			{
				val = (int)Math.Ceiling((double)itemNeedCount.Value / (double)giftInnerCount);
			}
			val = Math.Min(val, itemCountByConfigId);
			if (InventoryController.Instance.TryUseGiftItemWithSelectedItem(item, num, val))
			{
				flag = true;
				if (UiManager.Instance.IsViewShow(EUiViewName.ItemTipsView))
				{
					UiManager.Instance.CloseView(EUiViewName.ItemTipsView);
				}
				break;
			}
		}
		if (!flag)
		{
			ShowUnMatchTips();
		}
		InventoryModel.Instance.SetItemNeedCount(null);
		Finish();
	}

	private void ShowUnMatchTips()
	{
		ScrollingTipsController.Instance.ShowTipsByTextId("InventoryToGift_GiftNotFound");
	}

	private int GetGiftInnerCount(int giftItemId, int targetItemId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ItemConfig.Instance.GetConfig(giftItemId);
		if (!config.HasValue)
		{
			return 0;
		}
		ItemInfo value = config.Value;
		Dictionary<int, int> dictionary = value.Parameters();
		if (dictionary == null || dictionary.Count == 0)
		{
			return 0;
		}
		int id = 0;
		using (Dictionary<int, int>.ValueCollection.Enumerator enumerator = dictionary.Values.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				id = enumerator.Current;
			}
		}
		Nullable giftPackageConfig = GiftPackageConfig.Instance.GetGiftPackageConfig(id);
		if (giftPackageConfig.HasValue)
		{
			GiftPackage value2 = giftPackageConfig.Value;
			if (value2.Content() != null)
			{
				value2 = giftPackageConfig.Value;
				if (value2.Content().TryGetValue(targetItemId, out var value3))
				{
					return value3;
				}
				return 0;
			}
		}
		return 0;
	}
}
