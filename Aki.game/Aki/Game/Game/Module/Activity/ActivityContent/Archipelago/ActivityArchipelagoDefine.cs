using System;
using System.Collections.Generic;

namespace Aki.Game.Game.Module.Activity.ActivityContent.Archipelago;

public class ActivityArchipelagoDefine : IStaticVariableResetter
{
	public static Dictionary<int, string> ArchipelagoMonsterTexture;

	static ActivityArchipelagoDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		ArchipelagoMonsterTexture = new Dictionary<int, string>
		{
			{ 0, "T_MonsterQualityD" },
			{ 1, "T_MonsterQualityC" },
			{ 2, "T_MonsterQualityB" },
			{ 3, "T_MonsterQualityA" }
		};
	}

	public static void ResetStaticDefaultValue()
	{
		ArchipelagoMonsterTexture = null;
	}
}
