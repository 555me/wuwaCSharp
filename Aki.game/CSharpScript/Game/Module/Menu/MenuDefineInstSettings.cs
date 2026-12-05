using System.Collections.Generic;
using CSharpScript.Game.Module.AdventureGuide;

namespace CSharpScript.Game.Module.Menu;

public static class MenuDefineInstSettings
{
	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EDungeonSubType, EFunction[]> disableSettingsInstMap = new Dictionary<EDungeonSubType, EFunction[]>();

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EWorldDungeonSubType, EFunction[]> disableSettingsWorldInstMap = new Dictionary<EWorldDungeonSubType, EFunction[]> { [EWorldDungeonSubType.SpringManorWorld] = new EFunction[2]
	{
		EFunction.MobileButtonCustom,
		EFunction.MotorMobileButtonCustom
	} };
}
