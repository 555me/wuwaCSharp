using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Input.BattleInputData;

public class SurvivorsRogueInputData : BattleInputData
{
	private readonly Dictionary<string, EInputAction> ActionMap = new Dictionary<string, EInputAction>
	{
		["技能1"] = EInputAction.技能1,
		["闪避"] = EInputAction.闪避,
		["走跑切换"] = EInputAction.走跑切换
	};

	private readonly Dictionary<string, EInputAxis> AxisMap = new Dictionary<string, EInputAxis>
	{
		["MoveForward"] = EInputAxis.MoveForward,
		["MoveRight"] = EInputAxis.MoveRight
	};

	private readonly string[] AllowActionNameList = new string[3] { "轮盘2", "幻象探索选择界面", "角色选择界面" };

	private readonly string[] MatchInputDistributeTag = new string[3] { "FightInputRoot.FightInput.ActionInput", "FightInputRoot.FightInput.AxisInput", "UiInputRoot.ShortcutKeyTag" };

	public SurvivorsRogueInputData()
		: base(EInputDataType.SurvivorsRogue)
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
