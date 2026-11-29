using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Activity.ActivityContent.FunPlay;

public class RedDotActivityFunPlay : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshActivityFunPlayRedDot, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.RefreshActivityFunPlayRedDot, EventCheckWithUid);
	}

	protected override bool OnCheck(int challengeId)
	{
		return ActivityFunPlayModel.Instance.GetChallengeData(challengeId)?.GetRedPoint() ?? false;
	}
}
