using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Common;

public class ManufactureView : UiNavigationView
{
	private class EManufactureViewDefine
	{
		public const int ManufactureNameText = 0;

		public const int ManufactureIconItem = 1;

		public const int ManufactureMaterialHorizontalLayout = 2;

		public const int ManufactureConfirmButton = 3;

		public const int ManufactureRoleItem = 4;

		public const int AmountItem = 5;

		public const int ManufactureDefaultButton = 6;
	}

	private GenericLayoutNew<MaterialItem>? MaterialHorizontal;

	private OpenHelpRoleButton? OpenHelpRoleButton;

	private AmountItem? AmountItem;

	private IconItem? IconItem;

	private bool IsFirstShow = true;

	private int ItemId;

	private int Count = 1;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnConfirm));
		num++;
		span2[num] = (6, new Action(OnDisable));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		OpenHelpRoleButton = new OpenHelpRoleButton(GetItem(4));
		OpenHelpRoleButton.BindOnCallback(OpenHelpRoleView);
		MaterialHorizontal = new GenericLayoutNew<MaterialItem>((UUILayoutBase)(object)GetHorizontalLayout(2), InitMaterial);
		if (CommonManager.Instance.CheckShowAmountItem() == true)
		{
			GetItem(5).SetUIActive(true);
			AmountItem = new AmountItem(GetItem(5));
			AmountItem.BindGetMaxCallback(GetMaxCount);
			AmountItem.BindSetSumCallback(SetSum);
		}
		else
		{
			GetItem(5).SetUIActive(false);
		}
		IconItem = new IconItem(GetItem(1));
	}

	private ILayoutItem<MaterialItem>? InitMaterial(object? data, UUIItem uiItem, int index)
	{
		if (!(data is ISingleItemInfo info))
		{
			return null;
		}
		MaterialItem materialItem = new MaterialItem(uiItem);
		materialItem.Update(info);
		materialItem.BindOnClickedCallback(OnClickMaterial);
		return new LayoutItem<MaterialItem>
		{
			Key = index,
			Value = materialItem
		};
	}

	private int GetMaxCount()
	{
		return CommonManager.Instance.GetMaxCreateCount(ItemId);
	}

	private void SetSum(int sum)
	{
		Count = sum;
		RefreshMaterialNeedNum();
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEventListener();
		MaterialHorizontal.ClearChildren();
		MaterialHorizontal = null;
		AmountItem = null;
	}

	private void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.ComposeSuccess, (Action)OnComposeOpenRewardPopView);
		EventSystem.Instance.Add(EEventName.ComposeSuccess, (Action)Refresh);
		EventSystem.Instance.Add(EEventName.ForgingSuccess, (Action)OnForgingOpenRewardPopView);
		EventSystem.Instance.Add(EEventName.ForgingSuccess, (Action)Refresh);
		EventSystem.Instance.Add(EEventName.CloseHelpRole, (Action)RefreshCurrentRole);
	}

	private void RemoveEventListener()
	{
		if (!IsFirstShow)
		{
			EventSystem.Instance.Remove(EEventName.ComposeSuccess, (Action)OnComposeOpenRewardPopView);
			EventSystem.Instance.Remove(EEventName.ComposeSuccess, (Action)Refresh);
			EventSystem.Instance.Remove(EEventName.ForgingSuccess, (Action)OnForgingOpenRewardPopView);
			EventSystem.Instance.Remove(EEventName.ForgingSuccess, (Action)Refresh);
			EventSystem.Instance.Remove(EEventName.CloseHelpRole, (Action)RefreshCurrentRole);
		}
	}

	public void HideView(bool isHide)
	{
		SetActive(!isHide);
		if (!isHide)
		{
			EventSystem.Instance.Emit(EEventName.SwitchViewType, EViewType.ManufactureViewType);
		}
	}

	public void ShowView(int itemId)
	{
		EventSystem.Instance.Emit(EEventName.SwitchViewType, EViewType.ManufactureViewType);
		SetActive(visibility: true);
		if (IsFirstShow)
		{
			AddEventListener();
			IsFirstShow = false;
		}
		ItemId = itemId;
		Refresh();
	}

	private void Refresh()
	{
		if (GetActive())
		{
			CommonManager.Instance.SetCurrentRoleId(CommonManager.Instance.GetManufactureRoleId(ItemId).Value);
			Count = 1;
			RefreshText();
			RefreshItemIcon();
			RefreshOpenRoleButton();
			RefreshMaterialList();
			RefreshConfirmButton();
			RefreshAmountItem();
		}
	}

	private void RefreshText()
	{
		string commonManufactureText = CommonManager.Instance.GetCommonManufactureText(ItemId);
		GetText(0).SetText(commonManufactureText, true);
	}

	private void RefreshItemIcon()
	{
		int value = CommonManager.Instance.GetCommonManufactureId(ItemId).Value;
		IconItem.SetIcon(value);
		IconItem.SetQuality(value);
	}

	private void RefreshOpenRoleButton()
	{
		if (CommonManager.Instance.CheckShowRoleView() == true)
		{
			OpenHelpRoleButton.SetActive(visibility: true);
			OpenHelpRoleButton.RefreshIcon();
			OpenHelpRoleButton.RefreshRedDot(ItemId);
		}
		else
		{
			OpenHelpRoleButton.SetActive(visibility: false);
		}
	}

	private void RefreshCurrentRole()
	{
		RefreshOpenRoleButton();
	}

	private void RefreshMaterialList()
	{
		MaterialHorizontal.RebuildLayoutByDataNew(CommonManager.Instance.GetManufactureMaterialList(ItemId));
	}

	private void RefreshMaterialNeedNum()
	{
		foreach (MaterialItem value in MaterialHorizontal.GetLayoutItemMap().Values)
		{
			value.RefreshNeed(Count);
		}
	}

	private void RefreshConfirmButton()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)GetButton(3)).GetOwner();
		UActorComponent componentByClass = ((owner is AUIBaseActor) ? owner : null).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInteractionGroup.StaticClass()));
		UUIInteractionGroup val = (UUIInteractionGroup)(object)((componentByClass is UUIInteractionGroup) ? componentByClass : null);
		AActor owner2 = ((UActorComponent)GetButton(6)).GetOwner();
		AActor obj = ((owner2 is AUIBaseActor) ? owner2 : null);
		bool valueOrDefault = CommonManager.Instance.CheckCanManufacture(ItemId) == true;
		val.SetInteractable(valueOrDefault);
		((AUIBaseActor)obj).GetUIItem().SetUIActive(!valueOrDefault);
	}

	private void RefreshAmountItem()
	{
		if (AmountItem != null)
		{
			AmountItem.ResetSum();
			AmountItem.RefreshAddAndDelButton();
		}
	}

	private void OpenHelpRoleView()
	{
		EventSystem.Instance.Emit(EEventName.OpenHelpRole, ItemId);
	}

	private void OnConfirm()
	{
		CommonManager.Instance.SendManufacture(ItemId, Count);
	}

	private void OnDisable()
	{
		GenericPromptController.Instance.ShowPromptByCode("MaterialShort");
	}

	private void OnClickMaterial(ISingleItemInfo itemData)
	{
		ItemController.Instance.OpenItemTipsByItemId(itemData.Proto_ItemId);
	}

	private void OnForgingOpenRewardPopView()
	{
	}

	private void OnComposeOpenRewardPopView()
	{
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		UUIItem guideUiItem = GetGuideUiItem(configParams[1]);
		if (guideUiItem == null)
		{
			return null;
		}
		return new UUIItem[2] { guideUiItem, guideUiItem };
	}
}
