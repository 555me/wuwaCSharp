using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WeaponResonanceView : UiTabViewBase
{
	private enum EComponent
	{
		ResonanceLevelText,
		NextLevelText,
		CurrentEffectText,
		ArrowItem,
		ConsumeRootItem,
		CostItem,
		ConfirmButtonItem,
		MoneyTexture,
		MoneyText,
		MaxItem,
		TipTextItem,
		ConsumeItem,
		WeaponNameText,
		SkillNameText
	}

	private bool IsMoneyEnough;

	private ButtonItem? ConfirmButtonItem;

	private SingleItemSelect? SingleItemSelect;

	private int WeaponIncId;

	private SkeletalObserverHandle? WeaponObserver;

	private SkeletalObserverHandle? WeaponScabbardObserver;

	private bool AutoPlaceItem;

	private MediumItemGrid? ItemGridAlternativeConsume;

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		WeaponIncId = (int)ExtraParams;
		WeaponReson currentResonanceConfig = GetCurrentResonanceConfig();
		if (currentResonanceConfig.MaterialPlaceType == 1)
		{
			AutoPlaceItem = true;
		}
		if (AutoPlaceItem)
		{
			ItemGridAlternativeConsume = new MediumItemGrid();
			ItemGridAlternativeConsume.Initialize(((UActorComponent)GetItem(5)).GetOwner());
			RefreshAlternativeConsumeItem();
		}
		else
		{
			InitSingleItemSelect();
		}
		ConfirmButtonItem = new ButtonItem(GetItem(6));
		ConfirmButtonItem.SetFunction(ResonanceClick);
		InitMoney();
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.WeaponResonanceSuccess, (Delegate)new Action<int, int>(ResonanceSuccess));
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.WeaponResonanceSuccess, (Delegate)new Action<int, int>(ResonanceSuccess));
	}

	private void ResonanceSuccess(int incId, int lastLevel)
	{
		if (incId == WeaponIncId)
		{
			WeaponObserver = UiSceneManager.Instance.GetWeaponObserver();
			WeaponScabbardObserver = UiSceneManager.Instance.GetWeaponScabbardObserver();
			WeaponController.Instance.PlayWeaponRenderingMaterial("WeaponResonanceUpMaterialController", WeaponObserver, WeaponScabbardObserver);
			UiModelBase model = WeaponObserver.Model;
			UiModelUtil.Instance.PlayEffectAtRootComponent(model, "WeaponResonanceUpEffect");
			if (AutoPlaceItem)
			{
				RefreshAlternativeConsumeItem();
			}
			else
			{
				SingleItemSelect.ClearSelectData();
			}
			RefreshLevel();
			WeaponResonanceSuccessViewParam param = new WeaponResonanceSuccessViewParam
			{
				WeaponIncId = incId,
				LastLevel = lastLevel
			};
			UiManager.Instance.OpenView(EUiViewName.WeaponResonanceSuccessView, param);
		}
	}

	private void InitSingleItemSelect()
	{
		SingleItemSelect = new SingleItemSelect();
		SingleItemSelect.Init(GetItem(5));
		SingleItemSelect.SetUseWayId(28);
		SingleItemSelect.SetInitSortToggleState(bSelect: true);
		SingleItemSelect.SetGetItemListFunction(GetItemList);
		SingleItemSelect.SetItemSelectChangeCallBack(OnItemSelectChange);
	}

	private List<ItemDataBase> GetItemList()
	{
		return WeaponModel.Instance.GetResonanceMaterialList(WeaponIncId);
	}

	private void OnItemSelectChange(ISelectedData currentSelectItem)
	{
		RefreshLevel();
	}

	private void InitMoney()
	{
		SetItemIcon(GetTexture(7), 2);
	}

	private void RefreshMoney(int startLevel, int endLevel)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		if (AutoPlaceItem || SingleItemSelect.GetCurrentSelectedData() != null)
		{
			WeaponConf value = WeaponModel.Instance.GetWeaponDataByIncId(WeaponIncId).GetWeaponConfig().Value;
			num = WeaponModel.Instance.GetResonanceNeedMoney(value.ResonId, startLevel, endLevel);
		}
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(2);
		GetText(8).SetText(num.ToString(), true);
		IsMoneyEnough = itemCountByConfigId >= num;
		((UUIItem)GetText(8)).useChangeColor = !IsMoneyEnough;
	}

	private void RefreshLevel()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(WeaponIncId);
		WeaponConf value = weaponDataByIncId.GetWeaponConfig().Value;
		int resonanceLevel = weaponDataByIncId.GetResonanceLevel();
		bool flag = resonanceLevel == value.ResonLevelLimit;
		GetItem(3).SetUIActive(!flag);
		((UUIItem)GetText(1)).SetUIActive(!flag);
		GetItem(10).SetUIActive(!flag);
		GetItem(4).SetUIActive(!flag);
		ConfirmButtonItem.GetRootItem().SetUIActive(!flag);
		GetItem(9).SetUIActive(flag);
		LguiUtil.Instance.SetLocalText(GetText(0), "WeaponResonanceLevelText", new _003C_003Ez__ReadOnlySingleElementList<object>(resonanceLevel));
		string[] weaponConfigDescParams = WeaponModel.Instance.GetWeaponConfigDescParams(value, resonanceLevel);
		string[] array = null;
		if (!flag)
		{
			int arrivedLevel = GetArrivedLevel();
			LguiUtil.Instance.SetLocalText(GetText(1), "WeaponResonanceLevelText", new _003C_003Ez__ReadOnlySingleElementList<object>(arrivedLevel));
			RefreshMoney(resonanceLevel, arrivedLevel);
			string[] weaponConfigDescParams2 = WeaponModel.Instance.GetWeaponConfigDescParams(value, arrivedLevel);
			array = new string[weaponConfigDescParams.Length];
			string stringConfig = ConfigCommonParamById.GetStringConfig("HighlightColor");
			for (int i = 0; i < weaponConfigDescParams.Length; i++)
			{
				string text = weaponConfigDescParams[i];
				string text2 = weaponConfigDescParams2[i];
				string text3 = ((!(text == text2)) ? StringUtils.Format("{0}-><color=#{1}>{2}</color>", new string[3] { text, stringConfig, text2 }) : text.ToString());
				array[i] = text3;
			}
		}
		array = array ?? weaponConfigDescParams;
		LguiUtil.Instance.SetLocalTextNew(GetText(2), value.Desc, array);
	}

	protected override void OnBeforeShow()
	{
		WeaponModel.Instance.SetCurSelectViewName(EWeaponViewName.WeaponResonanceView);
		RefreshSelectedList();
		Refresh();
	}

	private void RefreshSelectedList()
	{
		if (AutoPlaceItem || SingleItemSelect == null)
		{
			return;
		}
		ISelectedData currentSelectedData = SingleItemSelect.GetCurrentSelectedData();
		if (currentSelectedData == null)
		{
			return;
		}
		if (currentSelectedData.IncId > 0)
		{
			if (WeaponModel.Instance.GetWeaponDataByIncId(currentSelectedData.IncId) == null)
			{
				SingleItemSelect.ClearSelectData();
			}
		}
		else if (InventoryModel.Instance.GetCommonItemCount(currentSelectedData.ItemId) <= 0)
		{
			SingleItemSelect.ClearSelectData();
		}
	}

	public void Refresh()
	{
		RefreshName();
		RefreshLevel();
	}

	public void RefreshName()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(WeaponIncId);
		WeaponConf value = weaponDataByIncId.GetWeaponConfig().Value;
		string weaponName = value.WeaponName;
		QualityInfo value2 = ItemConfig.Instance.GetQualityConfig(value.QualityId).Value;
		FColor color = FColor.FromHex(value2.DropColor);
		((UUIItem)GetText(12)).SetColor(color);
		GetText(12).ShowTextNew(weaponName);
		int resonanceLevel = weaponDataByIncId.GetResonanceLevel();
		Nullable weaponResonanceConfig = WeaponConfig.Instance.GetWeaponResonanceConfig(value.ResonId, resonanceLevel);
		if (weaponResonanceConfig.HasValue)
		{
			UUIText? text = GetText(13);
			WeaponConfig instance = WeaponConfig.Instance;
			WeaponReson value3 = weaponResonanceConfig.Value;
			text.SetText(instance.GetWeaponResonanceDesc(value3.Name), true);
		}
	}

	private int GetArrivedLevel()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(WeaponIncId);
		int resonanceLevel = weaponDataByIncId.GetResonanceLevel();
		ISelectedData currentSelectedConsumeData = GetCurrentSelectedConsumeData();
		if (AutoPlaceItem || currentSelectedConsumeData == null || currentSelectedConsumeData.IncId == 0)
		{
			return resonanceLevel + 1;
		}
		int num = WeaponModel.Instance.GetWeaponDataByIncId(currentSelectedConsumeData.IncId).GetResonanceLevel() + weaponDataByIncId.GetResonanceLevel();
		WeaponConf value = weaponDataByIncId.GetWeaponConfig().Value;
		int resonLevelLimit = value.ResonLevelLimit;
		if (num <= resonLevelLimit)
		{
			return num;
		}
		return resonLevelLimit;
	}

	private void ResonanceClick(int _)
	{
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		ISelectedData materialData = GetCurrentSelectedConsumeData();
		if (materialData == null)
		{
			ScrollingTipsController.Instance.ShowTipsById("WeaponSelectMaterialTipsText");
			return;
		}
		if (!IsMoneyEnough)
		{
			ScrollingTipsController.Instance.ShowTipsById("WeaponResonanceNoEnoughMoneyText");
			return;
		}
		int incId = materialData.IncId;
		if (incId <= 0 && InventoryModel.Instance.GetCommonItemCount(materialData.ItemId) == 0)
		{
			ScrollingTipsController.Instance.ShowTipsById("ResonanceItemNotEnough");
			return;
		}
		WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(WeaponIncId);
		EConfirmBoxConfigId configId = EConfirmBoxConfigId.WeaponResonanceTip;
		if (incId > 0)
		{
			WeaponInstance weaponDataByIncId2 = WeaponModel.Instance.GetWeaponDataByIncId(incId);
			bool flag = WeaponModel.Instance.IsWeaponHighLevel(weaponDataByIncId2);
			bool flag2 = WeaponModel.Instance.HasWeaponResonance(weaponDataByIncId2);
			if (flag & flag2)
			{
				configId = EConfirmBoxConfigId.WeaponResonanceBoth;
			}
			else if (flag2)
			{
				configId = EConfirmBoxConfigId.WeaponResonanceHasResonance;
			}
			else if (flag)
			{
				configId = EConfirmBoxConfigId.WeaponResonanceHasStrength;
			}
		}
		WeaponConfig instance = WeaponConfig.Instance;
		WeaponConf value;
		string text;
		if (incId > 0)
		{
			value = instance.GetWeaponConfigByItemId(materialData.ItemId).Value;
			text = instance.GetWeaponName(value.WeaponName);
		}
		else
		{
			ItemInfo value2 = ItemConfig.Instance.GetConfig(materialData.ItemId).Value;
			text = ConfigMultiTextLang.GetLocalTextNew(value2.Name, (string)null);
		}
		value = weaponDataByIncId.GetWeaponConfig().Value;
		string weaponName = instance.GetWeaponName(value.WeaponName);
		int arrivedLevel = GetArrivedLevel();
		int? incId2 = weaponDataByIncId.GetIncId();
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(configId);
		Action value3 = () =>
		{
			List<WeaponConsumeItem> list = new List<WeaponConsumeItem>();
			WeaponConsumeItem val = WeaponConsumeItem.Create();
			val.IncId = materialData.IncId;
			val.Count = 1;
			val.ItemId = materialData.ItemId;
			list.Add(val);
			WeaponController.Instance.SendPbResonUpRequest(incId2.Value, list.ToArray());
		};
		confirmBoxDataNew.SetTextArgs(text, weaponName, arrivedLevel.ToString());
		confirmBoxDataNew.FunctionMap.Add(2, value3);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private ISelectedData? GetCurrentSelectedConsumeData()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (AutoPlaceItem)
		{
			WeaponReson currentResonanceConfig = GetCurrentResonanceConfig();
			int[] array = currentResonanceConfig.AlternativeConsume();
			if (array.Length == 0)
			{
				return null;
			}
			int num = array[0];
			return new SelectedData
			{
				ItemId = num,
				IncId = 0,
				Count = (InventoryModel.Instance?.GetCommonItemCount(num) ?? 0),
				SelectedCount = 1
			};
		}
		return SingleItemSelect.GetCurrentSelectedData();
	}

	private WeaponReson GetCurrentResonanceConfig()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(WeaponIncId);
		WeaponConf value = weaponDataByIncId.GetWeaponConfig().Value;
		return WeaponConfig.Instance.GetWeaponResonanceConfig(value.ResonId, weaponDataByIncId.GetResonanceLevel()).Value;
	}

	private void RefreshAlternativeConsumeItem()
	{
		ISelectedData currentSelectedConsumeData = GetCurrentSelectedConsumeData();
		if (currentSelectedConsumeData != null)
		{
			int consumeId = currentSelectedConsumeData.ItemId;
			PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
			{
				ItemConfigId = consumeId
			};
			int commonItemCount = InventoryModel.Instance.GetCommonItemCount(consumeId);
			propMediumItemGrid.BottomTextId = "Text_ItemEnoughText_Text";
			if (commonItemCount < 1)
			{
				propMediumItemGrid.BottomTextId = "Text_ItemNotEnoughText_Text";
			}
			propMediumItemGrid.BottomTextParameter = new object[2] { commonItemCount, 1 };
			ItemGridAlternativeConsume.Apply(propMediumItemGrid);
			ItemGridAlternativeConsume.BindOnCanExecuteChange((object? _1, bool _2, EToggleState _3) => false);
			ItemGridAlternativeConsume.BindOnExtendToggleClicked((MediumItemGridExtendCallback _) =>
			{
				ItemController.Instance.OpenItemTipsByItemId(consumeId);
			});
		}
	}
}
