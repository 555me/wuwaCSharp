using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.TowerDefenseEvent.Model;

public class TowerDefenseEventMonsterModel : TowerDefenseEventEntityModel, ITowerDefenseEventMonsterInfo, ITowerDefenseEventCombatInfo, ITowerDefenseEventConfigInfo
{
	[StaticVariableRuleIgnore]
	private static readonly Pool<TowerDefenseEventMonsterModel> MonsterPool = new Pool<TowerDefenseEventMonsterModel>(100, (Func<TowerDefenseEventMonsterModel>)(() => new TowerDefenseEventMonsterModel()), (Action<TowerDefenseEventMonsterModel>)null);

	public int ConfigId { get; set; }

	public ETowerDefenseEventMonsterDeathType DeathType { get; set; }

	public int BuffRadius { get; set; }

	public List<int>? BuffIds { get; set; }

	public List<int>? SpawnIds { get; set; }

	public int PolluteRadius { get; set; }

	public static TowerDefenseEventMonsterModel InitFromConfigId(int configId)
	{
		TowerDefenseEventMonsterModel towerDefenseEventMonsterModel = MonsterPool.Get() ?? MonsterPool.Create();
		towerDefenseEventMonsterModel.ConfigId = configId;
		return towerDefenseEventMonsterModel;
	}

	public new static ITowerDefenseEventCombatInfo? BuildModel(EntityPb entityData, Dictionary<string, EntityComponentPb> componentDataMap)
	{
		if (!componentDataMap.ContainsKey("SimpleCombatComponentPb") || !componentDataMap.TryGetValue("TrapDefenseComponentPb", out EntityComponentPb value))
		{
			return null;
		}
		if (value.TrapDefenseComponentPb.MonsterPbData == null)
		{
			return null;
		}
		TowerDefenseEventMonsterModel towerDefenseEventMonsterModel = MonsterPool.Get() ?? MonsterPool.Create();
		towerDefenseEventMonsterModel.InitFromProto(entityData, componentDataMap);
		return towerDefenseEventMonsterModel;
	}

	public new static void Clear()
	{
		MonsterPool.Clear();
	}

	protected override void InitFromProto(EntityPb entityData, Dictionary<string, EntityComponentPb> componentDataMap)
	{
		base.InitFromProto(entityData, componentDataMap);
		TrapDefenseComponentPb trapDefenseComponentPb = componentDataMap["TrapDefenseComponentPb"].TrapDefenseComponentPb;
		ConfigId = trapDefenseComponentPb.MonsterPbData.ConfigId;
		DeathType = ETowerDefenseEventMonsterDeathType.Normal;
		BuffRadius = 0;
		BuffIds = null;
		SpawnIds = null;
		PolluteRadius = 0;
	}

	public override void Update(ITowerDefenseEventCombatInfo other)
	{
		base.Update(other);
		if (other is ITowerDefenseEventMonsterInfo towerDefenseEventMonsterInfo)
		{
			ConfigId = towerDefenseEventMonsterInfo.ConfigId;
			DeathType = towerDefenseEventMonsterInfo.DeathType;
			BuffRadius = towerDefenseEventMonsterInfo.BuffRadius;
			BuffIds = towerDefenseEventMonsterInfo.BuffIds;
			SpawnIds = towerDefenseEventMonsterInfo.SpawnIds;
			PolluteRadius = towerDefenseEventMonsterInfo.PolluteRadius;
		}
		else
		{
			ConfigId = 0;
			DeathType = ETowerDefenseEventMonsterDeathType.Normal;
			BuffRadius = 0;
			BuffIds = null;
			SpawnIds = null;
			PolluteRadius = 0;
		}
	}

	public override void Reset()
	{
		base.Reset();
		ConfigId = 0;
		DeathType = ETowerDefenseEventMonsterDeathType.Normal;
		BuffRadius = 0;
		BuffIds = null;
		SpawnIds = null;
		PolluteRadius = 0;
	}

	public override void Release()
	{
		Reset();
		MonsterPool.Put(this);
	}

	public new ITowerDefenseEventCombatInfo Clone()
	{
		TowerDefenseEventMonsterModel towerDefenseEventMonsterModel = MonsterPool.Get() ?? MonsterPool.Create();
		towerDefenseEventMonsterModel.Update(this);
		return towerDefenseEventMonsterModel;
	}
}
