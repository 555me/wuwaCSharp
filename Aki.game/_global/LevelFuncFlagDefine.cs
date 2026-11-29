using System;
using System.Collections.Generic;

public class LevelFuncFlagDefine : IStaticVariableResetter
{
	public static Dictionary<ELevelFuncFlagId, bool>? levelFuncFlagDefaultVal;

	static LevelFuncFlagDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		levelFuncFlagDefaultVal = new Dictionary<ELevelFuncFlagId, bool>
		{
			{
				ELevelFuncFlagId.TempTeleporterPlacement,
				true
			},
			{
				ELevelFuncFlagId.ExploreSkillRoulette,
				true
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		levelFuncFlagDefaultVal = null;
	}
}
