using System.Collections.Generic;
using CSharpScript.Game.Module.PhantomArena.Battle.View;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationPhantomArenaOpponentFunctionalToggle : NavigationButton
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

	public NavigationPhantomArenaOpponentFunctionalToggle(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	protected override void OnButtonClick()
	{
	}

	protected override void OnNotifyFocusListener(bool isSameListener)
	{
		if (Proxy != null && !isSameListener)
		{
			Proxy.GamepadLogic.HideCardTips();
		}
	}

	protected override bool OnCheckFindOpposite()
	{
		if (Proxy == null)
		{
			return true;
		}
		if (Proxy.GamepadLogic.IsInCardSelectState)
		{
			return false;
		}
		return true;
	}
}
