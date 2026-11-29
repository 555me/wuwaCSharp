using System.Collections.Generic;
using CSharpScript.Core.Common;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Input.BattleInputData;

public class NormalWorldMotorInputData : BattleInputData
{
	private readonly Dictionary<string, EInputAction> ActionMap = new Dictionary<string, EInputAction>
	{
		["载具漂移"] = EInputAction.跳跃,
		["载具氮气"] = EInputAction.闪避,
		["载具子弹跳"] = EInputAction.技能1,
		["载具子弹跳1"] = EInputAction.攻击,
		["载具退场技和下车"] = EInputAction.大招,
		["通用交互"] = EInputAction.通用交互,
		["载具探索工具"] = EInputAction.幻象1,
		["载具锁定目标"] = EInputAction.锁定目标,
		["载具视角切换"] = EInputAction.瞄准,
		["载具空中抬升"] = EInputAction.走跑切换,
		["载具辅助机攻击"] = EInputAction.攻击
	};

	private readonly Dictionary<string, EInputAxis> AxisMap = new Dictionary<string, EInputAxis>
	{
		["LookUp"] = EInputAxis.LookUp,
		["Turn"] = EInputAxis.Turn,
		["MotorMoveForward"] = EInputAxis.MoveForward,
		["MotorMoveRight"] = EInputAxis.MoveRight,
		["MotorSoarMoveForward"] = EInputAxis.MoveForward,
		["Zoom"] = EInputAxis.Zoom,
		["WheelAxis"] = EInputAxis.WheelAxis
	};

	public NormalWorldMotorInputData()
		: base(EInputDataType.NormalWorldMotor, EInputBindingType.Motor)
	{
	}

	protected override Dictionary<string, EInputAction> OnGetActionMap()
	{
		return ActionMap;
	}

	protected override Dictionary<string, EInputAxis> OnGetAxisMap()
	{
		return AxisMap;
	}

	protected override bool OnCheckActionInAllowFightActionNameList(string actionName, InputActionHandle inputActionHandle)
	{
		if (actionName == "载具辅助机攻击")
		{
			return (SkillButtonUiModel.Instance.GetGamepadDataByType(ESkillButtonGamepadDataType.Motorcycle) as SkillButtonUiMotorcycleGamepadData)?.ShootEnable ?? false;
		}
		return base.OnCheckActionInAllowFightActionNameList(actionName, inputActionHandle);
	}

	protected override bool OnCheckAxisInAllowFightAxisNameList(string axisName, InputAxisHandle inputAxisHandle)
	{
		if (Info.Instance.IsInGamepad())
		{
			if (axisName == "MotorMoveForward")
			{
				return !BattleUiModel.Instance.MotorcycleData.IsMotorSoaring;
			}
			if (axisName == "MotorSoarMoveForward")
			{
				return BattleUiModel.Instance.MotorcycleData.IsMotorSoaring;
			}
		}
		else if (axisName == "MotorSoarMoveForward")
		{
			return false;
		}
		return base.OnCheckAxisInAllowFightAxisNameList(axisName, inputAxisHandle);
	}
}
