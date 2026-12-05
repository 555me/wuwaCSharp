using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class MapCheckComponent : MapInteractComponentBase
{
	public MapCheckComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		UiNavigationNewController.Instance.ClickButton(config.BindButtonTag);
	}
}
