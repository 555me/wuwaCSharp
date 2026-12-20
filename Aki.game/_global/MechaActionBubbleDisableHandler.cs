public class MechaActionBubbleDisableHandler : DisableHandler<InputFunctionContext>
{
	protected override bool ShouldStop(InputFunctionContext context)
	{
		if (context.SkillId != 800083)
		{
			return false;
		}
		BaseTagComponent component = context.Entity.GetComponent<BaseTagComponent>();
		bool num = component.HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.状态.水中"]) || component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.正常潜水"]) || component.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.水下战斗区域开启.处于区域内部"]);
		bool flag = component.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.水下战斗区域开启.禁用水下战斗区域"]);
		bool flag2 = component.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.准用潜水"]);
		return (!num || !flag2) | flag;
	}
}
