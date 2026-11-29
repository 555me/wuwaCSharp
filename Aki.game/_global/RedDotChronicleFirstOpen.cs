using System;
using Aki.Game.Module.Chronicle;
using CSharpScript.Game.Common.Event;

public class RedDotChronicleFirstOpen : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.FunctionChronicle;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.OnFunctionOpenUpdateNotify, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.ChronicleFirstOpenRedDotUpdated, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenUpdateNotify, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.ChronicleFirstOpenRedDotUpdated, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		if (FunctionModel.Instance.IsOpen(EFunctionType.Chronicle))
		{
			return ChronicleModel.Instance.GetFirstOpenRedDot();
		}
		return false;
	}
}
