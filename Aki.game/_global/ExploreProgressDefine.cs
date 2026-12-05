using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Map.MapDefine;

public class ExploreProgressDefine : IStaticVariableResetter
{
	public static Dictionary<int, EMarkType>? exploreType2MarkType;

	public static Dictionary<int, int>? exploreType2Config;

	public static Dictionary<EExploratoryDegree, EMarkType>? exploratoryDegree2MarkType;

	public const int DEFAULT_COUNTRY_ID = 1;

	public const int MAP_MARK_ID = 3;

	public const int MAP_MARK_TYPE = 8;

	public const int AREA_LEVEL = 2;

	public const int NONE_STATE_ID = 0;

	public const int AREA_ICON_UNLOCK_COUNT = 4;

	public const float AREA_ICON_UNLOCK_PERCENT = 25f;

	public const int MAX_RECOMMEND_PLAY_POINT_SHOW_NUM = 2;

	public const int RECOMMEND_PLAY_DELAY_TIME = 20;

	static ExploreProgressDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		exploreType2MarkType = new Dictionary<int, EMarkType>
		{
			[4] = EMarkType.SightSpot,
			[5] = EMarkType.FlyingHunter,
			[9] = EMarkType.Frostbite
		};
		exploreType2Config = new Dictionary<int, int>
		{
			[4] = 10,
			[5] = 11,
			[9] = 12
		};
		exploratoryDegree2MarkType = new Dictionary<EExploratoryDegree, EMarkType>
		{
			[EExploratoryDegree.FlyingHunter] = EMarkType.FlyingHunter,
			[EExploratoryDegree.Frostbite] = EMarkType.Frostbite
		};
	}

	public static void ResetStaticDefaultValue()
	{
		exploreType2MarkType = null;
		exploreType2Config = null;
		exploratoryDegree2MarkType = null;
	}
}
