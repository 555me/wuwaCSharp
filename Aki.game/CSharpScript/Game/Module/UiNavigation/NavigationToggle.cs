using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.UiNavigation.Enum;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationToggle : NavigationSelectableBase
{
	public NavigationToggle(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	protected override void OnInit()
	{
		RegisterHotKeyTips();
		RegisterToggleClick();
	}

	protected override void OnClear()
	{
		UnRegisterHotKeyTips();
		UnRegisterToggleClick();
	}

	private void RegisterHotKeyTips()
	{
		ULGUIBehaviour? selectable = Selectable;
		UUIExtendToggle val = (UUIExtendToggle)(object)((selectable is UUIExtendToggle) ? selectable : null);
		if (Listener.HotKeyTipsTextIdMap.Num() > 0)
		{
			val.OnStateChange.Add((Action<EToggleState>)OnStateChangeEvent);
		}
	}

	private void UnRegisterHotKeyTips()
	{
		ULGUIBehaviour? selectable = Selectable;
		UUIExtendToggle val = (UUIExtendToggle)(object)((selectable is UUIExtendToggle) ? selectable : null);
		if (Listener.HotKeyTipsTextIdMap.Num() > 0)
		{
			val.OnStateChange.Remove((Action<EToggleState>)OnStateChangeEvent);
		}
	}

	private void OnStateChangeEvent(EToggleState state)
	{
		UiNavigationViewManager.Instance.RefreshCurrentHotKeyTextId();
	}

	private void RegisterToggleClick()
	{
		if (NeedAddToggleClick())
		{
			ULGUIBehaviour? selectable = Selectable;
			((UUIExtendToggle)((selectable is UUIExtendToggle) ? selectable : null)).OnStateChange.Add((Action<EToggleState>)ToggleClick);
		}
	}

	private void UnRegisterToggleClick()
	{
		if (NeedAddToggleClick())
		{
			ULGUIBehaviour? selectable = Selectable;
			((UUIExtendToggle)((selectable is UUIExtendToggle) ? selectable : null)).OnStateChange.Remove((Action<EToggleState>)ToggleClick);
		}
	}

	private void ToggleClick(EToggleState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		OnToggleClick(state);
	}

	protected virtual void OnToggleClick(EToggleState state)
	{
	}

	protected void ScrollToSelectableComponent(UUIExtendToggle selectable)
	{
		if (!Listener.HasDynamicScrollView() && !Listener.HasMultiTemplateScrollView() && Listener.ScrollProxy?.ScrollView != null)
		{
			Listener.ScrollProxy.ScrollView.ScrollToSelectableComponent((UUISelectableComponent)(object)selectable);
		}
	}

	protected virtual bool NeedAddToggleClick()
	{
		return GetType() != ENavigationSelectableDefine.Toggle;
	}

	protected override bool OnCanFocusInScrollOrLayout()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInteractive)
		{
			return false;
		}
		ULGUIBehaviour? selectable = Selectable;
		UUIExtendToggle val = (UUIExtendToggle)(object)((selectable is UUIExtendToggle) ? selectable : null);
		if ((int)val.ToggleState != 1 && val.bCheckToggleSelected)
		{
			return false;
		}
		if (!Selectable.RootUIComp.Get().IsUIActiveInHierarchy())
		{
			return false;
		}
		return true;
	}

	protected override string OnGetTipsTextId()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		ULGUIBehaviour? selectable = Selectable;
		if ((int)((UUIExtendToggle)((selectable is UUIExtendToggle) ? selectable : null)).ToggleState == 1)
		{
			return ((IReadOnlyDictionary<EHotKeyNameStateType, string>)Listener.HotKeyTipsTextIdMap).GetValueOrDefault(EHotKeyNameStateType.ToggleSelected, string.Empty);
		}
		return ((IReadOnlyDictionary<EHotKeyNameStateType, string>)Listener.HotKeyTipsTextIdMap).GetValueOrDefault(EHotKeyNameStateType.Normal, string.Empty);
	}

	protected override bool OnHandlePointerEnter(ULGUIPointerEventData eventData)
	{
		ULGUIBehaviour? selectable = Selectable;
		if (((UUIExtendToggle)((selectable is UUIExtendToggle) ? selectable : null)).bToggleOnSelect)
		{
			return false;
		}
		return true;
	}

	protected override bool OnHandlePointerSelect(ULGUIPointerEventData eventData)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (!OnHandlePointerSelectInheritance(eventData))
		{
			return false;
		}
		ULGUIBehaviour? selectable = Selectable;
		UUIExtendToggle val = (UUIExtendToggle)(object)((selectable is UUIExtendToggle) ? selectable : null);
		if ((int)val.ToggleState == 0)
		{
			if (eventData != null && (int)eventData.inputType == 1 && val.bToggleOnSelect)
			{
				val.SetToggleState((EToggleState)1, true, false, false);
			}
			ScrollToSelectableComponent(val);
		}
		else if ((int)val.ToggleState == 2)
		{
			ScrollToSelectableComponent(val);
			if (eventData != null && (int)eventData.inputType == 1 && val.bToggleOnSelect)
			{
				UiNavigationNewController.Instance.SimulateClickItem(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)val).RootUIComp), null);
			}
		}
		else
		{
			ScrollToSelectableComponent(val);
		}
		if (!IsAllowNavigationByGroup())
		{
			return false;
		}
		return true;
	}

	protected virtual bool OnHandlePointerSelectInheritance(ULGUIPointerEventData eventData)
	{
		return true;
	}
}
