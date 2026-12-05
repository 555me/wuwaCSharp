using System;
using CSharpScript.Game.Common.Event;

public class RedDotBattlePassPayButton : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.BattlePass;
	}

	protected override bool OnCheck(int uId = 0)
	{
		if (BattlePassModel.Instance.PayButtonRedDotState || !BattlePassModel.Instance.HadEnter)
		{
			return BattlePassModel.Instance.GetInTimeRange();
		}
		return false;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.BattlePassHadEnterUpdate, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.BattlePassHadEnterUpdate, (Action)EventCheck);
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
