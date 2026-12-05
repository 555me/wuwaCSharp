using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class ClickBtnInsideComponent : HotKeyComponent
{
	public ClickBtnInsideComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	private void ClickButtonInside(ENavigationDirectionType direction)
	{
		if (IsAxisAllDirection())
		{
			UiNavigationNewController.Instance.ClickButtonInside(GetBindButtonTag());
		}
		else if (direction == ENavigationDirectionType.Left && IsAxisReverse())
		{
			UiNavigationNewController.Instance.ClickButtonInside(GetBindButtonTag());
		}
		else if (direction == ENavigationDirectionType.Right && IsAxisPositive())
		{
			UiNavigationNewController.Instance.ClickButtonInside(GetBindButtonTag());
		}
	}

	protected override void OnPress(HotKeyMap config)
	{
		UiNavigationNewController.Instance.ClickButtonInside(config.BindButtonTag);
	}

	protected override void OnStartInputAxis(string axisName)
	{
		UiNavigationJoystickInput.RegisterLeftJoystickFunction(ClickButtonInside);
	}

	protected override void OnFinishInputAxis(string axisName)
	{
		UiNavigationJoystickInput.UnRegisterLeftJoystickFunction(ClickButtonInside);
	}

	protected override void OnRefreshHotKeyText(UiNavigationViewHandle viewHandle)
	{
		string bindButtonTag = GetBindButtonTag();
		if (string.IsNullOrEmpty(bindButtonTag))
		{
			return;
		}
		TsUiNavigationBehaviorListener focusListener = viewHandle.GetFocusListener();
		if (focusListener != null)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = UiNavigationNewController.Instance.GetFocusListenerInsideListenerByTag(focusListener, bindButtonTag);
			if (tsUiNavigationBehaviorListener == null)
			{
				tsUiNavigationBehaviorListener = focusListener.GetChildListenerByTag(bindButtonTag);
			}
			TsUiNavigationTextChangeListener tsUiNavigationTextChangeListener = tsUiNavigationBehaviorListener?.GetTextChangeComponent();
			if (tsUiNavigationTextChangeListener != null)
			{
				SetHotKeyDescTextForce(tsUiNavigationTextChangeListener.Text.GetText());
			}
			else
			{
				ResetHotKeyDescTextForce();
			}
		}
	}

	protected override void OnRefreshHotKeyTextId(UiNavigationViewHandle viewHandle)
	{
		if (CurComponent.GetIsForceSetText())
		{
			return;
		}
		string bindButtonTag = GetBindButtonTag();
		if (StringUtils.IsEmpty(bindButtonTag))
		{
			return;
		}
		TsUiNavigationBehaviorListener focusListener = viewHandle.GetFocusListener();
		if (focusListener != null)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = UiNavigationNewController.Instance.GetFocusListenerInsideListenerByTag(focusListener, bindButtonTag);
			if (tsUiNavigationBehaviorListener == null)
			{
				tsUiNavigationBehaviorListener = focusListener.GetChildListenerByTag(bindButtonTag);
			}
			string hotKeyTextId = tsUiNavigationBehaviorListener?.GetTipsTextIdByState();
			SetHotKeyTextId(hotKeyTextId);
			RefreshHotKeyNameText();
		}
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		string bindButtonTag = GetBindButtonTag();
		if (string.IsNullOrEmpty(bindButtonTag))
		{
			return;
		}
		TsUiNavigationBehaviorListener focusListener = viewHandle.GetFocusListener();
		if (focusListener == null)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			return;
		}
		if (!IsLinkListener(((UActorComponent)focusListener).GetOwner()))
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			return;
		}
		TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = UiNavigationNewController.Instance.GetFocusListenerInsideListenerByTag(focusListener, bindButtonTag);
		if (tsUiNavigationBehaviorListener == null)
		{
			tsUiNavigationBehaviorListener = focusListener.GetChildListenerByTag(bindButtonTag);
		}
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, tsUiNavigationBehaviorListener?.IsListenerActive() ?? false);
	}
}
