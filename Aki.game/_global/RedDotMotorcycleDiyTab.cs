using System;
using CSharpScript.Game.Common.Event;

public class RedDotMotorcycleDiyTab : RedDotBase
{
	protected override bool IsMultiple()
	{
		return true;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.MotorDiyInfoUpdate, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.MotorDiyInfoRedDotUpdate, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.MotorDiySceneItemUpdate, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.MotorDiyInfoUpdate, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.MotorDiyInfoRedDotUpdate, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.MotorDiySceneItemUpdate, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return MotorcycleDiyModel.Instance.RedDotForDiyTab();
	}
}
