using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RedDotRoverlikeQuestRewardBtn : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RoverlikeQuestTaskUpdate, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RoverlikeQuestTaskUpdate, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return (RoverlikeActivityController.Instance?.GetCurrentActivityData())?.QuestData.HasRedDot() ?? false;
	}
}
