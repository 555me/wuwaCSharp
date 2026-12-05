using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class HonamiStoryMoveRightComponent : HonamiStoryComponentBase
{
	public HonamiStoryMoveRightComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		if (Logic != null)
		{
			Logic.JumpToNextPanelNew();
		}
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		if (Logic == null)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
		}
		else
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
		}
	}
}
