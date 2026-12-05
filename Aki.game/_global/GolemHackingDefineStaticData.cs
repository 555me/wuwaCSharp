using System;
using System.Collections.Generic;

public class GolemHackingDefineStaticData : IStaticVariableResetter
{
	public static Dictionary<EGolemHackingGroupState, string[]> GolemHackingTexResourceMap;

	static GolemHackingDefineStaticData()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Dictionary<EGolemHackingGroupState, string[]> dictionary = new Dictionary<EGolemHackingGroupState, string[]>();
		dictionary.Add(EGolemHackingGroupState.Locked, new string[3] { "T_LevelCardBlackNor", "T_LevelCardBlackHold", "T_LevelCardBlackPress" });
		dictionary.Add(EGolemHackingGroupState.Normal, new string[3] { "T_LevelCardBlueNor", "T_LevelCardBlueHold", "T_LevelCardBluePress" });
		dictionary.Add(EGolemHackingGroupState.Clear, new string[3] { "T_LevelCardGreenNor", "T_LevelCardGreenHold", "T_LevelCardGreenPress" });
		dictionary.Add(EGolemHackingGroupState.Bonus, new string[3] { "T_LevelCardPurpleNor", "T_LevelCardPurpleHold", "T_LevelCardPurplePress" });
		GolemHackingTexResourceMap = dictionary;
	}

	public static void ResetStaticDefaultValue()
	{
		GolemHackingTexResourceMap = null;
	}
}
