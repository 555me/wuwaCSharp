using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Input.BattleInputData;

public class TrapDefenseInputData : BattleInputData
{
	private readonly Dictionary<string, EInputAction> ActionMap = new Dictionary<string, EInputAction>
	{
		["塔防跳跃"] = EInputAction.跳跃,
		["塔防走跑切换"] = EInputAction.走跑切换,
		["塔防射击"] = EInputAction.攻击,
		["塔防冲刺"] = EInputAction.闪避,
		["塔防道具"] = EInputAction.幻象1
	};

	private readonly Dictionary<string, EInputAxis> AxisMap = new Dictionary<string, EInputAxis>
	{
		["LookUp"] = EInputAxis.LookUp,
		["Turn"] = EInputAxis.Turn,
		["TrapDefenseMoveForward"] = EInputAxis.MoveForward,
		["TrapDefenseMoveRight"] = EInputAxis.MoveRight,
		["TrapDefenseZoom"] = EInputAxis.Zoom,
		["WheelAxis"] = EInputAxis.WheelAxis
	};

	private readonly string[] AllowActionNameList = new string[4] { "塔防轮盘", "塔防道具", "塔防旋转", "塔防回收机关" };

	private readonly string[] MatchInputDistributeTag = new string[3] { "FightInputRoot.FightInput.ActionInput", "FightInputRoot.FightInput.AxisInput", "UiInputRoot.ShortcutKeyTag" };

	public TrapDefenseInputData()
		: base(EInputDataType.TrapDefense)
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
		if (ActionMap.ContainsKey(actionName))
		{
			return true;
		}
		string inputDistributeTag = inputActionHandle.GetInputDistributeTag();
		if (string.IsNullOrEmpty(inputDistributeTag) || !InputDistributeModel.Instance.IsTagMatchInputDistributeTags(inputDistributeTag, MatchInputDistributeTag, bExactMatch: true))
		{
			return true;
		}
		if (Array.IndexOf(AllowActionNameList, actionName) >= 0)
		{
			return true;
		}
		return false;
	}

	protected override bool OnCheckAxisInAllowFightAxisNameList(string axisName, InputAxisHandle inputAxisHandle)
	{
		if (AxisMap.ContainsKey(axisName))
		{
			return true;
		}
		string inputDistributeTag = inputAxisHandle.GetInputDistributeTag();
		if (string.IsNullOrEmpty(inputDistributeTag) || !InputDistributeModel.Instance.IsTagMatchInputDistributeTags(inputDistributeTag, MatchInputDistributeTag, bExactMatch: true))
		{
			return true;
		}
		return false;
	}
}
