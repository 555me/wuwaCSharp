using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TipsLockButton : UiPanelBase
{
	private class ETipsLockButtonNode
	{
		public const int LockToggle = 0;

		public const int DeprecateToggle = 1;
	}

	private int IncId;

	private Func<int, bool>? CanClickLockButton;

	public TipsLockButton(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(LockButtonClick));
		num++;
		span2[num] = (1, new Action<EToggleState>(OnDeprecateToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
		extendToggle.CanExecuteChange.Bind((Func<bool>)OnCanExecuteChange);
	}

	private bool OnCanExecuteChange()
	{
		if (CanClickLockButton != null)
		{
			return CanClickLockButton(IncId);
		}
		return true;
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add(EEventName.OnItemFuncValueChange, (Delegate)new Action<int>(RefreshFuncState));
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.OnItemFuncValueChange, (Delegate)new Action<int>(RefreshFuncState));
	}

	public void Refresh(int incId, Func<int, bool>? canClickFunction = null)
	{
		IncId = incId;
		RefreshUi(incId);
		if (canClickFunction != null)
		{
			CanClickLockButton = canClickFunction;
		}
		else
		{
			CanClickLockButton = null;
		}
	}

	private void RefreshUi(int incId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		AttributeItemData attributeItemData = InventoryModel.Instance.GetAttributeItemData(incId);
		if (attributeItemData != null)
		{
			((ULGUIBehaviour)GetExtendToggle(0)).RootUIComp.Get().SetUIActive(attributeItemData.CanLock());
			((ULGUIBehaviour)GetExtendToggle(1)).RootUIComp.Get().SetUIActive(attributeItemData.CanDeprecate());
			EToggleState val = (EToggleState)(!attributeItemData.GetIsLock());
			GetExtendToggle(0).SetToggleStateForce(val, false, false, false);
			EToggleState val2 = (EToggleState)(attributeItemData.GetIsDeprecated() ? 1 : 0);
			GetExtendToggle(1).SetToggleStateForce(val2, false, false, false);
		}
	}

	public void SetDeprecateToggleVisible(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetExtendToggle(1)).RootUIComp.Get().SetUIActive(state);
	}

	private void RefreshFuncState(int incId)
	{
		if (incId == IncId)
		{
			RefreshUi(incId);
		}
	}

	private void LockButtonClick(EToggleState toggleState)
	{
		AttributeItemData attributeItemData = InventoryModel.Instance.GetAttributeItemData(IncId);
		if (attributeItemData != null)
		{
			InventoryController.Instance.ItemLockRequest(IncId, !attributeItemData.GetIsLock());
		}
	}

	private void OnDeprecateToggleClick(EToggleState toggleState)
	{
		AttributeItemData attributeItemData = InventoryModel.Instance.GetAttributeItemData(IncId);
		if (attributeItemData != null)
		{
			InventoryController.Instance.ItemDeprecateRequest(IncId, !attributeItemData.GetIsDeprecated());
		}
	}
}
