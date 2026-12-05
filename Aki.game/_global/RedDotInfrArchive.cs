using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Infrastructure;

public class RedDotInfrArchive : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.Infrastructure;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.InfrastructureArchiveTaskUpdate, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.InfrastructurePhoneTaskUpdate, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.InfrastructureArchiveTaskUpdate, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.InfrastructurePhoneTaskUpdate, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return InfrastructureModel.Instance.GetArchiveRedDot();
	}
}
