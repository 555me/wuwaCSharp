using System.Collections.Generic;
using Aki.Protocol;

public class PinballBattleEntityModelBuilder
{
	public static IPinballBattleCombatInfo? Get(EntityPb entityData, Dictionary<string, EntityComponentPb> componentDataMap)
	{
		IPinballBattleCombatInfo pinballBattleCombatInfo = PinballBattleActivityEntityModel.BuildModel(entityData, componentDataMap);
		if (pinballBattleCombatInfo != null)
		{
			return pinballBattleCombatInfo;
		}
		pinballBattleCombatInfo = PinballBattleEntityModel.BuildModel(entityData, componentDataMap);
		if (pinballBattleCombatInfo != null)
		{
			return pinballBattleCombatInfo;
		}
		return null;
	}

	public static void Clear()
	{
		PinballBattleActivityEntityModel.Clear();
		PinballBattleEntityModel.Clear();
	}
}
