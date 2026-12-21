public static class MechaFunctionHelper
{
	public static bool CurrentIsOnMecha()
	{
		return SceneTeamModel.Instance.GetCurrentTeamItem?.IsMecha() ?? false;
	}

	public static bool IsMechaFlying()
	{
		SceneTeamItem getCurrentTeamItem = SceneTeamModel.Instance.GetCurrentTeamItem;
		if (getCurrentTeamItem != null && getCurrentTeamItem.IsMecha())
		{
			EntityHandle? entityHandle = getCurrentTeamItem.EntityHandle;
			object obj;
			if (entityHandle == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = entityHandle.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
			}
			BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
			if (baseTagComponent != null)
			{
				return baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.机甲喷射飞行"]);
			}
		}
		return false;
	}

	public static bool IsBubbleSkill(int skillId)
	{
		return skillId == 800083;
	}

	public static string GetTipsTextKey(int skillId)
	{
		if (IsBubbleSkill(skillId))
		{
			return "No_CavitationZone";
		}
		if (CurrentIsOnMecha())
		{
			return "Flying_Tip_002";
		}
		return "Mecha_NoMecha";
	}
}
