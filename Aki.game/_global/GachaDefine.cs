using System.Collections.Generic;

public class GachaDefine
{
	public enum EAwardType
	{
		Role,
		Weapon
	}

	public enum EGachaViewType
	{
		None,
		NewPlayer,
		RoleUp,
		WeaponUp,
		RoleCommon,
		WeaponCommon,
		NewPlayerCustom,
		AnniversaryRole,
		AnniversaryWeapon,
		CarnivalRole,
		CarnivalWeapon,
		CyberRole,
		CyberWeapon,
		OldCarnivalRole,
		OldCarnivalWeapon
	}

	public enum EItemQuality
	{
		White = 1,
		Green,
		Blue,
		Purple,
		Gold
	}

	public const string GACHA_ROLE_CAMERA = "1035";

	public const string GACHA_ROLE_CAMERA_TARGET = "-1035";

	public const string GACHA_RECORD_CAMERA = "1040";

	public const string GACHA_WEAPON_CAMERA = "1041_New";

	public const string GACHA_WEAPON_CAMERA_TARGET = "-1041";

	public const string CACHA_RESUOT_CAMERA = "1043";

	public const string GACHA_BLEND_CAMERA = "10007";

	public const string GACHA_ROLE_CASE = "RoleCase";

	public const string GACHA_WEAPON_CASE = "WeaponCase";

	public const string GACHA_3D_SCENE_PATH = "/Game/Aki/Map/Level/Function/ChouKa/Art/Instance_ChouKa_01";

	public const int ROLE_FUNCTION_ITEM = 5;

	public const int GACHA_ONE = 1;

	public const int GACHA_TEN = 10;

	public const string TOTAL_REST_COUNT = "GachaTotalRestCount";

	public const string POOL_TODAY_REST_COUNT = "GachaPoolTodayRestCount";

	public const string POOL_TOTAL_REST_COUNT = "GachaPoolTotalRestCount";

	public const string POOL_RESIDENT = "PoolResident";

	public const string POOL_TIME_LIMIT = "PoolTimeLimit";

	public const string GACHA_TEXT = "GachaText";

	public const string GACHA_RECORD = "GachaRecord";

	public const string GACHA_TYPE = "GachaType";

	public const string GACHA_RECORD_LIMIT = "GachaRecordLimit";

	public const string GACHA_NO_RECORD = "GachaNoRecord";

	public static readonly IReadOnlyDictionary<EAwardType, string> textKeyMap = new Dictionary<EAwardType, string>
	{
		[EAwardType.Role] = "Role",
		[EAwardType.Weapon] = "Weapon"
	};
}
