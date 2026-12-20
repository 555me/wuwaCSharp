using System;
using System.Collections.Generic;
using Aki.Config;

public class MechaActionTagDisableHandler : DisableHandler<InputFunctionContext>
{
	[StaticVariableRuleIgnore]
	private static List<int> MechaGoBattleActionDisableTags = new List<int>();

	[StaticVariableRuleIgnore]
	private static List<int> MechaGoDownActionDisableTags = new List<int>();

	[StaticVariableRuleIgnore]
	private static bool HasLoadConfig = false;

	private static void LazyLoadConfig()
	{
		if (HasLoadConfig)
		{
			return;
		}
		foreach (string item in ConfigCommonParamById.GetStringArrayConfig("DisableMechaGoBattleTags") ?? Array.Empty<string>())
		{
			MechaGoBattleActionDisableTags.Add(GameplayTagDefine.EGameplayTagId[item]);
		}
		foreach (string item2 in ConfigCommonParamById.GetStringArrayConfig("DisableMechaGoDownTags") ?? Array.Empty<string>())
		{
			MechaGoDownActionDisableTags.Add(GameplayTagDefine.EGameplayTagId[item2]);
		}
		HasLoadConfig = true;
	}

	protected override bool ShouldStop(InputFunctionContext context)
	{
		LazyLoadConfig();
		BaseTagComponent component = context.Entity.GetComponent<BaseTagComponent>();
		if (component == null)
		{
			return false;
		}
		if (component != null && component.HasTag(GameplayTagDefine.EGameplayTagId["角色.BaseRole.技能通用标识.幻象变身中"]) && (component == null || !component.HasTag(GameplayTagDefine.EGameplayTagId["角色.BaseRole.技能通用标识.幻象变身中.可输入"])))
		{
			return true;
		}
		if (!MechaFunctionHelper.CurrentIsOnMecha())
		{
			return component.HasAnyTag(MechaGoBattleActionDisableTags);
		}
		if (context.SkillId == 800048 || context.SkillId == 800083)
		{
			return false;
		}
		return component.HasAnyTag(MechaGoDownActionDisableTags);
	}
}
