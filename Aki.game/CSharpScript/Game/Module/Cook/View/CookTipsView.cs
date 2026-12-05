using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Manufacture.Common;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Cook.View;

public class CookTipsView : UiPanelBase
{
	private enum ECookTipsDefine
	{
		NameText = 0,
		IconTexture = 1,
		CookCountText = 2,
		ConTentText = 3,
		TipsBtnItem = 6,
		TipsConfirmButton = 8,
		AttributeText = 12,
		HaveText = 14,
		TypeNameText = 15,
		SumText = 16,
		MaterialLayoutItem = 17,
		MaterialHorizontalLayout = 18,
		CookingIntroduceItem = 19,
		MachiningConditionItem = 20,
		MachiningVerticalLayout = 21,
		MachiningAttributeText = 22,
		DisableButton = 23
	}

	private ICookItemData? ItemData;

	private ConfirmButtonCompose? ConfirmButtonCompose;

	private GenericLayoutNew<MaterialItem>? MaterialHorizontal;

	private GenericLayoutNew<MachiningClueItem>? MachiningVertical;

	public CookTipsView(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIText));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (22, typeof(UUIText));
		num2++;
		span[num2] = (23, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (23, (Action)(() =>
		{
			OnDisableCook();
		}));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeDestroy()
	{
		MaterialHorizontal.ClearChildren();
		MaterialHorizontal = null;
		MachiningVertical.ClearChildren();
		MachiningVertical = null;
	}

	protected override void OnStart()
	{
		ConfirmButtonCompose = new ConfirmButtonCompose(GetItem(8));
		ConfirmButtonCompose.BindClickFunction(OnClickConfirmButton);
		MaterialHorizontal = new GenericLayoutNew<MaterialItem>((UUILayoutBase)(object)GetHorizontalLayout(18), InitMaterial);
		MachiningVertical = new GenericLayoutNew<MachiningClueItem>((UUILayoutBase)(object)GetVerticalLayout(21), InitMachining);
	}

	private ILayoutItem<MaterialItem>? InitMaterial(object? data, UUIItem uiItem, int index)
	{
		if (!(data is ISingleItemInfo info))
		{
			return null;
		}
		MaterialItem materialItem = new MaterialItem(uiItem);
		materialItem.Update(info, index);
		materialItem.BindOnClickedCallback(OnClicked);
		return new LayoutItem<MaterialItem>
		{
			Key = index,
			Value = materialItem
		};
	}

	private void OnClicked(ISingleItemInfo itemData, int _)
	{
		if (itemData.Proto_IsUnlock)
		{
			ItemController.Instance.OpenItemTipsByItemId(itemData.Proto_ItemId);
		}
	}

	private ILayoutItem<MachiningClueItem>? InitMachining(object? data, UUIItem uiItem, int index)
	{
		if (!(data is IMachiningClueData machiningClueData))
		{
			return null;
		}
		MachiningClueItem machiningClueItem = new MachiningClueItem(uiItem);
		machiningClueItem.Update(machiningClueData.IsUnlock, machiningClueData.ContentText);
		return new LayoutItem<MachiningClueItem>
		{
			Key = index,
			Value = machiningClueItem
		};
	}

	public void RefreshTips(ICookingData itemData)
	{
		ItemData = itemData;
		switch (itemData.MainType)
		{
		case ECookListType.Cooking:
			RefreshCooking();
			break;
		case ECookListType.Machining:
			RefreshMachining();
			break;
		}
	}

	private void RefreshCooking()
	{
		ICookingData cookingData = ItemData as ICookingData;
		switch (cookingData.SubType)
		{
		case ESubCookDataType.CookMenu:
			SetCookMenuHide();
			RefreshCookMenu(cookingData);
			break;
		case ESubCookDataType.CookFood:
			SetCookFoodHide();
			RefreshCookFood(cookingData);
			break;
		}
	}

	private void RefreshCookMenu(ICookingData data)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		CookFormula cookFormulaByFormulaItemId = CookConfig.Instance.GetCookFormulaByFormulaItemId(data.ItemId);
		SetHaveText(1);
		string textById = TextConfig.Instance.GetTextById("Recipe");
		SetTypeNameText(textById);
		string localText = CookConfig.Instance.GetLocalText(cookFormulaByFormulaItemId.Name);
		SetNameText(localText);
		Nullable config = ItemConfig.Instance.GetConfig(data.ItemId);
		ItemInfo value = config.Value;
		SetIconTexture(value.Icon);
		string localText2 = CookConfig.Instance.GetLocalText(cookFormulaByFormulaItemId.FoodContent);
		SetContentText(localText2);
		string localText3 = CookConfig.Instance.GetLocalText(cookFormulaByFormulaItemId.FoodBackground);
		SetAttributeText(localText3);
		RefreshDisableButton(isEnable: true);
		string textById2 = TextConfig.Instance.GetTextById("Study");
		RefreshConfirmButton(textById2, isEnable: true);
	}

	private void RefreshCookFood(ICookingData data)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		CookFormula cookFormulaById = CookConfig.Instance.GetCookFormulaById(data.ItemId);
		int commonItemCount = InventoryModel.Instance.GetCommonItemCount(cookFormulaById.FoodItemId);
		SetHaveText(commonItemCount);
		string textById = TextConfig.Instance.GetTextById("Dishes");
		SetTypeNameText(textById);
		string localText = CookConfig.Instance.GetLocalText(cookFormulaById.Name);
		SetNameText(localText);
		Nullable config = ItemConfig.Instance.GetConfig(cookFormulaById.FoodItemId);
		ItemInfo value = config.Value;
		SetIconTexture(value.Icon);
		CookConfig instance = CookConfig.Instance;
		value = config.Value;
		string localText2 = instance.GetLocalText(value.AttributesDescription);
		SetContentText(localText2);
		CookConfig instance2 = CookConfig.Instance;
		value = config.Value;
		string localText3 = instance2.GetLocalText(value.BgDescription);
		SetAttributeText(localText3);
		int proficiency = cookFormulaById.Proficiency;
		int maxProficiencyCount = cookFormulaById.MaxProficiencyCount;
		SetProficiencyText(data.CookCount, proficiency, maxProficiencyCount);
		string textById2 = TextConfig.Instance.GetTextById("Cooking");
		bool isEnable = CookController.Instance.CheckCanCook(data.ItemId);
		RefreshConfirmButton(textById2, isEnable);
		RefreshDisableButton(isEnable);
		SetMaterialList(data.ItemId, ECookListType.Cooking);
	}

	private void SetCookMenuHide()
	{
		((UUIItem)GetText(3)).SetUIActive(true);
		((UUIItem)GetText(12)).SetUIActive(true);
		GetItem(17).SetUIActive(false);
		GetItem(19).SetUIActive(true);
		GetItem(20).SetUIActive(false);
		((UUIItem)GetText(2)).SetUIActive(false);
		((UUIItem)GetText(16)).SetUIActive(false);
	}

	private void SetCookFoodHide()
	{
		((UUIItem)GetText(3)).SetUIActive(true);
		((UUIItem)GetText(12)).SetUIActive(true);
		GetItem(17).SetUIActive(true);
		GetItem(19).SetUIActive(true);
		GetItem(20).SetUIActive(false);
		((UUIItem)GetText(2)).SetUIActive(true);
		((UUIItem)GetText(16)).SetUIActive(true);
	}

	private void RefreshMachining()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		SetMachiningHide();
		IMachiningData machiningData = ItemData as IMachiningData;
		CookProcessed cookProcessedById = CookConfig.Instance.GetCookProcessedById(machiningData.ItemId);
		int commonItemCount = InventoryModel.Instance.GetCommonItemCount(cookProcessedById.FinalItemId);
		SetHaveText(commonItemCount);
		string textById = TextConfig.Instance.GetTextById("Accessory");
		SetTypeNameText(textById);
		string localText = CookConfig.Instance.GetLocalText(cookProcessedById.Name);
		SetNameText(localText);
		Nullable config = ItemConfig.Instance.GetConfig(cookProcessedById.FinalItemId);
		ItemInfo value = config.Value;
		SetIconTexture(value.Icon);
		SetInterations();
		CookConfig instance = CookConfig.Instance;
		value = config.Value;
		string localText2 = instance.GetLocalText(value.BgDescription);
		SetMachiningAttributeText(localText2);
		string text = null;
		bool isEnable = true;
		if (!machiningData.IsUnLock)
		{
			text = TextConfig.Instance.GetTextById("Research");
		}
		else
		{
			text = TextConfig.Instance.GetTextById("Cooking");
			isEnable = CookController.Instance.CheckCanProcessed(machiningData.ItemId);
		}
		RefreshConfirmButton(text, isEnable);
		RefreshDisableButton(isEnable);
		SetMaterialList(machiningData.ItemId, ECookListType.Machining);
	}

	private void SetMachiningHide()
	{
		((UUIItem)GetText(3)).SetUIActive(false);
		((UUIItem)GetText(12)).SetUIActive(false);
		GetItem(19).SetUIActive(false);
		GetItem(20).SetUIActive(true);
		GetItem(17).SetUIActive(true);
		((UUIItem)GetText(2)).SetUIActive(false);
		((UUIItem)GetText(16)).SetUIActive(false);
	}

	private void SetNameText(string name)
	{
		GetText(0).SetText(name, true);
	}

	private void SetIconTexture(string icon)
	{
		SetTextureByPath(icon, GetTexture(1));
	}

	private void SetContentText(string text)
	{
		GetText(3).SetText(text, true);
	}

	private void SetAttributeText(string text)
	{
		GetText(12).SetText(text, true);
	}

	private void SetMachiningAttributeText(string text)
	{
		GetText(22).SetText(text, true);
	}

	private void SetTypeNameText(string text)
	{
		GetText(15).SetText(text, true);
	}

	private void SetHaveText(int have)
	{
		LguiUtil.Instance.SetLocalText(GetText(14), "Have", new _003C_003Ez__ReadOnlySingleElementList<object>(have));
	}

	private void SetProficiencyText(int cookCount, int single, int sum)
	{
		int num = single * sum;
		int num2 = cookCount * single;
		if (num2 != num)
		{
			LguiUtil.Instance.SetLocalText(GetText(2), "AddProficiency", new _003C_003Ez__ReadOnlySingleElementList<object>($"+{single}"));
		}
		else
		{
			LguiUtil.Instance.SetLocalText(GetText(2), "Proficiency");
		}
		LguiUtil.Instance.SetLocalText(GetText(16), "CumulativeProficiency", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num2, num }));
	}

	private void RefreshConfirmButton(string text, bool isEnable)
	{
		ConfirmButtonCompose.UpdateText(text);
		ConfirmButtonCompose.RefreshButton(isEnable);
	}

	private void RefreshDisableButton(bool isEnable)
	{
		AActor owner = ((UActorComponent)GetButton(23)).GetOwner();
		((AUIBaseActor)((owner is AUIBaseActor) ? owner : null)).GetUIItem().SetUIActive(!isEnable);
	}

	private void SetMaterialList(int itemId, ECookListType type)
	{
		List<ISingleItemInfo> cookMaterialList = CookModel.Instance.GetCookMaterialList(itemId, type);
		MaterialHorizontal.RebuildLayoutByDataNew(cookMaterialList);
	}

	private void SetInterations()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		IMachiningData machiningData = ItemData as IMachiningData;
		CookProcessed cookProcessedById = CookConfig.Instance.GetCookProcessedById(machiningData.ItemId);
		List<IMachiningClueData> list = new List<IMachiningClueData>();
		for (int i = 0; i < cookProcessedById.InterationIdLength; i++)
		{
			int num = cookProcessedById.InterationId(i);
			CookProcessMsg cookProcessMsgById = CookConfig.Instance.GetCookProcessMsgById(num);
			if (machiningData.InteractiveList.Contains(num))
			{
				string localText = CookConfig.Instance.GetLocalText(cookProcessMsgById.Introduce);
				list.Add(new MachiningClueData
				{
					IsUnlock = true,
					ContentText = localText
				});
			}
			else
			{
				string localText2 = CookConfig.Instance.GetLocalText(cookProcessMsgById.Description);
				list.Add(new MachiningClueData
				{
					IsUnlock = false,
					ContentText = localText2
				});
			}
		}
		MachiningVertical.RebuildLayoutByDataNew(list);
	}

	private void OnClickConfirmButton()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (CookModel.Instance.CurrentCookListType == ECookListType.Cooking)
		{
			ICookingData cookingData = ItemData as ICookingData;
			switch (cookingData.SubType)
			{
			case ESubCookDataType.CookMenu:
			{
				CookFormula cookFormulaByFormulaItemId = CookConfig.Instance.GetCookFormulaByFormulaItemId(cookingData.ItemId);
				CookController.Instance.SendCookFormulaRequest(cookFormulaByFormulaItemId.Id);
				break;
			}
			case ESubCookDataType.CookFood:
				EventSystem.Instance.Emit(EEventName.OpenCook, cookingData.ItemId);
				break;
			}
		}
		else
		{
			IMachiningData machiningData = ItemData as IMachiningData;
			if (machiningData.IsUnLock)
			{
				EventSystem.Instance.Emit(EEventName.OpenCook, machiningData.ItemId);
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.OpenProcessedStudy, machiningData.ItemId);
			}
		}
	}

	private void OnDisableCook()
	{
		GenericPromptController.Instance.ShowPromptByCode("MaterialShort");
	}
}
