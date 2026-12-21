using System.Collections.Generic;

public class LevelPlayDefine
{
	public const int GAMEPLAY_FIRST_PROMPT_TYPE_ID = 6000;

	public const int INVALID_LEVELPLAYID = 0;

	public const int INVALID_LEVELPLAY_TRACKPRIORITY = -10000;

	public const int WEEK_SHARE_ID = 1;

	[StaticVariableRuleIgnore]
	public static IReadOnlyDictionary<int, string> levelPlayStatusLogString = new Dictionary<int, string>
	{
		{ 0, "0-关闭" },
		{ 1, "1-等待(客户端完成开启Action后 C2S请求切到Open)" },
		{ 2, "2-开启" },
		{ 3, "3-完成" },
		{ 4, "4-领奖" }
	};
}
