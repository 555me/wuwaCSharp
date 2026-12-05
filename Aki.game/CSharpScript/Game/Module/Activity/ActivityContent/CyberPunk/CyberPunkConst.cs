using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

public static class CyberPunkConst
{
	public const string CHALLENGE_ITEM_SPRITE_PATH = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity34/Cyberpunk/Challenge";

	public const string HARD_COLOR = "FF1D28FF";

	public const string NORMAL_COLOR = "FFFFFFFF";

	public const int STORY_FUNCTION_ID = 1;

	public const int ADAMSMASHER_FUNCTION_ID = 5;

	public const int COLLAB_DIRECT_TRAIN_TASK_ID = 915700000;

	public const int COLLAB_DIRECT_TRAIN_ACTIVITY_ID = 103000004;

	public const int COLLAB_DIRECT_PRE_TRAIN_ACTIVITY_ID = 103000099;

	public const int TRIAL_ROLE_JUMPPOOL_ID = 100068;

	public const int ADAM_SMASHER_ENTRANCE_ID = 6090;

	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyList<string> AdamSmasherSceneEffectPathList = new string[2] { "/Game/Aki/Effect/EffectGroup/ML1AdamSmasherMd00001/DA_Fx_Group_Adam_ML_MengyanBuff_02.DA_Fx_Group_Adam_ML_MengyanBuff_02", "/Game/Aki/Effect/MaterialController/DA_Lord/ML1AdamSmasherMd00001/DA_Fx_AdamSmasher_Buff_04.DA_Fx_AdamSmasher_Buff_04" };
}
