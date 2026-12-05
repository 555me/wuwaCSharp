using System;
using System.Collections.Generic;
using Aki.Protocol;

public class PotatoEntityModelBuilder
{
	[StaticVariableRuleIgnore]
	private static readonly Func<EntityPb, Dictionary<string, EntityComponentPb>, IPotatoCombatInfo?>[] ModelTypes = new Func<EntityPb, Dictionary<string, EntityComponentPb>, IPotatoCombatInfo>[2]
	{
		PotatoActivityEntityModel.BuildModel,
		PotatoEntityModel.BuildModel
	};

	public static IPotatoCombatInfo? Get(EntityPb entityData, Dictionary<string, EntityComponentPb> componentDataMap)
	{
		Func<EntityPb, Dictionary<string, EntityComponentPb>, IPotatoCombatInfo>[] modelTypes = ModelTypes;
		for (int i = 0; i < modelTypes.Length; i++)
		{
			IPotatoCombatInfo potatoCombatInfo = modelTypes[i](entityData, componentDataMap);
			if (potatoCombatInfo != null)
			{
				return potatoCombatInfo;
			}
		}
		return null;
	}

	public static void Clear()
	{
		PotatoActivityEntityModel.Clear();
		PotatoEntityModel.Clear();
	}
}
