using System.Collections.Generic;

public class MultiTextDefine
{
	public const string MULTI_TEXT_LANG_PLOT_PATH = "../Config/Raw/Tables/w.文本库/剧情";

	public const int CVS_START_INDEX = 8;

	public const int CSV_LANG_INDEX = 1;

	[StaticVariableRuleIgnore]
	public static IReadOnlyDictionary<ETableText, (string, string)> tableTextMap = new Dictionary<ETableText, (string, string)>
	{
		{
			ETableText.SpeakerName,
			("Speaker_", "_Name")
		},
		{
			ETableText.SpeakerTitle,
			("Speaker_", "_Title")
		},
		{
			ETableText.MonsterDisplayName,
			("MonsterDisplay_", "_Name")
		},
		{
			ETableText.MonsterDisplayIntroduce,
			("MonsterDisplay_", "_Introduce")
		},
		{
			ETableText.OccupationConfigName,
			("OccupationConfig_", "_Name")
		},
		{
			ETableText.OriginSubtitle,
			("LyricsText_", "_Original")
		},
		{
			ETableText.TranslationSubtitle,
			("LyricsText_", "_Translation")
		}
	};
}
