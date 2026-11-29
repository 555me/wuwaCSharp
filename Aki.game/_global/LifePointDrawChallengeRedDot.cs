using CSharpScript.Game.Common.Event;

public class LifePointDrawChallengeRedDot : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshLifePointDrawChallengeRedDot, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.RefreshLifePointDrawChallengeRedDot, EventCheckWithUid);
	}

	protected override bool OnCheck(int challengeId)
	{
		return LifePointDrawModel.Instance.GetChallengeRedDotState(challengeId);
	}
}
