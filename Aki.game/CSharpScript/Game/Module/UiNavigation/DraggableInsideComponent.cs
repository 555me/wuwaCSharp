namespace CSharpScript.Game.Module.UiNavigation;

public class DraggableInsideComponent : DraggableComponent
{
	public DraggableInsideComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		string bindButtonTag = GetBindButtonTag();
		if (!StringUtils.IsEmpty(bindButtonTag))
		{
			TsUiNavigationBehaviorListener focusListener = viewHandle.GetFocusListener();
			if (focusListener == null)
			{
				SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			}
			else
			{
				SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, UiNavigationNewController.Instance.GetFocusListenerInsideListenerByTag(focusListener, bindButtonTag)?.IsListenerActive() ?? false);
			}
		}
	}
}
