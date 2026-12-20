using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence;

public class SequenceDefine
{
	public const float FRAME_PER_MILLISECOND = 0.03f;

	[StaticVariableRuleIgnore]
	public static FName MALE_TAG = new FName("Male");

	[StaticVariableRuleIgnore]
	public static FName FEMALE_TAG = new FName("Female");

	[StaticVariableRuleIgnore]
	public static FName HERO_TAG = new FName("Player");

	[StaticVariableRuleIgnore]
	public static FName BOSS_TAG = new FName("BOSS");

	[StaticVariableRuleIgnore]
	public static FName CAMERA_TAG = new FName("SequenceCamera");

	[StaticVariableRuleIgnore]
	public static FName TALK_NPC_TAG = new FName("TalkNPC");

	[StaticVariableRuleIgnore]
	public static FName FREEATTACH_TAG = new FName("FreeAttach");

	[StaticVariableRuleIgnore]
	public static FName ABP_Base_Name = new FName("ABP_Base");

	[StaticVariableRuleIgnore]
	public static FName ABP_Seq_Slot_Name = new FName("KuroSequenceSlot");

	[StaticVariableRuleIgnore]
	public static FName ABP_Mouth_Slot_Name = new FName("SeqMouth");

	[StaticVariableRuleIgnore]
	public static FName SeqStreamingSourceProxy_TAG = new FName("StreamingSource");

	[StaticVariableRuleIgnore]
	public static FName FINAL_POS_TAG = new FName("FinalPos");

	[StaticVariableRuleIgnore]
	public static FName MOTOR_TAG = new FName("Motor");

	[StaticVariableRuleIgnore]
	public static FName MECHA_TAG = new FName("Mecha");

	[StaticVariableRuleIgnore]
	public static FName DEFAULT_SEQ_SLOT = new FName("KuroSequenceSlot");

	public const int MALE_SEQ_MODEL_ID = 110004;

	public const int FEMALE_SEQ_MODEL_ID = 110006;

	public const int PLOT_WAIT_ENTITY_TIME = -1;

	public const int DEFAULT_LAST_SUBTITLE_TIME = 1;

	public const int MAX_FRAME = 9999999;

	public static readonly bool SHOW_SEAMLESS_SCREEN_DEBUG_INFO = false;

	public const string MALE_DEFAULT = "/Game/Aki/Character/Role/MaleM/Nanzhu/Seq/BP_Nanzhu_Seq_V2.BP_Nanzhu_Seq_V2_C";

	public const string FEMALE_DEFAULT = "/Game/Aki/Character/Role/FemaleM/Nvzhu/Seq/BP_Nvzhu_Seq_V2.BP_Nvzhu_Seq_V2_C";

	static SequenceDefine()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
	}
}
