using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Activity.ActivityContent.LineCross;

public class LineCrossChallengeRedDot : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshLineCrossChallengeRedDot, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.RefreshLineCrossChallengeRedDot, EventCheckWithUid);
	}

	protected override bool OnCheck(int challengeId = 0)
	{
		return LineCrossModel.Instance.GetChallengeRedDotState(challengeId);
	}
}
