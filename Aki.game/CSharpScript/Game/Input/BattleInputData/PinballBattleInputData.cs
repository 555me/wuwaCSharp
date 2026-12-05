using System.Collections.Generic;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Input.BattleInputData;

public class PinballBattleInputData : BattleInputData
{
	private readonly Dictionary<string, EInputAction> ActionMap = new Dictionary<string, EInputAction>();

	private readonly Dictionary<string, EInputAxis> AxisMap = new Dictionary<string, EInputAxis>();

	private readonly string[] MatchInputDistributeTag = new string[2] { "FightInputRoot.FightInput.ActionInput", "FightInputRoot.FightInput.AxisInput" };

	public PinballBattleInputData()
		: base(EInputDataType.PinballBattle)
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
