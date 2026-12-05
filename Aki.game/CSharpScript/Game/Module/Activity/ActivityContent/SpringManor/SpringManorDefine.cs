using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorDefine : IStaticVariableResetter
{
	public const string TEXT_ID_ATMOSPHERER_MAX = "Spring26_Atmosphere_Max";

	public const int WEAPON_EXHIBIT_HELP_ID = 496;

	public const int PHANTOM_EXHIBIT_HELP_ID = 497;

	public const int ATMOSPHERE_HELP_ID = 495;

	public const int LIMIT_TIME_REWARD_HELP_ID = 502;

	public const int SPRING_QUEST_HELP_ID = 515;

	public static List<ESpringFunctionType>? gameTypeList;

	public static List<ESpringFunctionType>? furnitureFunctionTypeList;

	public static List<int>? atmosphereLevelList;

	public static List<string>? atmosphereLevelUpSeqName;

	public const int AUTO_END_TRACK_DISTANCE = 3;

	static SpringManorDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		gameTypeList = new List<ESpringFunctionType>
		{
			ESpringFunctionType.Card,
			ESpringFunctionType.Drink,
			ESpringFunctionType.Publicity,
			ESpringFunctionType.Draw
		};
		furnitureFunctionTypeList = new List<ESpringFunctionType>
		{
			ESpringFunctionType.DIY,
			ESpringFunctionType.DIYShop,
			ESpringFunctionType.Preset,
			ESpringFunctionType.Exhibition
		};
		atmosphereLevelList = new List<int> { 3, 6 };
		atmosphereLevelUpSeqName = new List<string> { "LevelUp1", "LevelUp2" };
	}

	public static void ResetStaticDefaultValue()
	{
		gameTypeList = null;
		furnitureFunctionTypeList = null;
		atmosphereLevelList = null;
		atmosphereLevelUpSeqName = null;
	}
}
