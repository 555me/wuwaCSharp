using System.Collections.Generic;

namespace CSharpScript.Game.InputSetting;

public static class InputBindingDefine
{
	[StaticVariableRuleIgnore]
	public static readonly EInputBindingType[] inputBindingTypesArray = new EInputBindingType[4]
	{
		EInputBindingType.Original,
		EInputBindingType.Motor,
		EInputBindingType.MeleeMecha,
		EInputBindingType.RemoteMecha
	};

	[StaticVariableRuleIgnore]
	public static readonly EInputBindingType[] mechaBindingTypesArray = new EInputBindingType[2]
	{
		EInputBindingType.MeleeMecha,
		EInputBindingType.RemoteMecha
	};

	[StaticVariableRuleIgnore]
	public static readonly HashSet<string> mechaExclusiveActionNameSet = new HashSet<string> { "机甲普攻", "机甲闪避", "机甲跳跃", "机甲技能", "机甲大招", "机甲下降", "机甲飞行", "机甲探索工具", "机甲特技" };

	public static bool IsMechaExclusiveAction(string? actionName)
	{
		if (!string.IsNullOrEmpty(actionName))
		{
			return mechaExclusiveActionNameSet.Contains(actionName);
		}
		return false;
	}

	public static bool IsMechaBindingType(EInputBindingType bindingType)
	{
		if ((uint)(bindingType - 2) <= 1u)
		{
			return true;
		}
		return false;
	}
}
