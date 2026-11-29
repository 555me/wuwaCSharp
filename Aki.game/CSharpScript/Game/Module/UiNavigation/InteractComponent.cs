using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class InteractComponent : HotKeyComponent
{
	public InteractComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		UiNavigationNewController.Instance.InteractClick();
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		TsUiNavigationBehaviorListener focusListener = viewHandle.GetFocusListener();
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, focusListener != null);
	}

	protected override void OnRefreshHotKeyText(UiNavigationViewHandle viewHandle)
	{
		TsUiNavigationTextChangeListener tsUiNavigationTextChangeListener = viewHandle.GetFocusListener()?.GetTextChangeComponent();
		if (tsUiNavigationTextChangeListener != null)
		{
			SetHotKeyDescTextForce(tsUiNavigationTextChangeListener.Text.GetText());
		}
		else
		{
			ResetHotKeyDescTextForce();
		}
	}

	protected override void OnRefreshHotKeyTextId(UiNavigationViewHandle viewHandle)
	{
		TsUiNavigationBehaviorListener focusListener = viewHandle.GetFocusListener();
		if (focusListener != null)
		{
			string tipsTextIdByState = focusListener.GetTipsTextIdByState();
			SetHotKeyTextId(tipsTextIdByState);
			RefreshHotKeyNameText();
		}
	}
}
