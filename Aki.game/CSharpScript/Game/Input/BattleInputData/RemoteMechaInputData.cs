using System.Collections.Generic;
using CSharpScript.Game.InputSetting;

namespace CSharpScript.Game.Input.BattleInputData;

public class RemoteMechaInputData : BattleInputData
{
	private readonly Dictionary<string, EInputAction> ActionMap = new Dictionary<string, EInputAction>
	{
		["机甲普攻"] = EInputAction.攻击,
		["机甲闪避"] = EInputAction.闪避,
		["机甲跳跃"] = EInputAction.跳跃,
		["机甲技能"] = EInputAction.技能1,
		["机甲大招"] = EInputAction.大招,
		["机甲下降"] = EInputAction.下降,
		["机甲飞行"] = EInputAction.幻象2,
		["机甲探索工具"] = EInputAction.幻象1,
		["机甲特技"] = EInputAction.瞄准,
		["锁定目标"] = EInputAction.锁定目标,
		["通用交互"] = EInputAction.通用交互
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

	public RemoteMechaInputData()
		: base(EInputDataType.RemoteMecha, EInputBindingType.RemoteMecha)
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
}
