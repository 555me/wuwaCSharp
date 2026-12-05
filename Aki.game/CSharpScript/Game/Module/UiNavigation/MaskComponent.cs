using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class MaskComponent : HotKeyComponent
{
	public MaskComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		USceneComponent rootComponent = ((UActorComponent)RootItem.GetRootCanvas()).GetOwner().RootComponent;
		UUIItem val = (UUIItem)(object)((rootComponent is UUIItem) ? rootComponent : null);
		if (val != null)
		{
			UiNavigationNewController.Instance.SimulateClickItem(val, null);
		}
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
	}
}
