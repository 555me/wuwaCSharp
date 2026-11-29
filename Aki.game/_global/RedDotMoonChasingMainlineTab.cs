using System;
using CSharpScript.Game.Common.Event;

public class RedDotMoonChasingMainlineTab : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.MoonChasingAllQuest;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.MoonChasingRefreshQuestRedDot, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.MoonChasingRefreshQuestRedDot, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		ActivityMoonChasingController.Instance.RefreshActivityRedDot();
		return MoonChasingModel.Instance.CheckMainlineRedDot();
	}
}
