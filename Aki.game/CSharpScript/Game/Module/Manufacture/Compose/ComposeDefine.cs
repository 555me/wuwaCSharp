using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Manufacture.Compose;

public class ComposeDefine : IStaticVariableResetter
{
	public const string COMPOSE_TYPE_TEXTURE_PATH_KEY = "T_ComposeType";

	public const int COMPOSITE_ENTER_SEQUENCE_TIME_LENGTH = 3000;

	public const int COMPOSITE_WORKING_SEQUENCE_TIME_LENGTH = 2000;

	public const int COMPOSITE_FAIL_SEQUENCE_TIME_LENGTH = 2000;

	private static Dictionary<EComposeListType, string>? _composeTypeSprite;

	private static Dictionary<EComposeListType, string>? _composeTypeName;

	public const int EXCHANGE_COUNT = 2;

	public const string EXCHANGE_MATERIAL_NOT_ENOUGHT_TEXT_PATTERN = "<color=#dc0300>{0}</color>";

	public const string EXCHANGE_MATERIAL_ENOUGHT_TEXT_PATTERN = "<color=#ffffff>{0}</color>";

	public const string EXCHANGE_MATERIAL_NOT_ENOUGHT_TEXT_PATTERN_B = "<color=#c25757>{0}</color>";

	public const string EXCHANGE_MATERIAL_ENOUGHT_TEXT_PATTERN_B = "<color=#36cd33>{0}</color>";

	public static Dictionary<EComposeListType, string> ComposeTypeSprite => _composeTypeSprite;

	public static Dictionary<EComposeListType, string> ComposeTypeName => _composeTypeName;

	static ComposeDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_composeTypeSprite = new Dictionary<EComposeListType, string>
		{
			{
				EComposeListType.Purification,
				"SP_Purification"
			},
			{
				EComposeListType.Exchange,
				"SP_Exchange"
			},
			{
				EComposeListType.ReagentProduction,
				"SP_ReagentProduction"
			},
			{
				EComposeListType.Structure,
				"SP_Structure"
			},
			{
				EComposeListType.Collect,
				"SP_Collect"
			}
		};
		_composeTypeName = new Dictionary<EComposeListType, string>
		{
			{
				EComposeListType.Purification,
				"Text_Purification_Text"
			},
			{
				EComposeListType.Exchange,
				"Text_Exchange_Text"
			},
			{
				EComposeListType.ReagentProduction,
				"Text_ReagentProduction_Text"
			},
			{
				EComposeListType.Structure,
				"Text_Structure_Text"
			},
			{
				EComposeListType.Collect,
				"GatherCraft_Title"
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		_composeTypeSprite = null;
		_composeTypeName = null;
	}

	public static bool IsPurificationLikeType(EComposeListType type)
	{
		if (type != EComposeListType.Purification)
		{
			return type == EComposeListType.Collect;
		}
		return true;
	}
}
