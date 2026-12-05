using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.CommonH5;

public class CommonH5RedDot : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RefreshCommonH5ActivityRedDot, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonH5ActivityRedDot, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return CommonH5Model.Instance.GetRedDotState();
	}
}
