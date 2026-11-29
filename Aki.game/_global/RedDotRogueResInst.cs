using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PermanentRogue;

public class RedDotRogueResInst : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.PermanentRogueSeasonRedDotUpdate, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.PermanentRogueSeasonRedDotUpdate, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return ActivityPermanentRogueModel.Instance.CheckDungeonRedDot(uId);
	}
}
