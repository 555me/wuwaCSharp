using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.TrapDefense;

public class RedDotTrapDefenseBdBuffNewUnlock : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.TrapDefenseBdSum;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RedDotUpdateTrapDefenseBdBuffNewUnlock, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RedDotUpdateTrapDefenseBdBuffNewUnlock, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return TrapDefenseModel.Instance.RougeModeData.RedDotNewUnlockBdBuff();
	}
}
