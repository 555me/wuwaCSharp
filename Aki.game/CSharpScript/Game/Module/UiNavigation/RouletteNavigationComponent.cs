using Aki.Config;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.UiNavigation;

public class RouletteNavigationComponent : HotKeyComponent
{
	public delegate string Delegate_GetActiveGroup();

	private Delegate_GetActiveGroup? GetActiveGroup;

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
		bool isActive = GetActiveGroup == null || focusListener?.GroupName == GetActiveGroup();
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive);
	}

	public void SetGetActiveGroupCallback(Delegate_GetActiveGroup getActiveGroup)
	{
		GetActiveGroup = getActiveGroup;
	}
}
