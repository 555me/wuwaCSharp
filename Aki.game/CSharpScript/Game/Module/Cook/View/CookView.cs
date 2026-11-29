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

public class CookView : UiNavigationView
{
	public enum ECookViewDefine
	{
		CookNameText,
		CookIconItem,
		CookMaterialHorizontalLayout,
		CookConfirmButton,
		CookRoleItem,
		AmountItem,
		CookDefaultButton
	}

	private GenericLayoutNew<MaterialItem>? MaterialHorizontal;

	private OpenCookRoleButton? OpenCookRoleButton;

	private IconItem? IconItem;

	private AmountItem? AmountItem;

	private bool IsFirstShow = true;

	private int ItemId;

	private int RoleId;

	private int Count = 1;

	private Nullable CookFormula;

	private Nullable CookProcessed;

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
		span2[num] = (3, (Action)(() =>
		{
			OnConfirm();
		}));
		num++;
		span2[num] = (6, (Action)(() =>
		{
			OnDisableCook();
		}));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		OpenCookRoleButton = new OpenCookRoleButton(GetItem(4));
		OpenCookRoleButton.BindOnCallback(OpenCookRoleView);
		MaterialHorizontal = new GenericLayoutNew<MaterialItem>((UUILayoutBase)(object)GetHorizontalLayout(2), InitMaterial);
		AmountItem = new AmountItem(GetItem(5));
		AmountItem.BindGetMaxCallback(GetMaxCount);
		AmountItem.BindSetSumCallback(SetSum);
		IconItem = new IconItem(GetItem(1));
	}

	private ILayoutItem<MaterialItem>? InitMaterial(object? data, UUIItem uiItem, int index)
	{
		if (!(data is ISingleItemInfo info))
		{
			return null;
		}
		MaterialItem materialItem = new MaterialItem(uiItem);
		materialItem.Update(info, index);
		materialItem.BindOnClickedCallback(OnClickMaterial);
		return new LayoutItem<MaterialItem>
		{
			Key = index,
			Value = materialItem
		};
	}

	private int GetMaxCount()
	{
		return CookController.Instance.GetMaxCreateCount(ItemId, CookModel.Instance.CurrentCookListType);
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
		EventSystem.Instance.Add(EEventName.CookSuccess, (Action)OnCookSuccess);
		EventSystem.Instance.Add(EEventName.MachiningSuccess, (Action)OnOpenMachiningCookPopView);
		EventSystem.Instance.Add(EEventName.MachiningSuccess, (Action)Refresh);
		EventSystem.Instance.Add(EEventName.CloseCookRole, (Action)RefreshCurrentCookRole);
	}

	private void RemoveEventListener()
	{
		if (!IsFirstShow)
		{
			EventSystem.Instance.Remove(EEventName.CookSuccess, (Action)OnCookSuccess);
			EventSystem.Instance.Remove(EEventName.MachiningSuccess, (Action)OnOpenMachiningCookPopView);
			EventSystem.Instance.Remove(EEventName.MachiningSuccess, (Action)Refresh);
			EventSystem.Instance.Remove(EEventName.CloseCookRole, (Action)RefreshCurrentCookRole);
		}
	}

	public void HideView(bool isHide)
	{
		SetActive(!isHide);
		if (!isHide)
		{
			CookModel.Instance.CurrentCookViewType = ECookDataType.Cook;
		}
	}

	public void ShowView(int itemId)
	{
		CookModel.Instance.CurrentCookViewType = ECookDataType.Cook;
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
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (GetActive())
		{
			if (CookModel.Instance.CurrentCookListType == ECookListType.Cooking)
			{
				RoleId = CookModel.Instance.GetCookRoleId(ItemId);
				CookModel.Instance.CurrentCookRoleId = RoleId;
				CookFormula = CookConfig.Instance.GetCookFormulaById(ItemId);
			}
			else
			{
				CookProcessed = CookConfig.Instance.GetCookProcessedById(ItemId);
			}
			Count = 1;
			RefreshText();
			RefreshItemIcon();
			RefreshOpenCookRoleButton();
			RefreshMaterialList();
			RefreshConfirmButton();
			RefreshAmountItem();
		}
	}

	private void RefreshText()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		string text = null;
		if (CookModel.Instance.CurrentCookListType == ECookListType.Cooking)
		{
			CookFormula value = CookFormula.Value;
			text = value.Name;
			GetText(0).ShowTextNew(text);
		}
		else
		{
			CookProcessed value2 = CookProcessed.Value;
			text = value2.Name;
			GetText(0).ShowTextNew(text);
		}
	}

	private void RefreshItemIcon()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		int? num = null;
		if (CookModel.Instance.CurrentCookListType == ECookListType.Cooking)
		{
			CookFormula value = CookFormula.Value;
			num = value.FoodItemId;
		}
		else
		{
			CookProcessed value2 = CookProcessed.Value;
			num = value2.FinalItemId;
		}
		IconItem.SetIcon(num.Value);
		IconItem.SetQuality(num.Value);
	}

	private void RefreshOpenCookRoleButton()
	{
		if (CookModel.Instance.CurrentCookListType == ECookListType.Cooking)
		{
			OpenCookRoleButton.SetActive(visibility: true);
			OpenCookRoleButton.RefreshIcon(RoleId);
			OpenCookRoleButton.RefreshRedDot(RoleId, ItemId);
		}
		else
		{
			OpenCookRoleButton.SetActive(visibility: false);
		}
	}

	private void RefreshCurrentCookRole()
	{
		RoleId = CookModel.Instance.CurrentCookRoleId.Value;
		RefreshOpenCookRoleButton();
	}

	private void RefreshMaterialList()
	{
		List<ISingleItemInfo> cookMaterialList = CookModel.Instance.GetCookMaterialList(ItemId, CookModel.Instance.CurrentCookListType);
		MaterialHorizontal.RebuildLayoutByDataNew(cookMaterialList);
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
		AUIBaseActor val2 = (AUIBaseActor)(object)((owner2 is AUIBaseActor) ? owner2 : null);
		if (CookModel.Instance.CurrentCookListType == ECookListType.Cooking)
		{
			bool flag = CookController.Instance.CheckCanCook(ItemId);
			val.SetInteractable(flag);
			val2.GetUIItem().SetUIActive(!flag);
		}
		else
		{
			bool flag2 = CookController.Instance.CheckCanProcessed(ItemId);
			val.SetInteractable(flag2);
			val2.GetUIItem().SetUIActive(!flag2);
		}
	}

	private void RefreshAmountItem()
	{
		AmountItem.ResetSum();
		AmountItem.RefreshAddAndDelButton();
	}

	private void OpenCookRoleView()
	{
		EventSystem.Instance.Emit(EEventName.OpenCookRole, ItemId);
	}

	private void OnConfirm()
	{
		if (CookModel.Instance.CurrentCookListType == ECookListType.Cooking)
		{
			CookModel.Instance.CleanAddExp();
			CookController.Instance.SendCookFoodRequest(ItemId, RoleId, Count);
		}
		else
		{
			CookController.Instance.SendFoodProcessRequest(ItemId, CookModel.Instance.GetTmpMachiningItemList(), Count);
		}
	}

	private void OnDisableCook()
	{
		GenericPromptController.Instance.ShowPromptByCode("MaterialShort");
	}

	private void OnClickMaterial(ISingleItemInfo itemData, int _)
	{
		ItemController.Instance.OpenItemTipsByItemId(itemData.Proto_ItemId);
	}

	private void OnCookSuccess()
	{
		Refresh();
	}

	private void OnOpenMachiningCookPopView()
	{
		if (GetActive())
		{
			CookRewardPopData cookRewardPopData = new CookRewardPopData();
			cookRewardPopData.CookRewardPopType = ECookPopType.Machining;
			UiManager.Instance.OpenView(EUiViewName.CookSuccessView, cookRewardPopData);
		}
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
