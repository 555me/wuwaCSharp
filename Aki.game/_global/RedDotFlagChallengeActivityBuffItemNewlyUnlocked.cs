using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.FlagChallenge;

public class RedDotFlagChallengeActivityBuffItemNewlyUnlocked : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.OnFlagChallengeBuffNewlyUnlockHintChanged, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnFlagChallengeBuffNewlyUnlockHintChanged, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		if (uId == 0)
		{
			return false;
		}
		int buffActivityId = FlagChallengeUtils.GetBuffActivityId(uId);
		return FlagChallengeModel.Instance.GetFlagChallengeData(buffActivityId)?.IsBuffNewlyUnlocked(uId) ?? false;
	}
}
