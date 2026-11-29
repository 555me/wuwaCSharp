using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.TowerDefenseEvent.Model;

public interface ITowerDefenseEventEntityBaseModel
{
	static abstract ITowerDefenseEventCombatInfo? BuildModel(EntityPb entityData, Dictionary<string, EntityComponentPb> componentDataMap);

	static abstract void Clear();
}
