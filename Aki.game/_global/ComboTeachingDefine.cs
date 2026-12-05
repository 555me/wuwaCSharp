using System;
using System.Collections.Generic;
using CSharpScript.Game.Input;

public class ComboTeachingDefine : IStaticVariableResetter
{
	public static Dictionary<string, List<string>>? banKeyMap;

	public static Dictionary<EInputAction, string>? inputActionMap;

	static ComboTeachingDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		banKeyMap = new Dictionary<string, List<string>>
		{
			["普攻"] = new List<string> { "战斗状态.输入限制.禁止攻击", "功能.功能制作.隐藏按钮功能.隐藏普攻按键" },
			["技能"] = new List<string> { "战斗状态.输入限制.禁止技能", "功能.功能制作.隐藏按钮功能.隐藏技能按键" },
			["大招"] = new List<string> { "战斗状态.输入限制.禁止大招", "功能.功能制作.隐藏按钮功能.隐藏大招按键" },
			["跳跃"] = new List<string> { "战斗状态.输入限制.禁止跳跃", "功能.功能制作.隐藏按钮功能.隐藏跳跃按键" },
			["幻象"] = new List<string> { "战斗状态.输入限制.禁止幻象1", "战斗状态.输入限制.禁止幻象2", "功能.功能制作.隐藏按钮功能.隐藏探索幻象按键", "功能.功能制作.隐藏按钮功能.隐藏攻击幻象按键" },
			["闪避"] = new List<string> { "战斗状态.输入限制.禁止闪避", "功能.功能制作.隐藏按钮功能.隐藏冲刺按键" }
		};
		inputActionMap = new Dictionary<EInputAction, string>
		{
			[EInputAction.跳跃] = "跳跃",
			[EInputAction.攀爬] = "攀爬",
			[EInputAction.走跑切换] = "走跑切换",
			[EInputAction.攻击] = "攻击",
			[EInputAction.闪避] = "闪避",
			[EInputAction.技能1] = "技能1",
			[EInputAction.幻象1] = "幻象1",
			[EInputAction.大招] = "大招",
			[EInputAction.幻象2] = "幻象2",
			[EInputAction.切换角色1] = "切换角色1",
			[EInputAction.切换角色2] = "切换角色2",
			[EInputAction.切换角色3] = "切换角色3",
			[EInputAction.锁定目标] = "锁定目标",
			[EInputAction.瞄准] = "瞄准",
			[EInputAction.通用交互] = "通用交互"
		};
	}

	public static void ResetStaticDefaultValue()
	{
		banKeyMap = null;
		inputActionMap = null;
	}
}
