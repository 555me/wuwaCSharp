using System;
using CSharpScript.Game.Common.Event;

public class RedDotMotorcycleTechTreeTab : RedDotBase
{
	protected override bool IsMultiple()
	{
		return true;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.MotorDevelopInfoUpdate, (Action)EventCheck);
		EventSystem.Instance.Add<bool>(EEventName.MotorDevelopTechTreeUpdate, OnMotorDevelopTechTreeUpdate);
		EventSystem.Instance.Add(EEventName.MotorDevelopTaskUpdate, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.MotorDevelopTreeTypeRedDotUpdate, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.MotorDevelopInfoUpdate, (Action)EventCheck);
		EventSystem.Instance.Remove<bool>(EEventName.MotorDevelopTechTreeUpdate, OnMotorDevelopTechTreeUpdate);
		EventSystem.Instance.Remove(EEventName.MotorDevelopTaskUpdate, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.MotorDevelopTreeTypeRedDotUpdate, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		bool flag = MotorcycleDevelopModel.Instance.RedDotHasAnyNewTechTree();
		bool flag2 = MotorcycleDevelopModel.Instance.RedDotHasUpgradableTechNode(null);
		return flag | flag2;
	}

	private void OnMotorDevelopTechTreeUpdate(bool isUpdateNode)
	{
		EventCheck();
	}
}
