using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

public class RhythmShipChoseLevelViewDefine : IStaticVariableResetter
{
	public const int LINKAGE_PLANET_ID = 5;

	public const int LINKAGE_BTN_CD = 1;

	public const int REFRESH_TIME = 500;

	public static Dictionary<int, List<int>> rhythmShipLevelItemShow;

	public static Dictionary<int, List<string>> rhythmShipLevelItemSequenceName;

	static RhythmShipChoseLevelViewDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		rhythmShipLevelItemShow = new Dictionary<int, List<int>>
		{
			[1] = new List<int> { 4 },
			[3] = new List<int> { 1, 2, 5 },
			[4] = new List<int> { 1, 2, 4, 5 },
			[5] = new List<int> { 1, 2, 3, 4, 5 }
		};
		rhythmShipLevelItemSequenceName = new Dictionary<int, List<string>>
		{
			[1] = new List<string> { "", "", "", "Big", "" },
			[3] = new List<string> { "Big", "Big", "", "", "Big" },
			[4] = new List<string> { "Small", "Big", "", "Big", "Small" },
			[5] = new List<string> { "Small", "Small", "Small", "Small", "Small" }
		};
	}

	public static void ResetStaticDefaultValue()
	{
		rhythmShipLevelItemShow = null;
		rhythmShipLevelItemSequenceName = null;
	}
}
