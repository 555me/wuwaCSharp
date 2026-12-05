using System;
using CSharpScript.Game.Common.Event;

public class RedDotBattlePass : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.BattleViewMenu;
	}

	protected override void AddActiveEvents()
	{
		EventSystem.Instance.Add(EEventName.UpdateBattlePassTaskEvent, (Action)OnActiveEvent);
	}

	protected override void AddDisActiveEvents()
	{
		EventSystem.Instance.Add(EEventName.OnBattlePassExpireEvent, (Action)OnDisActiveEvent);
	}
}
