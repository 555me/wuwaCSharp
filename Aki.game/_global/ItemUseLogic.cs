using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.Cipher;
using CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;
using CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Ui;

public class ItemUseLogic
{
	public static bool TryUseParameterItem(int itemId, int num = 1)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(itemId);
		if (!itemConfig.HasValue)
		{
			return false;
		}
		ItemInfo value = itemConfig.Value;
		if (value.Parameters().Count == 0)
		{
			Log.Instance.Error((ELogModule)53, (ELogAuthor)38, "使用道具失败,使用参数为空", new ReadOnlySpan<(string, object)>(("ItemId", (object)itemId)));
			return false;
		}
		InventoryController.Instance.RequestItemUse(itemId, num);
		return true;
	}

	public static bool TryUseUiPlayItem(int itemId, int num = 1)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between Unknown and I4
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigItemInfoById.GetConfig(itemId, true);
		if (config.HasValue)
		{
			ItemInfo value = config.Value;
			if (value.UiPlayItem)
			{
				Nullable config2 = ConfigUiPlayItemById.GetConfig(itemId, true);
				if (!config2.HasValue)
				{
					return false;
				}
				UiPlayItem value2 = config2.Value;
				ESimpleGameplayType val = ESimpleGameplayTypeExtensions.FromString(value2.Type);
				if ((int)val != 0)
				{
					if ((int)val == 1)
					{
						UiManager instance = UiManager.Instance;
						EUiViewName signalDecodeView = EUiViewName.SignalDecodeView;
						value2 = config2.Value;
						instance.OpenView(signalDecodeView, value2.UiPlayKey);
					}
				}
				else
				{
					CipherController instance2 = CipherController.Instance;
					value2 = config2.Value;
					instance2.OpenCipherView(value2.UiPlayKey);
				}
				return true;
			}
		}
		return false;
	}

	public static bool TryUseBattlePassItem(int itemId, int num = 1)
	{
		if (itemId == BattlePassModel.Instance.PrimaryItemId || itemId == BattlePassModel.Instance.AdvanceItemId)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(BattlePassModel.Instance.GetBattlePassItemConfirmId(itemId));
			confirmBoxDataNew.FunctionMap.Add(2, confirmCallback);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			return true;
		}
		return false;
		void confirmCallback()
		{
			InventoryController.Instance.RequestItemUse(itemId, 1);
		}
	}

	public static bool TryUseBuffItem(int itemId, int num = 1)
	{
		return TryUseBuffItem(itemId, num, false, 0);
	}

	public static bool TryUseBuffItem(int itemId, int num = 1, bool isDirect = false, int roleConfigId = 0)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (BuffItemConfig.Instance.IsBuffItem(itemId))
		{
			if (GameModeController.Instance.IsInInstance())
			{
				int instanceId = CreatureModel.Instance.GetInstanceId();
				Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
				if (config.HasValue)
				{
					InstanceDungeon value = config.Value;
					if (value.CanUseItem == 0)
					{
						ScrollingTipsController.Instance.ShowTipsByText(ConfigMultiTextLang.GetLocalTextNew("Dungeon_BanItem", (string)null));
						return true;
					}
				}
			}
			if (BuffItemModel.Instance.GetBuffItemRemainCdTime(itemId) > 0.0)
			{
				ScrollingTipsController.Instance.ShowTipsById("UseBuffCdText");
				return true;
			}
			if (BuffItemConfig.Instance.IsTeamBuffItem(itemId))
			{
				BuffItemControl.Instance.RequestUseBuffItem(itemId, 1, -1);
				return true;
			}
			BuffItemControl.Instance.InitializeAllUseBuffItemRoleFromPlayerFormationInstance(itemId);
			if (BuffItemModel.Instance.GetAllUseBuffItemRole().Count <= 0)
			{
				ScrollingTipsController.Instance.ShowTipsById("NoneRole");
				return true;
			}
			if (!isDirect)
			{
				UiManager.Instance.OpenView(EUiViewName.UseBuffItemView, itemId);
				return true;
			}
			return TryUseSingleBuffItemDirectly(itemId, num, roleConfigId);
		}
		return false;
	}

	private static bool TryUseSingleBuffItemDirectly(int itemId, int num = 1, int roleConfigId = 0)
	{
		SceneTeamItem teamItem = SceneTeamModel.Instance.GetTeamItem(roleConfigId, new GetTeamItemOptions
		{
			ParamType = ETeamParamType.ConfigId
		});
		if (teamItem == null)
		{
			return false;
		}
		if (teamItem.GetConfigId > 100000)
		{
			ScrollingTipsController.Instance.ShowTipsById("NoneRole");
			return true;
		}
		WorldEntity? worldEntity = teamItem?.EntityHandle?.Entity;
		BaseAttributeComponent baseAttributeComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<BaseAttributeComponent>() : null);
		if (baseAttributeComponent == null)
		{
			return false;
		}
		double num2 = Math.Ceiling(baseAttributeComponent.GetCurrentValue((EAttributeType)3));
		double num3 = Math.Ceiling(baseAttributeComponent.GetCurrentValue((EAttributeType)2));
		if (num2 >= num3)
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew("HpFull", (string)null);
			ScrollingTipsController.Instance.ShowTipsByText(localTextNew);
			return true;
		}
		BuffItemControl.Instance.RequestUseBuffItem(itemId, num, roleConfigId);
		return true;
	}

	public static bool TryUsePowerItem(int itemId, int num = 1)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (itemId == 10800)
		{
			PowerController.Instance.OpenPowerRecoveryExchangeView((EPowerRecoveryItem)itemId);
			return true;
		}
		return false;
	}

	public static bool TryUseMonthCardItem(int itemId, int num = 1)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = CSharpScript.Game.Module.Item.ItemConfig.Instance.GetConfig(itemId);
		ItemInfo value = config.Value;
		if (!value.Parameters().TryGetValue(13, out var value2))
		{
			value = config.Value;
			if (!value.Parameters().TryGetValue(14, out value2))
			{
				return false;
			}
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.MonthCardUseTips);
		value = config.Value;
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null);
		MonthCardContent value3 = MonthCardConfig.Instance.GetConfig(value2).Value;
		int days = value3.Days;
		confirmBoxDataNew.SetTextArgs(localTextNew, days.ToString());
		confirmBoxDataNew.FunctionMap.Add(2, confirmFunction);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		return true;
		void confirmFunction()
		{
			InventoryController.Instance.RequestItemUse(itemId, 1);
		}
	}

	public static bool TryUseGiftItem(int itemId, int num = 1)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Invalid comparison between Unknown and I4
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Invalid comparison between Unknown and I4
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Invalid comparison between Unknown and I4
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Invalid comparison between Unknown and I4
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		CommonItemData commonItemData = InventoryModel.Instance.GetCommonItemData(itemId);
		if (commonItemData == null)
		{
			return false;
		}
		if (commonItemData.GetType() != InventoryDefine.EItemType.Gift)
		{
			return false;
		}
		Nullable config = CSharpScript.Game.Module.Item.ItemConfig.Instance.GetConfig(itemId);
		bool flag = false;
		ItemInfo value = config.Value;
		if (!value.Parameters().TryGetValue(2, out var value2))
		{
			value = config.Value;
			if (!value.Parameters().TryGetValue(4, out value2))
			{
				return false;
			}
			flag = true;
		}
		GiftPackage value3 = GiftPackageConfig.Instance.GetGiftPackageConfig(value2).Value;
		if (flag)
		{
			return true;
		}
		if ((int)value3.Type == 6)
		{
			return false;
		}
		if ((int)value3.Type == 0 || (int)value3.Type == 2 || (int)value3.Type == 3 || (int)value3.Type == 4)
		{
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(itemId);
			value = config.Value;
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null);
			List<TItem> list = new List<TItem>();
			value = config.Value;
			TItem item = new TItem(new InventoryDefine.GetItemData(value.Id, 0), itemCountByConfigId);
			list.Add(item);
			if (itemCountByConfigId > 1)
			{
				AcquireData acquireData = new AcquireData();
				acquireData.SetAcquireViewType(EAcquireViewType.SelectAmount);
				acquireData.SetAmount(1);
				acquireData.SetMaxAmount(itemCountByConfigId);
				acquireData.SetRemainItemCount(itemCountByConfigId);
				acquireData.SetItemData(list);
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
				return true;
			}
			InventoryGiftController.Instance.SendItemGiftUseRequest(itemId, 1, null);
			return true;
		}
		InventoryGiftController.Instance.SendGiftPackPreviewRequest(itemId, value3, null);
		return true;
	}

	public static bool TryUseGiftItemWithSelectedItem(int giftItemId, int itemId, int num = 1)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Invalid comparison between Unknown and I4
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		CommonItemData commonItemData = InventoryModel.Instance.GetCommonItemData(giftItemId);
		if (commonItemData == null)
		{
			return false;
		}
		if (commonItemData.GetType() != InventoryDefine.EItemType.Gift)
		{
			return false;
		}
		ItemInfo value = CSharpScript.Game.Module.Item.ItemConfig.Instance.GetConfig(giftItemId).Value;
		if (!value.Parameters().TryGetValue(2, out var value2))
		{
			return false;
		}
		GiftPackage value3 = GiftPackageConfig.Instance.GetGiftPackageConfig(value2).Value;
		if ((int)value3.Type != 1)
		{
			return false;
		}
		InventoryGiftController.Instance.SendGiftPackPreviewRequest(giftItemId, value3, itemId, num);
		return true;
	}

	public static bool TryUseShipTowerItem(int itemId, int num = 1)
	{
		CommonItemData commonItemData = InventoryModel.Instance.GetCommonItemData(itemId);
		if (commonItemData == null)
		{
			return false;
		}
		if (commonItemData.GetType() != InventoryDefine.EItemType.ShipTowerBuff)
		{
			return false;
		}
		EventSystem.Instance.Emit(EEventName.OpenActivityViewShipTower);
		return true;
	}

	public static bool TryUseStudentCardItem(int itemId, int num = 1)
	{
		if (itemId != 70290000)
		{
			return false;
		}
		UiManager.Instance.OpenView(EUiViewName.AdmissionStudentCardView);
		return true;
	}

	public static bool TryUsePayShopCouponItem(int itemId, int num = 1)
	{
		CommonItemData commonItemData = InventoryModel.Instance.GetCommonItemData(itemId);
		if (commonItemData == null)
		{
			return false;
		}
		if (commonItemData.GetType() != InventoryDefine.EItemType.PayShopCoupon)
		{
			return false;
		}
		PayShopViewData payShopViewData = new PayShopViewData();
		payShopViewData.PayShopId = PayShopDefine.EPayShopTabType.SkinShop;
		PayShopController.Instance.OpenPayShopView(payShopViewData);
		return true;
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

	public static bool TryUseBirthdayItem(int itemId, int num = 1)
	{
		CommonItemData commonItemData = InventoryModel.Instance.GetCommonItemData(itemId);
		if (commonItemData == null)
		{
			return false;
		}
		if (commonItemData.GetType() != InventoryDefine.EItemType.BirthdayItem)
		{
			return false;
		}
		BirthdayController.Instance.UseBirthdayItem(itemId);
		return true;
	}

	public static bool TryUseVisionRefineItem(int itemId, int num = 1)
	{
		CommonItemData commonItemData = InventoryModel.Instance.GetCommonItemData(itemId);
		if (commonItemData == null)
		{
			return false;
		}
		if (Array.IndexOf(commonItemData.GetConfig().ShowTypes, 54) < 0)
		{
			return false;
		}
		VisionRefineTabViewParam param = new VisionRefineTabViewParam
		{
			ViewState = ERefineViewState.Choose,
			RefineType = EVisionRefineRefineType.Main
		};
		CalabashController.Instance.JumpToCalabashRootView(EUiTabViewName.VisionRefineTabView, param);
		return true;
	}

	public static bool TryUseVisionRefineSubItem(int itemId, int num = 1)
	{
		CommonItemData commonItemData = InventoryModel.Instance.GetCommonItemData(itemId);
		if (commonItemData == null)
		{
			return false;
		}
		if (Array.IndexOf(commonItemData.GetConfig().ShowTypes, 58) < 0)
		{
			return false;
		}
		VisionRefineTabViewParam param = new VisionRefineTabViewParam
		{
			ViewState = ERefineViewState.Choose,
			RefineType = EVisionRefineRefineType.Sub
		};
		CalabashController.Instance.JumpToCalabashRootView(EUiTabViewName.VisionRefineTabView, param);
		return true;
	}

	public static bool TryUseBuffEquipItem(int itemId, int num = 1)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(itemId);
		if (!itemConfig.HasValue)
		{
			return false;
		}
		ItemInfo value = itemConfig.Value;
		if (value.Parameters().Count == 0)
		{
			Log.Instance.Error((ELogModule)53, (ELogAuthor)38, "使用道具失败,使用参数为空", new ReadOnlySpan<(string, object)>(("ItemId", (object)itemId)));
			return false;
		}
		BuffItemConfig instance = BuffItemConfig.Instance;
		BuffItemModel instance2 = BuffItemModel.Instance;
		if (instance.IsEquipBuffItem(itemId) && !instance2.IsEquippedBuffItem(itemId))
		{
			int buffEquipItemCategory = instance.GetBuffEquipItemCategory(itemId);
			int? equippedBuffItemId = instance2.GetEquippedBuffItemId((EBuffItemEquipCategory)buffEquipItemCategory);
			if (equippedBuffItemId.HasValue)
			{
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ReplaceBuffEquipItemConfirm);
				confirmBoxDataNew.FunctionMap.Add(1, () =>
				{
				});
				confirmBoxDataNew.FunctionMap.Add(2, confirmCallback);
				value = InventoryConfig.Instance.GetItemConfig(equippedBuffItemId.Value).Value;
				string name = value.Name;
				confirmBoxDataNew.SetTextArgs(ConfigMultiTextLang.GetLocalTextNew(name, (string)null));
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
				return true;
			}
		}
		InventoryController.Instance.RequestItemUse(itemId, 1);
		return true;
		void confirmCallback()
		{
			InventoryController.Instance.RequestItemUse(itemId, 1);
		}
	}

	public static bool TryUseTotalTopUpRolePickItem(int itemId, int num = 1)
	{
		TotalTopUpRolePackageData totalTopUpRolePackageData = TotalTopUpRolePackageData.TryParsePackageData(itemId);
		if (totalTopUpRolePackageData == null)
		{
			return false;
		}
		TotalTopUpPickRoleViewModel totalTopUpPickRoleViewModel = new TotalTopUpPickRoleViewModel();
		totalTopUpPickRoleViewModel.LoadFromGiftPackageInBag(totalTopUpRolePackageData);
		UiManager.Instance.OpenView(EUiViewName.TotalTopUpPickRoleRewardView, totalTopUpPickRoleViewModel);
		return true;
	}

	public static bool TryUseOrnamentItem(int itemId, int num = 1)
	{
		if (!RoleOrnamentModel.Instance.IsOwnOrnament(itemId))
		{
			return false;
		}
		RoleController.Instance.SkipToRoleOrnamentViewByItemId(itemId);
		return true;
	}

	public static bool TryUseBrochureItem(int itemId, int num = 1)
	{
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("SpringManorBrochureItemId");
		if (intArrayConfig == null)
		{
			return false;
		}
		if (intArrayConfig[0] != itemId)
		{
			return false;
		}
		int activityId = intArrayConfig[1];
		SpringManorBrochureViewOpenParam param = new SpringManorBrochureViewOpenParam
		{
			IsHideReward = true,
			ActivityId = activityId
		};
		UiManager.Instance.OpenView(EUiViewName.SpringManorBrochureView, param);
		return true;
	}

	public static void ParametersItemUse(int configId, int count, int parametersType, int parametersValue)
	{
		if (parametersType == 26)
		{
			ParametersItemUseSkipTask(configId, count, parametersValue);
		}
	}

	private static void ParametersItemUseSkipTask(int itemId, int count, int parametersValue)
	{
		SkipTaskManager.RunByConfigId(parametersValue);
	}

	public static bool TryUseResonantChainOptionalItem(int itemId, int num = 1)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Invalid comparison between Unknown and I4
		Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(itemId);
		if (!itemConfig.HasValue)
		{
			return false;
		}
		ItemInfo value = itemConfig.Value;
		if (value.Parameters().Count == 0)
		{
			return false;
		}
		value = itemConfig.Value;
		int num2 = (value.Parameters().TryGetValue(2, out var value2) ? value2 : 0);
		if (num2 == 0)
		{
			return false;
		}
		GiftPackage value3 = GiftPackageConfig.Instance.GetGiftPackageConfig(num2).Value;
		if ((int)value3.Type != 6)
		{
			return false;
		}
		ItemRewardSelectViewOpenParam itemRewardSelectViewOpenParam = new ItemRewardSelectViewOpenParam();
		itemRewardSelectViewOpenParam.GiftPackageId = num2;
		Action<int, int> onSelectItemCallBack = (int index, int selectItem) =>
		{
			InventoryGiftController.Instance.SendItemGiftUseRequest(itemId, 1, new int[1] { selectItem });
		};
		itemRewardSelectViewOpenParam.OnSelectItemCallBack = onSelectItemCallBack;
		UiManager.Instance.OpenView(EUiViewName.ItemRewardSelectView, itemRewardSelectViewOpenParam);
		return true;
	}
}
