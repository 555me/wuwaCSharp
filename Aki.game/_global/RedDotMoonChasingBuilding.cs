using System;
using CSharpScript.Game.Common.Event;

public class RedDotMoonChasingBuilding : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.TrackMoonHandbookUpdate, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.MoonChasingRefreshBuildingRedDot, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.TrackMoonHandbookUpdate, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.MoonChasingRefreshBuildingRedDot, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		ActivityMoonChasingController.Instance.RefreshActivityRedDot();
		return MoonChasingBuildingModel.Instance.CheckAllBuildingRedDotState();
	}
}
