using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class TextInputComponent : HotKeyComponent
{
	public TextInputComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		UiNavigationNewController.Instance.ActiveTextInput(config.BindButtonTag);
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
