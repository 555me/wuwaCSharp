using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Activity.ActivityContent.LineCross;

public class LineCrossGroupRedDot : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshLineCrossGroupRedDot, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.RefreshLineCrossGroupRedDot, EventCheckWithUid);
	}

	protected override bool OnCheck(int groupId)
	{
		return LineCrossModel.Instance.GetGroupRedDotState(groupId);
	}
}
