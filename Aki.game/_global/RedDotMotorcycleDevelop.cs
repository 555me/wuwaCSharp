using System;
using Aki.Game.RedDot.RedDots.VehicleSystem;
using CSharpScript.Game.Common.Event;

public class RedDotMotorcycleDevelop : RedDotVehicleBase
{
	protected override void AddCheckEvent()
	{
		base.AddCheckEvent();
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
		base.RemoveCheckEvent();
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
		return MotorcycleDevelopModel.Instance.HasMotorcycleDevelopRedDot();
	}

	protected override void OnFunctionOpenUpdate(EFunctionType functionType, bool isOpen)
	{
		if (functionType == EFunctionType.MotorDevelop)
		{
			EventCheck();
		}
	}

	private void OnMotorDevelopTechTreeUpdate(bool isUpdateNode)
	{
		EventCheck();
	}
}
