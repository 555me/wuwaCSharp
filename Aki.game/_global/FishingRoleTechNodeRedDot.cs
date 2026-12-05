using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingRoleTechNodeRedDot : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.OnFishingTechNodeRefresh, EventCheckWithUid);
		EventSystem.Instance.Add<int>(EEventName.OnFishingTechNodeRedDotRefresh, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnFishingTechNodeRefresh, EventCheckWithUid);
		EventSystem.Instance.Remove<int>(EEventName.OnFishingTechNodeRedDotRefresh, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return FishingModel.Instance.GetTechNodeCanLevelUp(uId);
	}
}
