using System;
using CSharpScript.Game.Common.Event;

public class RedDotVisionRefine : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnVisionRefineStorage, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.RedDotStart, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnVisionRefineStorage, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.RedDotStart, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return PhantomBattleModel.Instance.GetVisionRefineRedDot();
	}
}
