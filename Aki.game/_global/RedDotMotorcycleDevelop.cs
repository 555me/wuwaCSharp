using System;
using CSharpScript.Game.Common.Event;

public class RedDotMotorcycleDevelop : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.BattleViewMenu;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.MotorDevelopInfoUpdate, (Action)EventCheck);
		EventSystem.Instance.Add<bool>(EEventName.MotorDevelopTechTreeUpdate, OnMotorDevelopTechTreeUpdate);
		EventSystem.Instance.Add(EEventName.MotorDevelopTaskUpdate, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.MotorDevelopTreeTypeRedDotUpdate, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.MotorDiyInfoUpdate, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.MotorDiyInfoRedDotUpdate, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.MotorDiySceneItemUpdate, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.MotorDevelopInfoUpdate, (Action)EventCheck);
		EventSystem.Instance.Remove<bool>(EEventName.MotorDevelopTechTreeUpdate, OnMotorDevelopTechTreeUpdate);
		EventSystem.Instance.Remove(EEventName.MotorDevelopTaskUpdate, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.MotorDevelopTreeTypeRedDotUpdate, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.MotorDiyInfoUpdate, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.MotorDiyInfoRedDotUpdate, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.MotorDiySceneItemUpdate, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		if (!FunctionModel.Instance.IsOpen(EFunctionType.MotorDevelop))
		{
			return false;
		}
		if (!MotorcycleDevelopModel.Instance.RedDotHasLevelUpReward() && !MotorcycleDevelopModel.Instance.RedDotHasAnyNewTechTree() && !MotorcycleDevelopModel.Instance.RedDotHasUpgradableTechNode(null) && !MotorcycleDevelopModel.Instance.RedDotCanGetAnyTaskReward())
		{
			return MotorcycleDiyModel.Instance.RedDotForDiyTab();
		}
		return true;
	}

	private void OnMotorDevelopTechTreeUpdate(bool isUpdateNode)
	{
		EventCheck();
	}
}
