using System;
using System.Collections.Generic;
using Aki.Protocol;

public class RouletteDefine : IStaticVariableResetter
{
	public static Dictionary<ERouletteType, RouletteType>? rouletteTypeDefine;

	public const string ROULETTE_TEXT_EMPTY = "Text_ProbeToolFunctionNotice2_Text";

	public const int DEFAULT_ITEM_ROULETTE_GRID_INDEX = 7;

	public const int ROULETTE_NUM = 8;

	public const int ROULETTE_EXPLORE_IN_USE = 7;

	public const int ROULETTE_FUNCTION_IN_USE = 8;

	static RouletteDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		rouletteTypeDefine = new Dictionary<ERouletteType, RouletteType>
		{
			{
				ERouletteType.Explore,
				(RouletteType)0
			},
			{
				ERouletteType.Function,
				(RouletteType)1
			},
			{
				ERouletteType.Motor,
				(RouletteType)3
			},
			{
				ERouletteType.Mecha,
				(RouletteType)4
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		rouletteTypeDefine = null;
	}
}
