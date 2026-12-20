namespace CSharpScript.Game.LevelGamePlay.NpcSequencePerform;

public static class NpcSequencePerformDefine
{
	public const string SLOT_TAG_PREFIX = "Actor";

	public const int MAX_SLOT_TAG_SCAN = 32;

	[StaticVariableRuleIgnore]
	public static bool ResourceCheckEnabled;

	public const int MAX_PENDING_REQUEST_COUNT = 8;

	public const float TAKE_OVER_MONTAGE_BLEND_OUT_TIME = 0.25f;

	public const float RELEASE_SEQ_ANIM_BLEND_OUT_TIME = 0.2f;

	public const float SWITCH_SEQ_ANIM_BLEND_OUT_TIME = 0.25f;

	public const int BLEND_OUT_EXTRA_TIMEOUT_MS = 1000;

	public const int BLEND_OUT_START_TIMEOUT_MS = 5000;

	public const int PREPARE_RETRY_INTERVAL_MS = 250;

	public const string MAIN_SKELETAL_MESH_TAG = "MainSkeletalMesh";

	public const string REASON = "NpcSequencePerform";

	public static string GetSlotTagName(int slotIndex)
	{
		return "Actor" + (slotIndex + 1);
	}
}
