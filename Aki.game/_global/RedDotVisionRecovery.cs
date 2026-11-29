using System;
using CSharpScript.Game.Common.Event;

public class RedDotVisionRecovery : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnVisionRecoveryStorage, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnVisionRecoveryStorage, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		if (!PhantomBattleModel.Instance.GetVisionRecoveryBatchRedDot())
		{
			return PhantomBattleModel.Instance.GetVisionRecoveryBatchAimRedDot();
		}
		return true;
	}
}
