using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class CloseBtnComponent : HotKeyComponent
{
	private bool HomeBtnListenerActive;

	public CloseBtnComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		HomeBtnListenerActive = CheckHomeBtnListenerActive();
		if (!HomeBtnListenerActive)
		{
			UiNavigationNewController.Instance.HotKeyCloseView();
		}
	}

	protected override void OnRelease(HotKeyMap config)
	{
		if (HomeBtnListenerActive)
		{
			UiNavigationNewController.Instance.HotKeyCloseView();
		}
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		string bindButtonTag = GetBindButtonTag();
		if (!StringUtils.IsEmpty(bindButtonTag))
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, viewHandle.GetActiveListenerByTag(bindButtonTag)?.IsListenerActive() ?? false);
		}
	}

	private bool CheckHomeBtnListenerActive()
	{
		return UiNavigationViewManager.Instance.GetCurrentViewHandle().GetActiveListenerByTag("tag_home")?.IsListenerActive() ?? false;
	}
}
