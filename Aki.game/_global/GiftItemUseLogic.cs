using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;

public class GiftItemUseLogic : ItemUseLogicBase
{
	public override bool CheckUseCondition(int itemId, int num)
	{
		return InventoryModel.Instance.GetCommonItemData(itemId) != null;
	}

	public override void OnUse(int itemId, int num)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected I4, but got Unknown
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(itemId);
		if (!itemConfig.HasValue)
		{
			return;
		}
		ItemInfo value = itemConfig.Value;
		if (!value.Parameters().TryGetValue(2, out var value2))
		{
			value = itemConfig.Value;
			if (!value.Parameters().ContainsKey(4))
			{
				Log.Instance.Error((ELogModule)51, (ELogAuthor)109, "礼包道具未配置开启方式", new ReadOnlySpan<(string, object)>(("ItemId", (object)itemId)));
			}
			return;
		}
		Nullable giftPackageConfig = GiftPackageConfig.Instance.GetGiftPackageConfig(value2);
		if (!giftPackageConfig.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ItemId", itemId);
			buffer[1] = ("GiftId", value2);
			instance.Error((ELogModule)51, (ELogAuthor)109, "礼包道具查不到礼包配置", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		GiftPackage value3 = giftPackageConfig.Value;
		GiftType type = value3.Type;
		switch ((int)type)
		{
		case 5:
			UseTotalTopUpRoleGift(itemId);
			return;
		case 6:
			UseResonantChainOptionalGift(itemId, value2);
			return;
		case 1:
			InventoryGiftController.Instance.SendGiftPackPreviewRequest(itemId, giftPackageConfig.Value, null);
			return;
		case 0:
		case 2:
		case 3:
		case 4:
			UseCommonGift(itemId);
			return;
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
		buffer2[0] = ("ItemId", itemId);
		buffer2[1] = ("GiftId", value2);
		ref(string, object) reference = ref buffer2[2];
		value3 = giftPackageConfig.Value;
		reference = ("GiftType", value3.Type);
		instance2.Error((ELogModule)51, (ELogAuthor)109, "礼包类型无对应使用逻辑", (ReadOnlySpan<(string, object)>)buffer2);
	}

	private void UseTotalTopUpRoleGift(int itemId)
	{
		TotalTopUpRolePackageData totalTopUpRolePackageData = TotalTopUpRolePackageData.TryParsePackageData(itemId);
		if (totalTopUpRolePackageData != null)
		{
			TotalTopUpPickRoleViewModel totalTopUpPickRoleViewModel = new TotalTopUpPickRoleViewModel();
			totalTopUpPickRoleViewModel.LoadFromGiftPackageInBag(totalTopUpRolePackageData);
			UiManager.Instance.OpenView(EUiViewName.TotalTopUpPickRoleRewardView, totalTopUpPickRoleViewModel);
		}
	}

	private void UseResonantChainOptionalGift(int itemId, int giftId)
	{
		ItemRewardSelectViewOpenParam itemRewardSelectViewOpenParam = new ItemRewardSelectViewOpenParam();
		itemRewardSelectViewOpenParam.GiftPackageId = giftId;
		itemRewardSelectViewOpenParam.OnSelectItemCallBack = (int index, int selectItem) =>
		{
			InventoryGiftController.Instance.SendItemGiftUseRequest(itemId, 1, new int[1] { selectItem });
		};
		UiManager.Instance.OpenView(EUiViewName.ItemRewardSelectView, itemRewardSelectViewOpenParam);
	}

	private void UseCommonGift(int itemId)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(itemId);
		if (itemCountByConfigId <= 1)
		{
			InventoryGiftController.Instance.SendItemGiftUseRequest(itemId, 1, null);
			return;
		}
		Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(itemId);
		if (itemConfig.HasValue)
		{
			ItemInfo value = itemConfig.Value;
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null);
			List<TItem> list = new List<TItem>();
			value = itemConfig.Value;
			list.Add(new TItem(new InventoryDefine.GetItemData(value.Id, 0), itemCountByConfigId));
			List<TItem> itemData = list;
			AcquireData acquireData = new AcquireData();
			acquireData.SetAcquireViewType(EAcquireViewType.SelectAmount);
			acquireData.SetAmount(1);
			acquireData.SetMaxAmount(itemCountByConfigId);
			acquireData.SetRemainItemCount(itemCountByConfigId);
			acquireData.SetItemData(itemData);
			acquireData.SetNameText(localTextNew);
			acquireData.SetConfigId(itemId);
			acquireData.SetRightButtonFunction(() =>
			{
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				OnClickedUseMultiGift(itemId, acquireData.GetAmount());
				return default;
			});
			InventoryGiftController.Instance.ShowAcquireView(acquireData);
		}
	}

	private static void OnClickedUseMultiGift(int itemConfigId, int count)
	{
		if (count > 0)
		{
			InventoryGiftController.Instance.SendItemGiftUseRequest(itemConfigId, count, null);
		}
		else
		{
			ScrollingTipsController.Instance.ShowTipsById("NotEnoughItem");
		}
	}
}
