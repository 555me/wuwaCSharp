using Aki.Config;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.UiNavigation;

public class RouletteNavigationComponent : HotKeyComponent
{
	private TsUiNavigationBehaviorListener? Listener;

	private bool IsPressSuccess;

	public RouletteNavigationComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		Listener = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener();
		IsPressSuccess = UiNavigationNewController.Instance.Interact(bPress: true, config.Id);
	}

	protected override void OnRelease(HotKeyMap config)
	{
		TsUiNavigationBehaviorListener currentNavigationFocusListener = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener();
		bool flag = UiNavigationNewController.Instance.Interact(bPress: false, config.Id);
		if ((Listener == currentNavigationFocusListener && IsPressSuccess) & flag)
		{
			EventSystem.Instance.Emit(EEventName.RouletteNavigationComponentEmit);
		}
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		TsUiNavigationBehaviorListener focusListener = viewHandle.GetFocusListener();
		if (focusListener != null && focusListener.GroupName == "Group1")
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
		}
		else
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
		}
	}
}
