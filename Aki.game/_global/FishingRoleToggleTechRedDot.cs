using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingRoleToggleTechRedDot : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.FishingRoleTech;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<EFishingTechNodeType>(EEventName.OnFishingRoleTechRefresh, OnFishingRoleTechRefresh);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<EFishingTechNodeType>(EEventName.OnFishingRoleTechRefresh, OnFishingRoleTechRefresh);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return FishingModel.Instance.GetRoleTechNodeCanLevelUp((EFishingTechNodeType)uId);
	}

	private void OnFishingRoleTechRefresh(EFishingTechNodeType type)
	{
		EventCheckWithUid((int)type);
	}
}
