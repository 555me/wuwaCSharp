using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PermanentRogue;

public class RedDotRogueResSkillTree : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.PermanentRogueSeasonRedDotUpdate, EventCheckWithUid);
		EventSystem.Instance.Add<int>(EEventName.PermanentRogueSkillCurrencyRedDotUpdate, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.PermanentRogueSeasonRedDotUpdate, EventCheckWithUid);
		EventSystem.Instance.Remove<int>(EEventName.PermanentRogueSkillCurrencyRedDotUpdate, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return ActivityPermanentRogueModel.Instance.CheckSkillTreeRedDot(uId);
	}
}
