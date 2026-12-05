using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PermanentRogue;

public class RedDotRogueResIllustratedTokenTab : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.RogueResIllustrated;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.PermanentRogueRewardUpdate, (Action)EventCheck);
		EventSystem.Instance.Add<int>(EEventName.PermanentRogueSeasonRedDotUpdate, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.PermanentRogueRewardUpdate, (Action)EventCheck);
		EventSystem.Instance.Remove<int>(EEventName.PermanentRogueSeasonRedDotUpdate, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return ActivityPermanentRogueModel.Instance.GetHaveTokenAward(uId);
	}
}
