using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolScratchTicketDefine : IStaticVariableResetter
{
	public static Dictionary<EScratchDirectionType, ECellSequenceType>? DirectionToSequenceMap;

	public const int SCRATCH_TICKET_REWRAD_CONFIG_ID = 1009;

	public const int FIRST_SHOW_REWARD_INTERVAL = 700;

	public const int SHOW_SHAKE_INTERVAL = 500;

	public const int CELL_SHOW_REWRD_INTERVAL = 100;

	public const int CELL_SHOW_WARNING_INTERVAL = 50;

	public const int FOREVER_DELAY_INTERVAL = 50;

	public const int LAST_DELAY_INTERVAL = 700;

	public const int TOUCH_BOUNDARY_INTERVAL = 250;

	public const int HAMSTER_B_SEQUENCE_INTERVAL = 700;

	public const int HAMSTER_C_SEQUENCE_INTERVAL = 1000;

	public const string TITLE_TXT = "SolarSchoolFes_lotteryname";

	public const string DESC_TXT = "SolarSchoolFes_lotterydesc";

	public const string CAPTION_RESOURCE_ID = "UiItem_SolarSchoolCaptionC";

	static SolarSchoolScratchTicketDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		DirectionToSequenceMap = new Dictionary<EScratchDirectionType, ECellSequenceType>
		{
			[EScratchDirectionType.Center] = ECellSequenceType.Center,
			[EScratchDirectionType.Left] = ECellSequenceType.Left,
			[EScratchDirectionType.Right] = ECellSequenceType.Right,
			[EScratchDirectionType.Top] = ECellSequenceType.Top,
			[EScratchDirectionType.Bottom] = ECellSequenceType.Bottom,
			[EScratchDirectionType.LeftTop] = ECellSequenceType.Left,
			[EScratchDirectionType.LeftBottom] = ECellSequenceType.Left,
			[EScratchDirectionType.RightTop] = ECellSequenceType.Left,
			[EScratchDirectionType.RightBottom] = ECellSequenceType.Left
		};
	}

	public static void ResetStaticDefaultValue()
	{
		DirectionToSequenceMap = null;
	}
}
