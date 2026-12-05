using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class LongPressComponent : HotKeyComponent
{
	public LongPressComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnRelease(HotKeyMap config)
	{
		UiNavigationNewController.Instance.SimulationPointUp(config.BindButtonTag, config.Id);
	}

	protected override void OnPress(HotKeyMap config)
	{
		UiNavigationNewController.Instance.SimulationPointDown(config.BindButtonTag, config.Id);
	}
}
