using System;

public class RoleSkillDefine : IStaticVariableResetter
{
	public const string RECOMMEND_SKILL_SHOW_TAG_RESOURCE_ID = "T_RoleDevelopRecommendA";

	public const string CORE_SKILL_SHOW_TAG_RESOURCE_ID = "T_RoleDevelopRecommendB";

	static RoleSkillDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
	}
}
