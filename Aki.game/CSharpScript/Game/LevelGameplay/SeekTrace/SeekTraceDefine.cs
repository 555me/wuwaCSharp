namespace CSharpScript.Game.LevelGamePlay.SeekTrace;

public class SeekTraceDefine
{
	[StaticVariableRuleIgnore]
	public static readonly int[][] preSelectedOffsetList = new int[4][]
	{
		new int[2] { 0, 1 },
		new int[2] { 0, -1 },
		new int[2] { 1, 0 },
		new int[2] { -1, 0 }
	};

	public const int BIG_CONTENT_SIZE = 8;

	public const string BIG_CONTENT_KEY = "UiItem_CrosslGridB";

	public const int SMALL_CONTNET_SIZE = 5;

	public const string SMALL_CONTENT_KEY = "UiItem_CrosslGridS";
}
