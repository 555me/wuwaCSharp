using CSharpScript.Game.Module.RoleUi;

namespace CSharpScript.Game.Module.ComboTimeline;

public static class ComboTimelineRoleResolver
{
	[StaticVariableRuleIgnore]
	private static readonly GetTeamItemOptions TargetRoleQuery = new GetTeamItemOptions
	{
		ParamType = ETeamParamType.ConfigId,
		OnlyMyRole = true
	};

	public static SceneTeamItem? FindTeamItem(int recordedRoleId)
	{
		if (recordedRoleId <= 0)
		{
			return null;
		}
		SceneTeamModel instance = SceneTeamModel.Instance;
		SceneTeamItem teamItem = instance.GetTeamItem(recordedRoleId, TargetRoleQuery);
		if (teamItem != null)
		{
			return teamItem;
		}
		int baseRoleId = RoleConfig.Instance.GetBaseRoleId(recordedRoleId);
		if (baseRoleId <= 0)
		{
			return null;
		}
		foreach (SceneTeamItem teamItem2 in instance.GetTeamItems(onlyMyRole: true))
		{
			if (RoleConfig.Instance.GetBaseRoleId(teamItem2.GetConfigId) == baseRoleId)
			{
				return teamItem2;
			}
		}
		return null;
	}

	public static bool IsSameRole(int roleId, int otherRoleId)
	{
		if (roleId <= 0 || otherRoleId <= 0)
		{
			return false;
		}
		if (roleId == otherRoleId)
		{
			return true;
		}
		int baseRoleId = RoleConfig.Instance.GetBaseRoleId(roleId);
		if (baseRoleId > 0)
		{
			return baseRoleId == RoleConfig.Instance.GetBaseRoleId(otherRoleId);
		}
		return false;
	}

	public static bool IsTargetEntity(Entity? entity, long creatureDataId)
	{
		if (creatureDataId > 0)
		{
			if (entity == null)
			{
				return false;
			}
			return entity.GetComponent<CreatureDataComponent>()?.GetCreatureDataId() == creatureDataId;
		}
		return false;
	}
}
