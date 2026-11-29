using System.Collections.Generic;
using CSharpScript.Game.Module.PhantomArena.Battle.View;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation.New.PhantomArena;

public class NavigationPhantomArenaOwnFunctionalToggle : NavigationButton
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

	public NavigationPhantomArenaOwnFunctionalToggle(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	protected override void OnButtonClick()
	{
	}

	protected override void OnNotifyFocusListener(bool isSameListener)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		int index = int.Parse(ParamList[0]);
		if (Proxy != null && !isSameListener)
		{
			Proxy.GamepadLogic.HideCardTips();
			if (Proxy.GamepadLogic.IsInHandCardSelectState)
			{
				Proxy.GamepadLogic.MoveHandCardToFunctional(index);
			}
			else if (Proxy.GamepadLogic.IsInBattleCardSelectState)
			{
				Proxy.GamepadLogic.MoveBattleCardToFunctional(index);
			}
		}
	}
}
