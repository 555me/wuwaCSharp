namespace CSharpScript.Game.Module.UiNavigation;

public class BagTagNavigationNextComponent : NavigationGroupNextComponent
{
	public BagTagNavigationNextComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		TsUiNavigationBehaviorListener focusListener = viewHandle.GetFocusListener();
		if (focusListener == null)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			return;
		}
		NavigationGroup navigationGroup = focusListener.GetNavigationGroup();
		string bindButtonTag = GetBindButtonTag();
		string value = null;
		if (!string.IsNullOrEmpty(bindButtonTag))
		{
			navigationGroup.GroupNameMap.TryGetValue(bindButtonTag, ref value);
		}
		else
		{
			value = navigationGroup.NextGroupName;
		}
		if (string.IsNullOrEmpty(value))
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			return;
		}
		NavigationGroup navigationGroupByName = viewHandle.GetNavigationGroupByName(navigationGroup.NextGroupName);
		if (navigationGroupByName == null)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
		}
		else
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, navigationGroupByName.DefaultListener?.IsScrollOrLayoutActive() ?? false);
		}
	}
}
