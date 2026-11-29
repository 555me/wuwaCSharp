using System;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolDefine : IStaticVariableResetter
{
	public static ESolarSchoolSecondAttr[] AttrsShowList;

	public static ESolarSchoolSecondAttr[] SummaryAttrs;

	public const int MinFavorLevel = 0;

	public const int DefaultFavorUpgradeValue = 100;

	public const int MalePlayerRoleId = 101;

	public const int FemalePlayerRoleId = 102;

	public const int MaxHistoryWeeks = 3;

	public const int WeekdayCount = 5;

	public const int SlotCount = 2;

	public const int DaysPerWeek = 7;

	public const int AutoSaveSlotId = 0;

	public const int SaveVersion = 1;

	public const float ScheduleRowHeight = 128f;

	public const float SchedulePreviewFramePadding = 8f;

	public const int NormalInstanceId = 1;

	public const int ConfirmBoxRightBtnIndex = 2;

	public const int DefaultSpecialAcceptMaxInProgress = 3;

	public const int ScheduleViewWeekRange = 3;

	public const int MainQuestInfoMaxShowCount = 2;

	public const int DayStartBackgroundId = 700021;

	public const int DayStartMondayBackgroundId = 700020;

	public const string DayTransitionMapMoveEvent = "Map_Move";

	public const string DayTransitionDateChangeEvent = "Sequence_Date_Change";

	public const string DayTransitionCoverReadyEvent = "Sequence_Cover_Ready";

	public const string DayTransitionSeqDuskToDay = "Dusk_To_Day";

	public const string DayTransitionSeqDayToDay = "Day_To_Day";

	static SolarSchoolDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		AttrsShowList = new ESolarSchoolSecondAttr[5]
		{
			ESolarSchoolSecondAttr.Knowledge,
			ESolarSchoolSecondAttr.Thinking,
			ESolarSchoolSecondAttr.Art,
			ESolarSchoolSecondAttr.Physique,
			ESolarSchoolSecondAttr.Emotion
		};
		SummaryAttrs = new ESolarSchoolSecondAttr[7]
		{
			ESolarSchoolSecondAttr.Knowledge,
			ESolarSchoolSecondAttr.Thinking,
			ESolarSchoolSecondAttr.Art,
			ESolarSchoolSecondAttr.Physique,
			ESolarSchoolSecondAttr.Emotion,
			ESolarSchoolSecondAttr.Popularity,
			ESolarSchoolSecondAttr.Money
		};
	}

	public static void ResetStaticDefaultValue()
	{
		AttrsShowList = null;
		SummaryAttrs = null;
	}
}
