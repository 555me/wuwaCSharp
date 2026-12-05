using System.Collections.Generic;

public class FormationDefine
{
	public const int FORMATION_MAX_SLOT_COUNT = 3;

	public const string FORMATION_DEFAULT_NAME_TEXT_KEY = "PrefabTextItem_3608949261_Text";

	public const int DELAY_SHOW_LOADING_MS = 500;

	public const int AUTO_CLOSE_FORMATION_MS = 30000;

	public const int FORMATION_DRAG_START_SHOW_TIME_MS = 250;

	public const int FORMATION_DRAG_START_MOVE_TIME_MS = 750;

	public const int GAMEPAD_DRAG_OFFSET_X = 30;

	public const int GAMEPAD_DRAG_OFFSET_Z = -50;

	public const string SELF_ONLINE_INDEX_SPRITE = "SP_Online{0}PIcon_Self";

	public const string OTHER_ONLINE_INDEX_SPRITE = "SP_Online{0}PIcon";

	[StaticVariableRuleIgnore]
	public static readonly string[] FormationIndexSprites = new string[20]
	{
		"SP_TeamNum01", "SP_TeamNum02", "SP_TeamNum03", "SP_TeamNum04", "SP_TeamNum05", "SP_TeamNum06", "SP_TeamNum07", "SP_TeamNum08", "SP_TeamNum09", "SP_TeamNum10",
		"SP_TeamNum11", "SP_TeamNum12", "SP_TeamNum13", "SP_TeamNum14", "SP_TeamNum15", "SP_TeamNum16", "SP_TeamNum17", "SP_TeamNum18", "SP_TeamNum19", "SP_TeamNum20"
	};

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<int, string> FormationPositionToCameraRecord = new Dictionary<int, string>
	{
		{ 1, "Formation3DRole01" },
		{ 2, "Formation3DRole02" },
		{ 3, "Formation3DRole03" }
	};

	public static IRoleSlotDisplayData CreateEmptySlotDisplayData()
	{
		return new IRoleSlotDisplayData
		{
			ConfigId = 0,
			SkinId = 0,
			Level = 0,
			Name = "",
			OnlineIndex = 0,
			PlayerId = 0,
			ThirdPartyOnlineId = "",
			CanUseSpecialTrialRole = true,
			IsDead = false,
			IsTrialRole = false,
			IsSelf = true,
			IsMultiContext = false,
			IsThirdPartyVisible = false
		};
	}
}
