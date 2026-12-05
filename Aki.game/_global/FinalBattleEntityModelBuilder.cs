using System.Collections.Generic;
using Aki.Protocol;

public class FinalBattleEntityModelBuilder
{
	public static IFinalBattleCombatInfo? Get(EntityPb entityData, Dictionary<string, EntityComponentPb> componentDataMap)
	{
		return FinalBattleEntityModel.BuildModel(entityData, componentDataMap);
	}

	public static void Clear()
	{
		FinalBattleEntityModel.Clear();
	}
}
