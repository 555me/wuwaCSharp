namespace CSharpScript.Game.Module.UiNavigation;

public class HonamiStoryLookComponent : ClickBtnInsideReleaseComponent
{
	public HonamiStoryLookComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		HonamiStoryGamepadLogicController gamepadLogic = HonamiStoryModel.Instance.GetGamepadLogic();
		if (gamepadLogic == null)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
		}
		else
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, gamepadLogic.GetSelectItem() == null);
		}
	}
}
