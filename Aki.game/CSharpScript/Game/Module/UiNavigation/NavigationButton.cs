using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationButton : NavigationSelectableBase
{
	private FLGUIDelegateHandleWrapper? HandleWrapper;

	public NavigationButton(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	protected override void OnInit()
	{
		RegisterButtonClick();
	}

	protected override void OnClear()
	{
		UnRegisterButtonClick();
	}

	private void RegisterButtonClick()
	{
		if (NeedAddButtonClick())
		{
			ULGUIBehaviour? selectable = Selectable;
			UUIButtonComponent val = (UUIButtonComponent)(object)((selectable is UUIButtonComponent) ? selectable : null);
			FLGUIButtonDynamicDelegate val2 = DelegateUtils.ToManualReleaseDelegate<FLGUIButtonDynamicDelegate>((Delegate)new Action(ButtonClick));
			HandleWrapper = ((val != null) ? val.RegisterClickEvent(ref val2) : null);
		}
	}

	private void UnRegisterButtonClick()
	{
		if ((UnrealScriptStructProxy)(object)HandleWrapper != (UnrealScriptStructProxy)null)
		{
			ULGUIBehaviour? selectable = Selectable;
			ULGUIBehaviour? obj = ((selectable is UUIButtonComponent) ? selectable : null);
			if (obj != null)
			{
				((UUIButtonComponent)obj).UnregisterClickEvent(ref HandleWrapper);
			}
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action(ButtonClick));
			HandleWrapper = null;
		}
	}

	private void ButtonClick()
	{
		OnButtonClick();
	}

	protected virtual void OnButtonClick()
	{
	}

	protected virtual bool NeedAddButtonClick()
	{
		return GetType() != ENavigationSelectableDefine.Button;
	}

	protected override bool OnHandlePointerSelect(ULGUIPointerEventData eventData)
	{
		if (Listener?.ScrollProxy?.ScrollView != null)
		{
			UUIScrollViewWithScrollbarComponent? scrollView = Listener.ScrollProxy.ScrollView;
			ULGUIBehaviour? selectable = Selectable;
			scrollView.ScrollToSelectableComponent((UUISelectableComponent)(object)((selectable is UUIButtonComponent) ? selectable : null));
		}
		NavigationGroup navigationGroup = Listener?.GetNavigationGroup();
		if (((navigationGroup != null) ? navigationGroup.InsideGroupNameSet : new HashSet<string>()).Count > 0)
		{
			TsUiNavigationBehaviorListener currentNavigationFocusListener = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener();
			return UiNavigationNewController.Instance.IsInFocusInsideListenerList(Listener, currentNavigationFocusListener);
		}
		return false;
	}
}
