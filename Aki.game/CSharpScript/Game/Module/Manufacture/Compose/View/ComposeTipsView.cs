using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Manufacture.Common;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Compose.View;

public class ComposeTipsView : UiPanelBase
{
	private class EComposeTipsDefine
	{
		public const int NameText = 0;

		public const int IconTexture = 1;

		public const int ComposeCountText = 2;

		public const int ConTentText = 3;

		public const int TipsBtnItem = 6;

		public const int TipsConfirmButton = 8;

		public const int AttributeText = 12;

		public const int HaveText = 14;

		public const int TypeNameText = 15;

		public const int SumText = 16;

		public const int MaterialLayoutItem = 17;

		public const int MaterialHorizontalLayout = 18;

		public const int ComposeIntroduceItem = 19;

		public const int MachiningConditionItem = 20;

		public const int MachiningVerticalLayout = 21;

		public const int MachiningAttributeText = 22;

		public const int DisableButton = 23;
	}

	private IBaseItemData? ItemData;

	private ConfirmButtonCompose? ConfirmButtonCompose;

	private GenericLayoutNew<MaterialItem>? MaterialHorizontal;

	private Action? OnDisableCallback;

	public ComposeTipsView(UUIItem uiItem)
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
		span2[num] = (23, new Action(OnDisable));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		ConfirmButtonCompose = new ConfirmButtonCompose(GetItem(8));
		ConfirmButtonCompose.BindClickFunction(OnClickConfirmButton);
		MaterialHorizontal = new GenericLayoutNew<MaterialItem>((UUILayoutBase)(object)GetHorizontalLayout(18), InitMaterial);
	}

	private ILayoutItem<MaterialItem>? InitMaterial(object? data, UUIItem uiItem, int index)
	{
		if (!(data is ISingleItemInfo info))
		{
			return null;
		}
		MaterialItem materialItem = new MaterialItem(uiItem);
		materialItem.Update(info);
		materialItem.BindOnClickedCallback(OnClicked);
		return new LayoutItem<MaterialItem>
		{
			Key = index,
			Value = materialItem
		};
	}

	private void OnClicked(ISingleItemInfo itemData)
	{
		if (itemData.Proto_IsUnlock)
		{
			ItemController.Instance.OpenItemTipsByItemId(itemData.Proto_ItemId);
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (MaterialHorizontal != null)
		{
			MaterialHorizontal.ClearChildren();
			MaterialHorizontal = null;
		}
		OnDisableCallback = null;
	}

	public void RefreshTips(IBaseItemData itemData)
	{
		ItemData = itemData;
		switch (itemData.MainType)
		{
		case EComposeListType.ReagentProduction:
			RefreshReagentProductionData();
			break;
		case EComposeListType.Structure:
			RefreshStructureData();
			break;
		case EComposeListType.Purification:
			RefreshPurificationData();
			break;
		}
	}

	private void RefreshReagentProductionData()
	{
		IReagentProductionData reagentProductionData = (IReagentProductionData)ItemData;
		switch (reagentProductionData.SubType)
		{
		case ESubComposeDataType.ComposeMenu:
			SetRefreshReagentProductionMenuHide();
			RefreshReagentProductionMenu(reagentProductionData);
			break;
		case ESubComposeDataType.Compose:
			SetRefreshReagentProductionHide();
			RefreshReagentProduction(reagentProductionData);
			break;
		}
	}

	private void RefreshReagentProductionMenu(IReagentProductionData data)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		SynthesisFormula value = ComposeConfig.Instance.GetSynthesisFormulaByFormulaItemId(data.ConfigId).Value;
		SetHaveText(1);
		string textById = TextConfig.Instance.GetTextById("Formula");
		SetTypeNameText(textById);
		string localText = ComposeConfig.Instance.GetLocalText(value.Name);
		SetNameText(localText);
		ItemInfo value2 = ItemConfig.Instance.GetConfig(data.ConfigId).Value;
		SetIconTexture(value2.Icon);
		string localText2 = ComposeConfig.Instance.GetLocalText(value.ComposeContent);
		SetContentText(localText2);
		string localText3 = ComposeConfig.Instance.GetLocalText(value.ComposeBackground);
		SetAttributeText(localText3);
		RefreshDisableButton(isEnable: true);
		string textById2 = TextConfig.Instance.GetTextById("Study");
		RefreshConfirmButton(textById2, isEnable: true);
	}

	private void RefreshReagentProduction(IReagentProductionData data)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		SynthesisFormula value = ComposeConfig.Instance.GetSynthesisFormulaById(data.ConfigId).Value;
		int commonItemCount = InventoryModel.Instance.GetCommonItemCount(value.ItemId);
		SetHaveText(commonItemCount);
		string textById = TextConfig.Instance.GetTextById("Medicament");
		SetTypeNameText(textById);
		string localText = ComposeConfig.Instance.GetLocalText(value.Name);
		SetNameText(localText);
		ItemInfo value2 = ItemConfig.Instance.GetConfig(value.ItemId).Value;
		SetIconTexture(value2.Icon);
		string localText2 = ComposeConfig.Instance.GetLocalText(value2.AttributesDescription);
		SetContentText(localText2);
		string localText3 = ComposeConfig.Instance.GetLocalText(value2.BgDescription);
		SetAttributeText(localText3);
		int proficiency = value.Proficiency;
		int maxProficiencyCount = value.MaxProficiencyCount;
		SetProficiencyText(data.ComposeCount, proficiency, maxProficiencyCount);
		string textById2 = TextConfig.Instance.GetTextById("Making");
		bool isEnable = ComposeController.Instance.CheckCanReagentProduction(data.ConfigId);
		RefreshConfirmButton(textById2, isEnable);
		RefreshDisableButton(isEnable);
		SetMaterialList(data.ConfigId);
	}

	private void SetRefreshReagentProductionMenuHide()
	{
		((UUIItem)GetText(3)).SetUIActive(true);
		((UUIItem)GetText(12)).SetUIActive(true);
		GetItem(17).SetUIActive(false);
		GetItem(19).SetUIActive(true);
		GetItem(20).SetUIActive(false);
		((UUIItem)GetText(2)).SetUIActive(false);
		((UUIItem)GetText(16)).SetUIActive(false);
	}

	private void SetRefreshReagentProductionHide()
	{
		((UUIItem)GetText(3)).SetUIActive(true);
		((UUIItem)GetText(12)).SetUIActive(true);
		GetItem(17).SetUIActive(true);
		GetItem(19).SetUIActive(true);
		GetItem(20).SetUIActive(false);
		((UUIItem)GetText(2)).SetUIActive(true);
		((UUIItem)GetText(16)).SetUIActive(true);
	}

	public void RefreshStructureData()
	{
		IStructureData structureData = (IStructureData)ItemData;
		switch (structureData.SubType)
		{
		case ESubStructureDataType.StructureMenu:
			SetStructureMenuHide();
			RefreshStructureMenu(structureData);
			break;
		case ESubStructureDataType.Structure:
			SetStructureHide();
			RefreshStructure(structureData);
			break;
		}
	}

	public void RefreshStructure(IStructureData data)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		SynthesisFormula value = ComposeConfig.Instance.GetSynthesisFormulaById(data.ConfigId).Value;
		int commonItemCount = InventoryModel.Instance.GetCommonItemCount(value.ItemId);
		SetHaveText(commonItemCount);
		string textById = TextConfig.Instance.GetTextById("Prop");
		SetTypeNameText(textById);
		string localText = ComposeConfig.Instance.GetLocalText(value.Name);
		SetNameText(localText);
		ItemInfo value2 = ItemConfig.Instance.GetConfig(value.ItemId).Value;
		SetIconTexture(value2.Icon);
		string localText2 = ComposeConfig.Instance.GetLocalText(value2.AttributesDescription);
		SetContentText(localText2);
		string localText3 = ComposeConfig.Instance.GetLocalText(value2.BgDescription);
		SetAttributeText(localText3);
		string textById2 = TextConfig.Instance.GetTextById("Making");
		bool isEnable = ComposeController.Instance.CheckCanStructure(data.ConfigId);
		RefreshConfirmButton(textById2, isEnable);
		RefreshDisableButton(isEnable);
		SetMaterialList(data.ConfigId);
	}

	public void RefreshStructureMenu(IStructureData data)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		SynthesisFormula value = ComposeConfig.Instance.GetSynthesisFormulaByFormulaItemId(data.ConfigId).Value;
		SetHaveText(1);
		string textById = TextConfig.Instance.GetTextById("Formula");
		SetTypeNameText(textById);
		string localText = ComposeConfig.Instance.GetLocalText(value.Name);
		SetNameText(localText);
		ItemInfo value2 = ItemConfig.Instance.GetConfig(data.ConfigId).Value;
		SetIconTexture(value2.Icon);
		string localText2 = ComposeConfig.Instance.GetLocalText(value.ComposeContent);
		SetContentText(localText2);
		string localText3 = ComposeConfig.Instance.GetLocalText(value.ComposeBackground);
		SetAttributeText(localText3);
		RefreshDisableButton(isEnable: true);
		string textById2 = TextConfig.Instance.GetTextById("Study");
		RefreshConfirmButton(textById2, isEnable: true);
	}

	private void SetStructureHide()
	{
		((UUIItem)GetText(3)).SetUIActive(true);
		((UUIItem)GetText(12)).SetUIActive(true);
		GetItem(17).SetUIActive(true);
		GetItem(19).SetUIActive(true);
		GetItem(20).SetUIActive(false);
		((UUIItem)GetText(2)).SetUIActive(false);
		((UUIItem)GetText(16)).SetUIActive(false);
	}

	private void SetStructureMenuHide()
	{
		((UUIItem)GetText(3)).SetUIActive(true);
		((UUIItem)GetText(12)).SetUIActive(true);
		GetItem(17).SetUIActive(false);
		GetItem(19).SetUIActive(true);
		GetItem(20).SetUIActive(false);
		((UUIItem)GetText(2)).SetUIActive(false);
		((UUIItem)GetText(16)).SetUIActive(false);
	}

	public void RefreshPurificationData()
	{
		IPurificationData data = (IPurificationData)ItemData;
		SetPurificationHide();
		RefreshPurification(data);
	}

	public void RefreshPurification(IPurificationData data)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		SynthesisFormula value = ComposeConfig.Instance.GetSynthesisFormulaById(data.ConfigId).Value;
		int commonItemCount = InventoryModel.Instance.GetCommonItemCount(value.ItemId);
		SetHaveText(commonItemCount);
		string textById = TextConfig.Instance.GetTextById("Material");
		SetTypeNameText(textById);
		string localText = ComposeConfig.Instance.GetLocalText(value.Name);
		SetNameText(localText);
		ItemInfo value2 = ItemConfig.Instance.GetConfig(value.ItemId).Value;
		SetIconTexture(value2.Icon);
		string localText2 = ComposeConfig.Instance.GetLocalText(value2.AttributesDescription);
		SetContentText(localText2);
		string localText3 = ComposeConfig.Instance.GetLocalText(value2.BgDescription);
		SetAttributeText(localText3);
		string text = "";
		bool flag = false;
		if (data.IsUnlock == 1)
		{
			text = TextConfig.Instance.GetTextById("Making");
			flag = ComposeController.Instance.CheckCanPurification(data.ConfigId);
			RefreshDisableButton(flag);
		}
		else
		{
			ConditionGroup value3 = ComposeConfig.Instance.GetConditionInfo(value.UnlockCondition).Value;
			text = ComposeConfig.Instance.GetLocalText(value3.HintText);
			flag = false;
			RefreshDisableButton(isEnable: true);
		}
		RefreshConfirmButton(text, flag);
		SetMaterialList(data.ConfigId);
	}

	public void SetPurificationHide()
	{
		((UUIItem)GetText(3)).SetUIActive(true);
		((UUIItem)GetText(12)).SetUIActive(true);
		GetItem(17).SetUIActive(true);
		GetItem(19).SetUIActive(true);
		GetItem(20).SetUIActive(false);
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

	private void SetTypeNameText(string text)
	{
		GetText(15).SetText(text, true);
	}

	private void SetHaveText(int have)
	{
		LguiUtil.Instance.SetLocalText(GetText(14), "Have", new _003C_003Ez__ReadOnlySingleElementList<object>(have));
	}

	private void SetProficiencyText(int composeCount, int single, int sum)
	{
		int num = single * sum;
		int num2 = composeCount * single;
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
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((AUIBaseActor)((UActorComponent)GetButton(23)).GetOwner()).GetUIItem().SetUIActive(!isEnable);
	}

	private void SetMaterialList(int itemId)
	{
		MaterialHorizontal.RebuildLayoutByDataNew(ComposeModel.Instance.GetComposeMaterialList(itemId));
	}

	private void OnClickConfirmButton()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		switch (ComposeModel.Instance.CurrentComposeListType)
		{
		case EComposeListType.ReagentProduction:
		{
			IReagentProductionData reagentProductionData = (IReagentProductionData)ItemData;
			if (reagentProductionData.SubType == ESubComposeDataType.ComposeMenu)
			{
				SynthesisFormula value2 = ComposeConfig.Instance.GetSynthesisFormulaByFormulaItemId(reagentProductionData.ConfigId).Value;
				ComposeController.Instance.SendSynthesisFormulaUnlockRequest(value2.Id);
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.OpenCompose, reagentProductionData.ConfigId);
			}
			break;
		}
		case EComposeListType.Structure:
		{
			IStructureData structureData = (IStructureData)ItemData;
			if (structureData.SubType == ESubStructureDataType.StructureMenu)
			{
				SynthesisFormula value = ComposeConfig.Instance.GetSynthesisFormulaByFormulaItemId(structureData.ConfigId).Value;
				ComposeController.Instance.SendSynthesisFormulaUnlockRequest(value.Id);
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.OpenCompose, structureData.ConfigId);
			}
			break;
		}
		case EComposeListType.Purification:
			EventSystem.Instance.Emit(EEventName.OpenCompose, ItemData.ConfigId);
			break;
		}
	}

	private void OnDisable()
	{
		if (OnDisableCallback != null)
		{
			OnDisableCallback();
		}
	}

	public void BindOnDisable(Action onDisable)
	{
		OnDisableCallback = onDisable;
	}
}
