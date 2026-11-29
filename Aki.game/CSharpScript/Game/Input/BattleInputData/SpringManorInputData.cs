using System.Collections.Generic;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Input.BattleInputData;

public class SpringManorInputData : BattleInputData
{
	private readonly Dictionary<string, EInputAction> ActionMap = new Dictionary<string, EInputAction>
	{
		["跳跃"] = EInputAction.跳跃,
		["走跑切换"] = EInputAction.走跑切换,
		["闪避"] = EInputAction.闪避,
		["通用交互"] = EInputAction.通用交互,
		["下降"] = EInputAction.下降
	};

	private readonly Dictionary<string, EInputAxis> AxisMap = new Dictionary<string, EInputAxis>
	{
		["LookUp"] = EInputAxis.LookUp,
		["Turn"] = EInputAxis.Turn,
		["MoveForward"] = EInputAxis.MoveForward,
		["MoveRight"] = EInputAxis.MoveRight,
		["Zoom"] = EInputAxis.Zoom,
		["WheelAxis"] = EInputAxis.WheelAxis
	};

	private readonly HashSet<string> AllowActionNameSet = new HashSet<string> { "任务追踪", "切换交互", "任务", "玩法放弃", "幻象探索选择界面", "轮盘2", "切换角色1", "切换角色2", "切换角色3" };

	private readonly string[] MatchInputDistributeTag = new string[3] { "FightInputRoot.FightInput.ActionInput", "FightInputRoot.FightInput.AxisInput", "UiInputRoot.ShortcutKeyTag" };

	public SpringManorInputData()
		: base(EInputDataType.SpringManor)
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
		if (AllowActionNameSet.Contains(actionName))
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
