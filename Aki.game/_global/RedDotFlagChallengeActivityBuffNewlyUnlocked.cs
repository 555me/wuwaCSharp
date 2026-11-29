using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.FlagChallenge;

public class RedDotFlagChallengeActivityBuffNewlyUnlocked : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.OnFlagChallengeBuffNewlyUnlock, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnFlagChallengeBuffNewlyUnlock, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return FlagChallengeModel.Instance.GetFlagChallengeData(uId)?.HasBuffNewlyUnlocked() ?? false;
	}
}
