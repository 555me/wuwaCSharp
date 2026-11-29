using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.TuningStand;

public class TuningStandDefine
{
	public const int MAX_ROW = 5;

	public const int MAX_LINE = 7;

	public const int ANIM_IN_TIME = 330;

	public const int RESET_TIMES_THREDHOLD = 3;

	public const int RESET_COOL_DOWN = 3;

	public const int TOOLONG_DELAY = 60000;

	public const int TOOLONG_DELAY_MIN = 3;

	public const int TUNINGSTAND_HELP_ID = 346;

	public const int FX_FLYING_TIME = 1;

	public const float AK_COOL_DOWN = 0.05f;

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<ETuningStandGridType, int> gridValueMap = new Dictionary<ETuningStandGridType, int>
	{
		[(ETuningStandGridType)1] = 0,
		[(ETuningStandGridType)3] = 0,
		[(ETuningStandGridType)5] = 1,
		[(ETuningStandGridType)6] = 2,
		[(ETuningStandGridType)7] = 3,
		[(ETuningStandGridType)8] = 4,
		[(ETuningStandGridType)2] = 5,
		[(ETuningStandGridType)4] = 5,
		[(ETuningStandGridType)0] = -1
	};

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<ETuningStandGridType, EGridMainType> gridMainTypeMap = new Dictionary<ETuningStandGridType, EGridMainType>
	{
		[(ETuningStandGridType)1] = EGridMainType.Start,
		[(ETuningStandGridType)3] = EGridMainType.Start,
		[(ETuningStandGridType)5] = EGridMainType.Path,
		[(ETuningStandGridType)6] = EGridMainType.Path,
		[(ETuningStandGridType)7] = EGridMainType.Path,
		[(ETuningStandGridType)8] = EGridMainType.Path,
		[(ETuningStandGridType)2] = EGridMainType.End,
		[(ETuningStandGridType)4] = EGridMainType.End,
		[(ETuningStandGridType)0] = EGridMainType.Empty
	};

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<ETuningStandGridType, string[]> gridSpriteMap = new Dictionary<ETuningStandGridType, string[]>
	{
		[(ETuningStandGridType)5] = new string[3] { "SP_DigitalMazeNum01Nml", "SP_DigitalMazeNum01Red", "SP_DigitalMazeNum01Blue" },
		[(ETuningStandGridType)6] = new string[3] { "SP_DigitalMazeNum02Nml", "SP_DigitalMazeNum02Red", "SP_DigitalMazeNum02Blue" },
		[(ETuningStandGridType)7] = new string[3] { "SP_DigitalMazeNum03Nml", "SP_DigitalMazeNum03Red", "SP_DigitalMazeNum03Blue" },
		[(ETuningStandGridType)8] = new string[3] { "SP_DigitalMazeNum04Nml", "SP_DigitalMazeNum04Red", "SP_DigitalMazeNum04Blue" },
		[(ETuningStandGridType)2] = new string[3] { "SP_DigitalMazeNum05Nml", "SP_DigitalMazeNum05Red", "SP_DigitalMazeNum05Blue" },
		[(ETuningStandGridType)4] = new string[3] { "SP_DigitalMazeNum05Nml", "SP_DigitalMazeNum05Red", "SP_DigitalMazeNum05Blue" }
	};
}
