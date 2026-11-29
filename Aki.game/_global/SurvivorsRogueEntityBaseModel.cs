using System.Collections.Generic;
using Aki.Protocol;

public abstract class SurvivorsRogueEntityBaseModel
{
	public static ISurvivorsRogueCombatInfo? BuildModel(EntityPb entityData, Dictionary<string, EntityComponentPb> componentDataMap)
	{
		return null;
	}

	public static void Clear()
	{
	}
}
