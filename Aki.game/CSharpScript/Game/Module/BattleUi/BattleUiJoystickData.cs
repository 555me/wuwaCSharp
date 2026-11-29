using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.BattleUi;

public class BattleUiJoystickData
{
	private const float WALK_TO_RUN_RATE = 0.3f;

	private float ForceWalkRunRate = -1f;

	private List<ITagTask> SwitchJoystickTasks = new List<ITagTask>();

	private HashSet<int> ForceRoundJoystickTagSet = new HashSet<int>();

	public void Init()
	{
	}

	public void Clear()
	{
		ForceWalkRunRate = -1f;
		ClearTasks();
	}

	public void OnLeaveLevel()
	{
		ClearTasks();
	}

	public void EnterVehicle(VehiclePassengerInfo info)
	{
		if (!info.IsRolePassenger(control: true))
		{
			return;
		}
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(((ObjectBase)(info.VehicleEntity?)).Id ?? 0);
		if (entityById != null && entityById.Valid)
		{
			BaseTagComponent component = ((Entity)entityById.Entity).GetComponent<BaseTagComponent>();
			foreach (string item2 in ConfigCommonParamById.GetStringArrayConfig("VehicleRoundJoystickTriggerTags"))
			{
				int tagIdByName = GameplayTagUtils.GetTagIdByName(item2);
				if (component.HasTag(tagIdByName))
				{
					ForceRoundJoystickTagSet.Add(tagIdByName);
				}
				ITagTask item = component.ListenForTagAddOrRemove(tagIdByName, OnEnableRoundJoystick);
				SwitchJoystickTasks.Add(item);
			}
		}
		RefreshMotorMobileButtonLayout();
	}

	public void LeaveVehicle(VehiclePassengerInfo info)
	{
		ClearTasks();
	}

	private void OnEnableRoundJoystick(int tagId, bool tagExists)
	{
		if (tagExists)
		{
			ForceRoundJoystickTagSet.Add(tagId);
		}
		else
		{
			ForceRoundJoystickTagSet.Remove(tagId);
		}
		RefreshMotorcycleRoundJoystick();
	}

	public void RefreshMotorcycleRoundJoystick(bool? isRoundJoystickButtonLayout = null)
	{
		bool motorMobileButtonLayout = GetMotorMobileButtonLayout(isRoundJoystickButtonLayout);
		bool isRoundJoystick = (ForceRoundJoystickTagSet.Count > 0) | motorMobileButtonLayout;
		BattleUiModel.Instance.MotorcycleData.SetIsRoundJoystick(isRoundJoystick);
	}

	public void RefreshMotorMobileSkillButtonLayout(bool? isRoundJoystickButtonLayout = null)
	{
		bool motorMobileButtonLayout = GetMotorMobileButtonLayout(isRoundJoystickButtonLayout);
		BattleUiModel.Instance.MotorcycleData.SetIsRoundJoystickButtonLayout(motorMobileButtonLayout);
	}

	public void RefreshMotorMobileButtonLayout(bool? isRoundJoystickButtonLayout = null)
	{
		RefreshMotorMobileSkillButtonLayout(isRoundJoystickButtonLayout);
		RefreshMotorcycleRoundJoystick(isRoundJoystickButtonLayout);
	}

	private bool GetMotorMobileButtonLayout(bool? isRoundJoystickButtonLayout = null)
	{
		if (isRoundJoystickButtonLayout.HasValue)
		{
			return isRoundJoystickButtonLayout.Value;
		}
		return GameSettingsManager.Instance.GetCurrentValue(EFunction.MotorMobileButtonLayout) == 0;
	}

	private void ClearTasks()
	{
		foreach (ITagTask switchJoystickTask in SwitchJoystickTasks)
		{
			switchJoystickTask.EndTask();
		}
		SwitchJoystickTasks.Clear();
		ForceRoundJoystickTagSet.Clear();
	}

	public void SetForceWalkRunRate(float value = -1f)
	{
		ForceWalkRunRate = value;
		EventSystem.Instance.Emit(EEventName.OnJoystickWalkRunRateChanged);
	}

	public float GetWalkRunRate()
	{
		if (ForceWalkRunRate >= 0f)
		{
			return ForceWalkRunRate;
		}
		return GameSettingsManager.Instance.GetCurrentValueFloat(EFunction.WalkOrRunRate) ?? 0.3f;
	}
}
