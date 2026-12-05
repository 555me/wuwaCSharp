using System;
using CSharpScript.Game.Common.Event;

public class RedDotFlagChallengeBattleBuffNewlyUnlocked : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnFlagChallengeBattleBuffNewlyUnlock, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnFlagChallengeBattleBuffNewlyUnlock, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return false;
	}
}
