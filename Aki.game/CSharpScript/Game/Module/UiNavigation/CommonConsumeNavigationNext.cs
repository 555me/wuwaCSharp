using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class CommonConsumeNavigationNext : HotKeyComponent
{
	public CommonConsumeNavigationNext(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnRelease(HotKeyMap config)
	{
		UiNavigationNewController.Instance.HandleCommonConsumeNavigation(config.BindButtonTag);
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
		string text = null;
		if (!string.IsNullOrEmpty(bindButtonTag))
		{
			navigationGroup.GroupNameMap.TryGetValue(bindButtonTag, ref text);
		}
		else
		{
			text = navigationGroup.NextGroupName;
		}
		if (string.IsNullOrEmpty(text))
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			return;
		}
		NavigationGroup activeNavigationGroupByNameCheckAll = viewHandle.GetActiveNavigationGroupByNameCheckAll(text);
		if (activeNavigationGroupByNameCheckAll == null)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			return;
		}
		bool isActive = activeNavigationGroupByNameCheckAll.ActiveListenerList.Count > 0;
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive);
	}
}
