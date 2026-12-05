using System.Collections.Generic;

namespace CSharpScript.Game.Input.BattleInputData;

public class NormalWorldInputData : BattleInputData
{
	private readonly Dictionary<string, EInputAction> ActionMap = new Dictionary<string, EInputAction>
	{
		["跳跃"] = EInputAction.跳跃,
		["攀爬"] = EInputAction.攀爬,
		["走跑切换"] = EInputAction.走跑切换,
		["攻击"] = EInputAction.攻击,
		["闪避"] = EInputAction.闪避,
		["技能1"] = EInputAction.技能1,
		["幻象1"] = EInputAction.幻象1,
		["大招"] = EInputAction.大招,
		["幻象2"] = EInputAction.幻象2,
		["通用交互"] = EInputAction.通用交互,
		["锁定目标"] = EInputAction.锁定目标,
		["瞄准"] = EInputAction.瞄准,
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

	public NormalWorldInputData()
		: base(EInputDataType.NormalWorld)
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
