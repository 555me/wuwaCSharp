using CSharpScript.Game.Common.Event;

public class RedDotFlagChallengeActivityLevelNewlyUnlocked : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.OnFlagChallengeLevelNewlyUnlock, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnFlagChallengeLevelNewlyUnlock, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return false;
	}
}
