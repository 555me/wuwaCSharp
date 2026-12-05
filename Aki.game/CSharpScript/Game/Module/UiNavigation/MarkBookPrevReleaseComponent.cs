using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class MarkBookPrevReleaseComponent : HotKeyComponent
{
	public MarkBookPrevReleaseComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnRelease(HotKeyMap config)
	{
		UiNavigationNewController.Instance.BookMarkNavigation((ELGUINavigationDirection)3, GetBindButtonTag());
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		string bindButtonTag = GetBindButtonTag();
		if (!string.IsNullOrEmpty(bindButtonTag))
		{
			NavigationGroup groupConfig = viewHandle.GetActiveListenerByTag(bindButtonTag)?.GetNavigationGroup();
			List<TsUiNavigationBehaviorListener> markBookActiveListenerList = UiNavigationNewController.Instance.GetMarkBookActiveListenerList(groupConfig);
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, markBookActiveListenerList.Count > 1);
		}
	}
}
