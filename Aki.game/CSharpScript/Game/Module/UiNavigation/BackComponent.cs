using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class BackComponent : HotKeyComponent
{
	public BackComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		UiNavigationNewController.Instance.HotKeyCloseView();
	}
}
