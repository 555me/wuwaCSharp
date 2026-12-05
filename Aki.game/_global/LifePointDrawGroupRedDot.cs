using CSharpScript.Game.Common.Event;

public class LifePointDrawGroupRedDot : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshLifePointDrawGroupRedDot, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.RefreshLifePointDrawGroupRedDot, EventCheckWithUid);
	}

	protected override bool OnCheck(int groupId)
	{
		return LifePointDrawModel.Instance.GetGroupRedDotState(groupId);
	}
}
