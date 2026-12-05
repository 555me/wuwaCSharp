using System.Collections.Generic;
using UnrealEngine;

public class FinalBattleSubModel : KscSubModelBase
{
	public static readonly string SkillDtPath = "";

	public static readonly string EntityDtPath = "";

	public static readonly string BulletDtPath = "/Game/Aki/Data/SimpleCombat/3_5FinalBattle/DT_KuroBulletData_FinalBattle.DT_KuroBulletData_FinalBattle";

	public UDataTable? BulletDataTable;

	private readonly Dictionary<int, IFinalBattleCombatInfo> AllEntities = new Dictionary<int, IFinalBattleCombatInfo>();

	public override string GetSkillDtPath()
	{
		return SkillDtPath;
	}

	public override string GetEntityDtPath()
	{
		return EntityDtPath;
	}

	public string GetBulletDtPath()
	{
		return BulletDtPath;
	}

	public IFinalBattleCombatInfo? GetEntity(int uid)
	{
		if (!AllEntities.TryGetValue(uid, out IFinalBattleCombatInfo value))
		{
			return null;
		}
		return value;
	}

	public void GetAllEntities(List<IFinalBattleCombatInfo> entities)
	{
		entities.Clear();
		foreach (IFinalBattleCombatInfo value in AllEntities.Values)
		{
			entities.Add(value);
		}
	}

	public string? TryAddEntity(IFinalBattleCombatInfo entityModel)
	{
		if (entityModel == null || !entityModel.IsValid())
		{
			return "实体数据无效";
		}
		int uid = entityModel.Uid;
		if (AllEntities.ContainsKey(uid))
		{
			return "实体数据已存在";
		}
		AllEntities[uid] = entityModel;
		return null;
	}

	public IFinalBattleCombatInfo? RemoveEntity(int uid)
	{
		if (AllEntities.TryGetValue(uid, out IFinalBattleCombatInfo value))
		{
			AllEntities.Remove(uid);
			return value;
		}
		return null;
	}

	protected override bool OnClear()
	{
		AllEntities.Clear();
		BulletDataTable = null;
		return true;
	}

	public override bool IsCreatureIdValid(int creatureId)
	{
		return AllEntities.ContainsKey(creatureId);
	}
}
