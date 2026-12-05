using System;
using CSharpScript.Game.Common.Event;

public class RedDotMotorcycleTreeTypeTechTabNew : RedDotBase
{
	protected override bool IsMultiple()
	{
		return true;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.MotorDevelopInfoUpdate, (Action)EventCheck);
		EventSystem.Instance.Add<bool>(EEventName.MotorDevelopTechTreeUpdate, OnMotorDevelopTechTreeUpdate);
		EventSystem.Instance.Add(EEventName.MotorDevelopTreeTypeRedDotUpdate, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.MotorDevelopInfoUpdate, (Action)EventCheck);
		EventSystem.Instance.Remove<bool>(EEventName.MotorDevelopTechTreeUpdate, OnMotorDevelopTechTreeUpdate);
		EventSystem.Instance.Remove(EEventName.MotorDevelopTreeTypeRedDotUpdate, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return MotorcycleDevelopModel.Instance.RedDotHasNewTechTree(uId);
	}

	private void OnMotorDevelopTechTreeUpdate(bool isUpdateNode)
	{
		EventCheck();
	}
}
