using System.Collections.Generic;
using CSharpScript.Game.Module.PhantomArena.Battle.View;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationPhantomArenaCardToggle : NavigationButton
{
	protected PhantomArenaBattleProxy ProxyInternal;

	protected PhantomArenaBattleProxy Proxy
	{
		get
		{
			if (ProxyInternal == null)
			{
				ProxyInternal = UiManager.Instance.GetViewByName(EUiViewName.PhantomArenaBattleView)?.OpenParam as PhantomArenaBattleProxy;
			}
			return ProxyInternal;
		}
	}

	public NavigationPhantomArenaCardToggle(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	protected override void OnNotifyFocusListener(bool isSameListener)
	{
		if (Proxy != null && !isSameListener)
		{
			Proxy.GamepadLogic.HideCardTips();
		}
	}
}
