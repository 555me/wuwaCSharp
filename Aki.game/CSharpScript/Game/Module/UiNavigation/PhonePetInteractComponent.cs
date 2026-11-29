using System;
using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class PhonePetInteractComponent : HotKeyComponent
{
	private Action? InteractAction;

	public PhonePetInteractComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	public void SetDataCallback(Func<object> callback)
	{
		InteractAction = () =>
		{
			callback();
		};
	}

	protected override void OnPress(HotKeyMap config)
	{
		InteractAction?.Invoke();
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, InteractAction != null);
	}

	protected override bool OnIsOccupancyFightInput()
	{
		return false;
	}

	protected override void OnClear()
	{
		base.OnClear();
		InteractAction = null;
	}
}
