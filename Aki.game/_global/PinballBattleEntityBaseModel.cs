using System.Collections.Generic;
using Aki.Protocol;

public abstract class PinballBattleEntityBaseModel
{
	public static IPinballBattleCombatInfo? BuildModel(EntityPb entityData, Dictionary<string, EntityComponentPb> componentDataMap)
	{
		return null;
	}

	public static void Clear()
	{
	}
}
