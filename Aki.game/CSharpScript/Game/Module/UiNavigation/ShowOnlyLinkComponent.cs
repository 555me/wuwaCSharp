using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class ShowOnlyLinkComponent : HotKeyComponent
{
	public ShowOnlyLinkComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		TsUiNavigationBehaviorListener focusListener = viewHandle.GetFocusListener();
		if (focusListener == null)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
		}
		else
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, IsLinkListener(((UActorComponent)focusListener).GetOwner()));
		}
	}

	protected override bool OnIsOccupancyFightInput()
	{
		return false;
	}
}
