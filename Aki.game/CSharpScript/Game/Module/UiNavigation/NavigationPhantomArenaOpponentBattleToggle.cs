using System.Collections.Generic;
using CSharpScript.Game.Module.PhantomArena.Battle.View;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationPhantomArenaOpponentBattleToggle : NavigationButton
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

	public bool IsInSkillInteract
	{
		get
		{
			if (Proxy != null)
			{
				int index = int.Parse(ParamList[0]);
				return Proxy.GamepadLogic.IsInSkillInteractByOpponentIndex(index);
			}
			return false;
		}
	}

	public NavigationPhantomArenaOpponentBattleToggle(ULGUIBehaviour selectable, string type, List<string> paramList)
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
		if (Proxy.SkillTriggerMask.IsInSkillInteract)
		{
			return IsInSkillInteract;
		}
		return true;
	}

	public void SwitchBattleCardTips()
	{
		if (Proxy != null)
		{
			int index = int.Parse(ParamList[0]);
			Proxy.GamepadLogic.SwitchOpponentBattleCardTips(index);
		}
	}
}
