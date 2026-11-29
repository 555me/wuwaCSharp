using System;
using CSharpScript.Game.Common.Event;

public class FragmentMemoryEntranceRedDot : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.FragmentRewardEntranceRedDot, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.FragmentRewardEntranceRedDot, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return FragmentMemoryModel.Instance.GetRedDotState();
	}
}
