using System.Collections.Generic;
using CSharpScript.Game.Ui;
using CSharpScript.Game.Ui.PhoneMessage.View;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationChatPhraseToggle : NavigationButton
{
	protected PhoneSystemChatProxy ProxyInternal;

	protected PhoneSystemChatProxy Proxy
	{
		get
		{
			if (ProxyInternal == null && UiManager.Instance.GetViewByName(EUiViewName.PhoneMsgPanelViewBig) is PhoneMsgPanelViewBig phoneMsgPanelViewBig)
			{
				ProxyInternal = phoneMsgPanelViewBig.GetProxy();
			}
			return ProxyInternal;
		}
	}

	public NavigationChatPhraseToggle(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	protected override void OnNotifyFocusListener(bool isSameListener)
	{
		if (Proxy != null && !isSameListener)
		{
			Proxy.SetChatSelectPanelBlackMarkEnable(isEnable: true);
		}
	}
}
