using System;
using System.Collections.Generic;

public class DangoAbyssDefine : IStaticVariableResetter
{
	public class DangoListRoleData
	{
		public int Id;

		public AbyssDangoRoleData? Data;

		public Action<DangoListRoleData> OnClickCallBack = (DangoListRoleData data) =>
		{
		};
	}

	public enum EAbyssItemTipsState
	{
		None,
		ErrorDango,
		DiffDango,
		TakeOff,
		Switch,
		Move,
		Replace,
		PutOn,
		Same,
		Repeat
	}

	public class IAbyssItemTipsData
	{
		public int DangoId;

		public int SlotIndex;

		public int IncId;
	}

	public enum ETagAddType
	{
		Value = 1,
		Ratio,
		Seconds,
		Level,
		Name
	}

	public enum ESlotType
	{
		Normal,
		Core,
		Passive
	}

	public class DangoAbyssTagData
	{
		public int TagId;

		public int Value;
	}

	public enum ETagDataGetType
	{
		All,
		Valid,
		InValid
	}

	public class EquipViewAttributeData
	{
		public bool IsValid;

		public AttrListScrollData? Attribute;

		public DangoAbyssTagData? Tag;

		public bool IsChange;
	}

	public class IDangoAbyssActorData
	{
		public int DangoId;

		public int MeshId;

		public string DangoPointCase;

		public Nullable Transform;

		public string StandAnimationName;
	}

	public class IDangoUnlockData
	{
		public int DangoId;

		public int DangoLevel;

		public string UnlockTitle;

		public string UnlockSubTitle;

		public string UnlockWutheringWaveTitleSpritePath;

		public string DetailName;

		public string DetailDialog;
	}

	public enum ESlotSwitchType
	{
		None,
		TakeOff,
		Replace,
		PutOn
	}

	public class IRecoveryRewardData
	{
		public int ItemId;

		public int Count;

		public int? IncId;
	}

	public class IAbyssLikeRecord
	{
		public int PlayerId;

		public List<int> LikedPlayerIdList;
	}

	public const int BADDANGOID = 999;

	public const int SLOT_COUNT = 9;

	public const int CURRENCY_ITEM_EXP_ID = 80200001;

	public const int CURRENCY_ITEM_TOKEN_ID = 80200002;

	public const int CURRENCY_ITEM_KEY_ID = 80200003;

	public static Dictionary<ESlotType, string> textSlotType;

	public static Dictionary<ESlotType, string> textPluginType;

	public const string TEXT_EQUIP_ERROR_DANGO = "Text_DangoEquipErrorDango_Text";

	public const string TEXT_EQUIP_SAME = "Text_DangoEquipSame_Text";

	public const string TEXT_EQUIP_REPEAT = "Text_DangoEquipRepeat_Text";

	public const string TEXT_DANGO_LEVEL = "Text_DangoLevel_Text";

	public const string TEXT_PLUGIN_COUNT = "Text_DangoPluginCount_Text";

	public const string TEXT_RECOVERY_SELECT = "Text_RecoverySelect_Text";

	public const string TEXT_RECOVERY_TIMES = "Text_RecoveryTimes_Text";

	public const int RECOVERY_NEEDS_COUNT = 1;

	public const int ROLE_ATTRIBUTE_LENGTH = 6;

	public static Dictionary<ESlotType, int> iconSizeBySlotType;

	static DangoAbyssDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		textSlotType = new Dictionary<ESlotType, string>
		{
			{
				ESlotType.Normal,
				"Text_NormalPlugin_Text"
			},
			{
				ESlotType.Core,
				"Text_CorePlugin_Text"
			},
			{
				ESlotType.Passive,
				"Text_PassivePlugin_Text"
			}
		};
		textPluginType = new Dictionary<ESlotType, string>
		{
			{
				ESlotType.Normal,
				"Text_NormalPluginType_Text"
			},
			{
				ESlotType.Core,
				"Text_CorePluginType_Text"
			},
			{
				ESlotType.Passive,
				"Text_PassivePluginType_Text"
			}
		};
		iconSizeBySlotType = new Dictionary<ESlotType, int>
		{
			{
				ESlotType.Normal,
				64
			},
			{
				ESlotType.Core,
				96
			},
			{
				ESlotType.Passive,
				87
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		textSlotType = null;
		textPluginType = null;
		iconSizeBySlotType = null;
	}
}
