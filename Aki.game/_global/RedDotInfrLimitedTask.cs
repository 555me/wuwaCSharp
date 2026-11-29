using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Infrastructure;

public class RedDotInfrLimitedTask : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.Infrastructure;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.InfrastructureActivityTaskDataUpdate, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.InfrastructureActivityTaskDataUpdate, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return InfrastructureModel.Instance.GetActivityData()?.GetLimitedTaskReadDot() ?? false;
	}
}
