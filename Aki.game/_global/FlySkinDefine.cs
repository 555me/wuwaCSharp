using System;
using System.Collections.Generic;

public class FlySkinDefine : IStaticVariableResetter
{
	public static int? FLY_SKIN_APPLY_TO_ALL_HELP_ID;

	public static Dictionary<EFlySkinTab, EFlySkinType>? flySkinTabToType;

	public static string? DEFAULT_FLY_SKIN_CASE;

	public static Dictionary<EFlySkinType, string>? flySkinTypeToCase;

	static FlySkinDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		FLY_SKIN_APPLY_TO_ALL_HELP_ID = 243;
		flySkinTabToType = new Dictionary<EFlySkinTab, EFlySkinType>
		{
			{
				EFlySkinTab.ParaglidingTab,
				EFlySkinType.Paragliding
			},
			{
				EFlySkinTab.SoarWingTab,
				EFlySkinType.SoarWing
			}
		};
		DEFAULT_FLY_SKIN_CASE = "GliderSkinCase";
		flySkinTypeToCase = new Dictionary<EFlySkinType, string>
		{
			{
				EFlySkinType.Paragliding,
				"GliderSkinCase"
			},
			{
				EFlySkinType.SoarWing,
				"SoarSkinCase"
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		FLY_SKIN_APPLY_TO_ALL_HELP_ID = null;
		flySkinTabToType = null;
		DEFAULT_FLY_SKIN_CASE = null;
		flySkinTypeToCase = null;
	}
}
