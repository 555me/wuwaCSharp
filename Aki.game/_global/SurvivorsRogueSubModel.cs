using System.Collections.Generic;
using UnrealEngine;

public class SurvivorsRogueSubModel : KscSubModelBase
{
	public static readonly string SkillDtPath = "/Game/Aki/Data/SimpleCombat/2_7XingCunZhe/Player/DT_KscSkill.DT_KscSkill";

	public static readonly string EntityDtPath = "/Game/Aki/Data/SimpleCombat/2_7XingCunZhe/Player/DT_KscEntity.DT_KscEntity";

	public static readonly string BulletDtPath = "/Game/Aki/Data/SimpleCombat/2_7XingCunZhe/CDT_KuroBulletData_XCZ_New.CDT_KuroBulletData_XCZ_New";

	public UDataTable? BulletDataTable;

	private readonly Dictionary<long, ISurvivorsRogueCombatInfo> AllEntities = new Dictionary<long, ISurvivorsRogueCombatInfo>();

	public List<AKSC_Entity> WeaponKscEntities = new List<AKSC_Entity>();

	public int GoldNum;

	public int KillComboStage;

	public override string GetSkillDtPath()
	{
		return SkillDtPath;
	}

	public override string GetEntityDtPath()
	{
		return EntityDtPath;
	}

	public ISurvivorsRogueCombatInfo? GetEntity(long uid)
	{
		if (!AllEntities.TryGetValue(uid, out ISurvivorsRogueCombatInfo value))
		{
			return null;
		}
		return value;
	}

	public void GetAllEntities(List<ISurvivorsRogueCombatInfo> entities)
	{
		entities.Clear();
		foreach (ISurvivorsRogueCombatInfo value in AllEntities.Values)
		{
			entities.Add(value);
		}
	}

	public string? TryAddEntity(ISurvivorsRogueCombatInfo entityModel)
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

	public ISurvivorsRogueCombatInfo? RemoveEntity(int uid)
	{
		if (AllEntities.TryGetValue(uid, out ISurvivorsRogueCombatInfo value))
		{
			AllEntities.Remove(uid);
			return value;
		}
		return null;
	}

	protected override bool OnClear()
	{
		AllEntities.Clear();
		WeaponKscEntities.Clear();
		GoldNum = 0;
		KillComboStage = 0;
		return true;
	}
}
