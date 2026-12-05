using System;
using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class ScrollSwitchComponent : HotKeyComponent
{
	private const float THRESHOLD = 0.6f;

	private bool IsTrigger;

	public ScrollSwitchComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		UiNavigationNewController.Instance.FindScrollbar(isNext: true);
	}

	protected override void OnInputAxis(string axisName, float value)
	{
		if (IsTrigger)
		{
			if (value == 0f)
			{
				IsTrigger = false;
			}
		}
		else if (!(Math.Abs(value) <= 0.6f))
		{
			UiNavigationNewController.Instance.FindScrollbar(value < 0f);
			IsTrigger = true;
		}
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		NavigationScrollbarData scrollbarData = viewHandle.GetScrollbarData();
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, scrollbarData.HasActiveScrollbarList());
	}
}
