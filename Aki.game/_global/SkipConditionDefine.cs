using System.Collections.Generic;

public class SkipConditionDefine
{
	public static readonly Dictionary<ESkipConditionType, ISkipConditionChecker> SkipConditionCheckerMap;

	static SkipConditionDefine()
	{
		SkipConditionCheckerMap = new Dictionary<ESkipConditionType, ISkipConditionChecker>
		{
			{
				ESkipConditionType.SystemFunction,
				new SystemFunctionConditionChecker()
			},
			{
				ESkipConditionType.QuestState,
				new QuestStateConditionChecker()
			},
			{
				ESkipConditionType.TeleportState,
				new TeleportStateConditionChecker()
			}
		};
	}
}
