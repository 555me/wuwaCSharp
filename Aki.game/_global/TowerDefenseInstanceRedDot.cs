using System;
using CSharpScript.Game.Common.Event;

public class TowerDefenseInstanceRedDot : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.TowerDefenseOnInstanceInfoUpdateNotify, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.TowerDefenseOnInstanceInfoUpdateNotify, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return TowerDefenseController.Instance.CheckHasNewStage();
	}
}
