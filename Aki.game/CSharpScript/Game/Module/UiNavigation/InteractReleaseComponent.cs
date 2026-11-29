using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class InteractReleaseComponent : HotKeyComponent
{
	private TsUiNavigationBehaviorListener? PressListener;

	public InteractReleaseComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		PressListener = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener();
		UiNavigationNewController.Instance.Interact(bPress: true, config.Id);
	}

	protected override void OnRelease(HotKeyMap config)
	{
		UiNavigationNewController.Instance.InteractRelease(config.Id, PressListener);
		PressListener = null;
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		TsUiNavigationBehaviorListener focusListener = viewHandle.GetFocusListener();
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, focusListener != null);
	}

	protected override void HandleLogicAfterRefresh(UiNavigationViewHandle viewHandle)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		TsUiNavigationBehaviorListener focusListener = viewHandle.GetFocusListener();
		if (PressListener != null && PressListener != focusListener)
		{
			OnRelease(GetHotKeyConfig().GetValueOrDefault());
		}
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
