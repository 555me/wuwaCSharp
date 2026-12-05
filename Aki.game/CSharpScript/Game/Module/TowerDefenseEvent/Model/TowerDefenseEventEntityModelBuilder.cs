using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.TowerDefenseEvent.Model;

public class TowerDefenseEventEntityModelBuilder
{
	public static ITowerDefenseEventCombatInfo? Get(EntityPb entityData, Dictionary<string, EntityComponentPb> componentDataMap)
	{
		return TowerDefenseEventSpecialCellModel.BuildModel(entityData, componentDataMap) ?? TowerDefenseEventTrapModel.BuildModel(entityData, componentDataMap) ?? TowerDefenseEventMonsterModel.BuildModel(entityData, componentDataMap) ?? TowerDefenseEventEntityModel.BuildModel(entityData, componentDataMap);
	}

	public static void Clear()
	{
		TowerDefenseEventSpecialCellModel.Clear();
		TowerDefenseEventTrapModel.Clear();
		TowerDefenseEventMonsterModel.Clear();
		TowerDefenseEventEntityModel.Clear();
	}
}
