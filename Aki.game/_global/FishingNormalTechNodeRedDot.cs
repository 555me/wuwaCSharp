using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingNormalTechNodeRedDot : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.FishingNormalTech;
	}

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
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		FishingTech fishingTechById = FishingConfig.Instance.GetFishingTechById(uId);
		if (fishingTechById.Type == 4 || fishingTechById.Type == 5)
		{
			return false;
		}
		return FishingModel.Instance.GetTechNodeCanLevelUp(uId);
	}
}
