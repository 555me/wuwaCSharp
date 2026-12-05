public class SubPackageDefine
{
	public const int KEY_SUBPACKAGE_ID = 1;

	public const int DYNAMIC_RECALL_SUBPACKAGE_BASE = 100000000;

	public static int GetDynamicRecallId(int recallId)
	{
		return 100000000 + recallId;
	}

	public static bool IsDynamicRecallId(int id)
	{
		return id >= 100000000;
	}

	public static int RecallIdFromDynamic(int id)
	{
		return id - 100000000;
	}
}
