using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop;

public class RoleDevelopDefine : IStaticVariableResetter
{
	public const int ROLE_DEVELOP_WORLD_DROP_PROMPT_PURPLE_QUALITY = 4;

	public const int ROLE_DEVELOP_WORLD_DROP_PROMPT_GOLD_QUALITY = 5;

	public const int ROLE_DEVELOP_WORLD_DROP_PROMPT_PURPLE_SOAR_LEVEL_THRESHOLD = 4;

	public const int ROLE_DEVELOP_WORLD_DROP_PROMPT_GOLD_SOAR_LEVEL_THRESHOLD = 5;

	public const int PROSPECT_ROLE_SKILL_TARGET_LEVEL = 10;

	public const int PROSPECT_ROLE_SKILL_DEFAULT_LEVEL = 1;

	public const int SKILL_PLAN_BREAKTHROUGH_LEVEL_LIMIT = 6;

	public const int PHANTOM_FETTER_TRIGGER_THRESHOLD = 5;

	public const string ROLE_DEVELOP_ITEM_STATE_TAG_PREFAB = "UiItem_ItemBRoleDevelopTag";

	public const string ROLE_DEVELOP_RESULT_LINK_PREFAB = "UiItem_RoleDevelopResultLink";

	public static List<RoleDevelopCategoryData> roleDevelopCategoryConfig;

	public static Dictionary<ERoleDevelopHotRoleTag, string> roleDevelopHotRoleTagColor;

	static RoleDevelopDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		roleDevelopCategoryConfig = new List<RoleDevelopCategoryData>
		{
			new RoleDevelopCategoryData
			{
				CategoryType = ERoleDevelopCategoryType.Overview,
				CategoryName = "RoleProject_Overview"
			},
			new RoleDevelopCategoryData
			{
				CategoryType = ERoleDevelopCategoryType.Role,
				CategoryName = "RoleProject_Role"
			},
			new RoleDevelopCategoryData
			{
				CategoryType = ERoleDevelopCategoryType.Weapon,
				CategoryName = "RoleProject_Weapon"
			},
			new RoleDevelopCategoryData
			{
				CategoryType = ERoleDevelopCategoryType.Phantom,
				CategoryName = "RoleProject_Phantom"
			},
			new RoleDevelopCategoryData
			{
				CategoryType = ERoleDevelopCategoryType.Skill,
				CategoryName = "RoleProject_Skill"
			}
		};
		roleDevelopHotRoleTagColor = new Dictionary<ERoleDevelopHotRoleTag, string>
		{
			{
				ERoleDevelopHotRoleTag.Forecast,
				"#65d5af"
			},
			{
				ERoleDevelopHotRoleTag.Rerun,
				"#87c6f1"
			},
			{
				ERoleDevelopHotRoleTag.Summon,
				"#d7ba6c"
			},
			{
				ERoleDevelopHotRoleTag.None,
				"#d7ba6c"
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		roleDevelopCategoryConfig = null;
		roleDevelopHotRoleTagColor = null;
	}
}
