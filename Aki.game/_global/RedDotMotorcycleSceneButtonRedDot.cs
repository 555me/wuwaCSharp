using System;
using CSharpScript.Game.Common.Event;

public class RedDotMotorcycleSceneButtonRedDot : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.FunctionMotorDevelop;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.MotorDiySceneItemUpdate, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.MotorDiySceneItemUpdate, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return MotorcycleDiyModel.Instance.RedDotHasAnyNewScene();
	}
}
