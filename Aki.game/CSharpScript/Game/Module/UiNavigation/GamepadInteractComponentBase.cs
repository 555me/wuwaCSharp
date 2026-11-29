using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class GamepadInteractComponentBase : HotKeyComponent
{
	public GamepadInteractComponentBase(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		if (!viewHandle.HasGamepadControlMouse())
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			return;
		}
		TsUiNavigationPanelConfig? mainPanel = viewHandle.MainPanel;
		bool? flag;
		if (mainPanel == null)
		{
			flag = null;
		}
		else
		{
			UUIItem? gamepadMouseItem = mainPanel.GamepadMouseItem;
			flag = ((gamepadMouseItem != null) ? new bool?(gamepadMouseItem.IsUIActiveInHierarchy()) : ((bool?)null));
		}
		bool? flag2 = flag;
		bool valueOrDefault = flag2 == true;
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, valueOrDefault);
	}
}
