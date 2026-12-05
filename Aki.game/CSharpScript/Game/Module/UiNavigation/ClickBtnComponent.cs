using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class ClickBtnComponent : HotKeyComponent
{
	public ClickBtnComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		ClickButton(config.BindButtonTag);
	}

	private void ClickButton(string tag)
	{
		if (tag == "tag1")
		{
			UiNavigationNewController.Instance.HotKeyCloseView();
		}
		else
		{
			UiNavigationNewController.Instance.ClickButton(tag);
		}
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		string bindButtonTag = GetBindButtonTag();
		if (!string.IsNullOrEmpty(bindButtonTag))
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, viewHandle.GetActiveListenerByTag(bindButtonTag)?.IsListenerActive() ?? false);
		}
	}
}
