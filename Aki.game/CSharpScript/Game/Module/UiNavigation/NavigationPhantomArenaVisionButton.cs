using System.Collections.Generic;
using CSharpScript.Game.Module.PhantomArena.Battle.View.Bvb;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationPhantomArenaVisionButton : NavigationButton, INavigationInteractPrevGroup
{
	protected PhantomArenaBattleDetailsViewProxy Proxy;

	public NavigationPhantomArenaVisionButton(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	protected override void OnInit()
	{
		base.OnInit();
		Proxy = UiManager.Instance.GetViewByName(EUiViewName.PhantomArenaBattleDetailsView)?.OpenParam as PhantomArenaBattleDetailsViewProxy;
	}

	public void InteractClickPrevGroup()
	{
		if (Proxy != null)
		{
			Proxy.SetIsInGamepadNavigation(isInGamepadNavigation: false);
		}
	}
}
