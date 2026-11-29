using System;
using System.Collections.Generic;
using Aki.Protocol;

public class SurvivorsRogueEntityModelBuilder
{
	[StaticVariableRuleIgnore]
	private static readonly Func<EntityPb, Dictionary<string, EntityComponentPb>, ISurvivorsRogueCombatInfo?>[] ModelTypes = new Func<EntityPb, Dictionary<string, EntityComponentPb>, ISurvivorsRogueCombatInfo>[2]
	{
		SurvivorsRogueActivityEntityModel.BuildModel,
		SurvivorsRogueEntityModel.BuildModel
	};

	public static ISurvivorsRogueCombatInfo? Get(EntityPb entityData, Dictionary<string, EntityComponentPb> componentDataMap)
	{
		Func<EntityPb, Dictionary<string, EntityComponentPb>, ISurvivorsRogueCombatInfo>[] modelTypes = ModelTypes;
		for (int i = 0; i < modelTypes.Length; i++)
		{
			ISurvivorsRogueCombatInfo survivorsRogueCombatInfo = modelTypes[i](entityData, componentDataMap);
			if (survivorsRogueCombatInfo != null)
			{
				return survivorsRogueCombatInfo;
			}
		}
		return null;
	}

	public static void Clear()
	{
		SurvivorsRogueActivityEntityModel.Clear();
		SurvivorsRogueEntityModel.Clear();
	}
}
