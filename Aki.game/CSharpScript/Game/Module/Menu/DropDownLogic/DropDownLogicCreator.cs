using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Menu.DropDownLogic;

public class DropDownLogicCreator : IStaticVariableResetter
{
	private static Dictionary<EFunction, DropDownLogicBase>? LogicMap;

	static DropDownLogicCreator()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogicMap = new Dictionary<EFunction, DropDownLogicBase>
		{
			{
				EFunction.TEXTLANGUAGE,
				new LanguageLogic()
			},
			{
				EFunction.SkillLockEnemyMode,
				new SkillLockEnemyLogic()
			},
			{
				EFunction.RESOURCESTANDARD,
				new ResourceStandardLogic()
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		LogicMap = null;
	}

	public static DropDownLogicBase? GetDropDownLogic(EFunction type)
	{
		if (!LogicMap.TryGetValue(type, out DropDownLogicBase value))
		{
			return null;
		}
		return value;
	}
}
