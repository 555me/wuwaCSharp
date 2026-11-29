using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.TrapDefense;

public class RedDotTrapDefenseRougeModeOpen : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.TrapDefenseRougeLevel;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RedDotUpdateTrapDefenseRougeModeOpen, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RedDotUpdateTrapDefenseRougeModeOpen, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return TrapDefenseModel.Instance.RougeModeData.RedDotModeOpen();
	}
}
