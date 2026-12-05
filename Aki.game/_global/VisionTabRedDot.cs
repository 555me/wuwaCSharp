using CSharpScript.Game.Common.Event;

public class VisionTabRedDot : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshVisionEquipRedPoint, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.RefreshVisionEquipRedPoint, EventCheckWithUid);
	}

	protected override bool IsMultiple()
	{
		return true;
	}

	protected override bool OnCheck(int uId = 0)
	{
		if (!VisionRecommendModel.Instance.CheckVisionOneKeyEquipRedDot(uId))
		{
			return VisionEquipGroupModel.Instance.GetVisionGroupFirstOpenState();
		}
		return true;
	}
}
