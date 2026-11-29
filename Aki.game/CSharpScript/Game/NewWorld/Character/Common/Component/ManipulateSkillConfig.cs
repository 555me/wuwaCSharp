using System.Collections.Generic;
using CSharpScript.Game.Module.RoleUi;

namespace CSharpScript.Game.NewWorld.Character.Common.Component;

public static class ManipulateSkillConfig
{
	public const int MechascoutBaseRoleId = 5045;

	[StaticVariableRuleIgnore]
	private static readonly ManipulateSkillConfigData DefaultConfig = new ManipulateSkillConfigData
	{
		SkillId = 210003,
		CastSkillId = 210005,
		CancelSkillId = 210006,
		HoldingSkillId = 210007
	};

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<int, ManipulateSkillConfigData> RoleSkillConfigMap = new Dictionary<int, ManipulateSkillConfigData> { 
	{
		5045,
		new ManipulateSkillConfigData
		{
			SkillId = 5045006,
			CastSkillId = 5045007,
			CancelSkillId = 5045016,
			HoldingSkillId = 5045017
		}
	} };

	public static bool IsMechascoutRole(int roleId)
	{
		return RoleConfig.Instance.GetBaseRoleId(roleId) == 5045;
	}

	public static ManipulateSkillConfigData GetSkillConfig(int roleId)
	{
		int baseRoleId = RoleConfig.Instance.GetBaseRoleId(roleId);
		return RoleSkillConfigMap.GetValueOrDefault(baseRoleId, DefaultConfig);
	}

	public static ManipulateSkillConfigData GetDefaultConfig()
	{
		return DefaultConfig;
	}
}
