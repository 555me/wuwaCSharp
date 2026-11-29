using System.Collections.Generic;

public class SurvivorsActivityDefine
{
	public class SurvivorsLevelInfo
	{
		public int LevelId;

		public int InstId;

		public int RoleId;

		public bool IsEndless;

		public bool IsSaveFile;

		public int Batch;

		public int MaxBatch;
	}

	[StaticVariableRuleIgnore]
	public static Dictionary<ESurvivorsTalentEffectShowType, string> effectShowTypeColorRecord = new Dictionary<ESurvivorsTalentEffectShowType, string>
	{
		{
			ESurvivorsTalentEffectShowType.Tips,
			"364c83ff"
		},
		{
			ESurvivorsTalentEffectShowType.Desc,
			"603683ff"
		},
		{
			ESurvivorsTalentEffectShowType.Item,
			"36837dff"
		}
	};
}
