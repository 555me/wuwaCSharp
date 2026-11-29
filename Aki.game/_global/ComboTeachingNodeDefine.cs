using System;
using System.Collections.Generic;
using CSharpScript.Game.Input;

public class ComboTeachingNodeDefine : IStaticVariableResetter
{
	public static Dictionary<string, EInputAction>? KeyMap;

	public static Dictionary<string, string>? ActionMap;

	static ComboTeachingNodeDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		KeyMap = new Dictionary<string, EInputAction>
		{
			["攻击"] = EInputAction.攻击,
			["技能"] = EInputAction.技能1,
			["大招"] = EInputAction.大招,
			["跳跃"] = EInputAction.跳跃,
			["瞄准"] = EInputAction.瞄准,
			["闪避"] = EInputAction.闪避,
			["普通#1"] = EInputAction.攻击,
			["技能#1"] = EInputAction.技能1,
			["大招#1"] = EInputAction.大招,
			["跳跃#1"] = EInputAction.跳跃,
			["瞄准#1"] = EInputAction.瞄准,
			["闪避#1"] = EInputAction.闪避
		};
		ActionMap = new Dictionary<string, string>
		{
			["攻击"] = "攻击",
			["技能"] = "技能1",
			["大招"] = "大招",
			["跳跃"] = "跳跃",
			["瞄准"] = "瞄准",
			["闪避"] = "闪避",
			["普通#1"] = "攻击",
			["技能#1"] = "技能1",
			["大招#1"] = "大招",
			["跳跃#1"] = "跳跃",
			["瞄准#1"] = "瞄准",
			["闪避#1"] = "闪避"
		};
	}

	public static void ResetStaticDefaultValue()
	{
		KeyMap = null;
		ActionMap = null;
	}
}
