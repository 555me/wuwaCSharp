using Aki.Config;
using CSharpScript.Game.Module.HonamiStory;

namespace CSharpScript.Game.Module.UiNavigation;

public class HonamiStoryQuickEquipOffComponent : HonamiStoryComponentBase
{
	public HonamiStoryQuickEquipOffComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		if (Logic != null)
		{
			if (UiNavigationNewController.Instance.IsNavigationMousePositionDragging())
			{
				UiNavigationNewController.Instance.NotifyNavigationMousePositionDragState(state: false);
				UiNavigationNewController.Instance.SimulationPointerTrigger(isPress: false);
			}
			Logic.QuickEquipOff();
		}
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		if (Logic == null)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			return;
		}
		if (!viewHandle.HasGamepadControlMouse())
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			return;
		}
		if (viewHandle.IsNavigationMousePositionDragging())
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			return;
		}
		HonamiStoryItemGridItem curItem = Logic.GetCurItem();
		if (curItem == null)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
		}
		else if (curItem.GetBackpackType() != EHonamiStoryBackpackType.Player)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
		}
		else
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
		}
	}
}
