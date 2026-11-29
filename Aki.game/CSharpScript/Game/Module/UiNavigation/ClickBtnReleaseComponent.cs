using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class ClickBtnReleaseComponent : HotKeyComponent
{
	public ClickBtnReleaseComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnRelease(HotKeyMap config)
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
}
