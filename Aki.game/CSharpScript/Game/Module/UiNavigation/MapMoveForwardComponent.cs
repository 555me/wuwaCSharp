using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.WorldMap;

namespace CSharpScript.Game.Module.UiNavigation;

public class MapMoveForwardComponent : HotKeyComponent
{
	public MapMoveForwardComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnInit()
	{
		string axisName = GetAxisName();
		WorldMapModel.Instance.WorldMapAxisInteractValidation.InitAxisLock(axisName);
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		TsUiNavigationBehaviorListener focusListener = viewHandle.GetFocusListener();
		if (focusListener == null)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
			return;
		}
		NavigationGroup navigationGroup = focusListener.GetNavigationGroup();
		if (StringUtils.IsEmpty(navigationGroup.GroupName))
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
		}
		else if (navigationGroup.GroupName != "GroupCursor")
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
		}
		else
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
		}
	}

	protected override void OnInputAxis(string axisName, float value)
	{
		WorldMapAxisInteractValidation worldMapAxisInteractValidation = WorldMapModel.Instance.WorldMapAxisInteractValidation;
		worldMapAxisInteractValidation.InputAxis(axisName, value);
		if (!worldMapAxisInteractValidation.IsInValid)
		{
			EventSystem.Instance.Emit(EEventName.NavigationTriggerMapForward, value);
		}
	}
}
