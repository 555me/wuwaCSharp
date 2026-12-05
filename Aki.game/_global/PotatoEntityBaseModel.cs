using System.Collections.Generic;
using Aki.Protocol;

public abstract class PotatoEntityBaseModel
{
	public static IPotatoCombatInfo? BuildModel(EntityPb entityData, Dictionary<string, EntityComponentPb> componentDataMap)
	{
		return null;
	}

	public static void Clear()
	{
	}
}
