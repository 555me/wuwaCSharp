using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhantomArena;

public class RedDotPhantomArenaShopUpdate : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.RedDotPhantomArenaLimitReward;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnPhantomArenaShopOpen, (Action)EventCheck);
		EventSystem.Instance.Add<IReadOnlySet<int>>(EEventName.RefreshGoodsList, OnRefreshGoodsList);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnPhantomArenaShopOpen, (Action)EventCheck);
		EventSystem.Instance.Remove<IReadOnlySet<int>>(EEventName.RefreshGoodsList, OnRefreshGoodsList);
	}

	protected override bool IsMultiple()
	{
		return true;
	}

	protected override bool OnCheck(int uId = 0)
	{
		return PhantomArenaModel.Instance.CheckShopRedDot(uId);
	}

	private void OnRefreshGoodsList(IReadOnlySet<int> tabSet)
	{
		EventCheck();
	}
}
