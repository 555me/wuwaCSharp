using System;
using CSharpScript.Game.Common.Event;

public class RedDotFunctionPhantomExploreSet : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.BattleViewMenu;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RouletteRefreshNew, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RouletteRefreshNew, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		bool flag = RouletteModel.Instance.CheckHasAnyNewItem();
		bool flag2 = PhantomInteractModel.Instance.CheckAnyPhantomInteractUnlockRedDot();
		return flag | flag2;
	}
}
