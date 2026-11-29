using Aki.Config;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.UiNavigation;

public class InstanceDungeonWorldClickComponent : HotKeyComponent
{
	public InstanceDungeonWorldClickComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override bool OnIsOccupancyFightInput()
	{
		if (UiManager.Instance.IsViewShow(EUiViewName.InteractionHintView))
		{
			return false;
		}
		return true;
	}

	protected override void OnPress(HotKeyMap config)
	{
		if (!UiManager.Instance.IsViewShow(EUiViewName.InteractionHintView))
		{
			UiNavigationNewController.Instance.ClickButton(config.BindButtonTag);
		}
	}
}
