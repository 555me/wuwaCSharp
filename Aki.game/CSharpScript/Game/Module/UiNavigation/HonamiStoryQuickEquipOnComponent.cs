using Aki.Config;
using CSharpScript.Game.Module.HonamiStory;

namespace CSharpScript.Game.Module.UiNavigation;

public class HonamiStoryQuickEquipOnComponent : HonamiStoryComponentBase
{
	public HonamiStoryQuickEquipOnComponent(int hotKeyMapIndex)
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
			Logic.QuickEquipOn();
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
			return;
		}
		HonamiStoryItemDataBase? data = curItem.GetData();
		if (data != null && data.GetItemType() == EHonamiStoryItemType.Normal)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			return;
		}
		EHonamiStoryBackpackType backpackType = curItem.GetBackpackType();
		if (backpackType == EHonamiStoryBackpackType.Backpack || backpackType == EHonamiStoryBackpackType.Inventory)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
		}
		else
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
		}
	}
}
