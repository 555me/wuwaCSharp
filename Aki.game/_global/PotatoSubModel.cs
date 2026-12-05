using System.Collections.Generic;
using UnrealEngine;

public class PotatoSubModel : KscSubModelBase
{
	public static readonly string HitContextTextDaPath = "/Game/Aki/Data/SimpleCombat/3_4Potato/KSC_DA_HitContextText_PTT.KSC_DA_HitContextText_PTT";

	public static readonly string BulletDtPath = "/Game/Aki/Data/SimpleCombat/3_4Potato/CDT_KuroBulletData_PTT.CDT_KuroBulletData_PTT";

	public UDataTable? BulletDataTable;

	private readonly Dictionary<long, IPotatoCombatInfo> AllEntities = new Dictionary<long, IPotatoCombatInfo>();

	public Dictionary<int, AKSC_Entity> WeaponKscEntityMap = new Dictionary<int, AKSC_Entity>();

	public Dictionary<long, int> DamageMap = new Dictionary<long, int>();

	public int GoldNum;

	public Dictionary<int, int> PropertyUpperBoundMap = new Dictionary<int, int>();

	public Dictionary<int, int> PropertyLowerBoundMap = new Dictionary<int, int>();

	public override string GetSkillDtPath()
	{
		return string.Empty;
	}

	public override string GetEntityDtPath()
	{
		return string.Empty;
	}

	public IPotatoCombatInfo? GetEntity(long uid)
	{
		if (!AllEntities.TryGetValue(uid, out IPotatoCombatInfo value))
		{
			return null;
		}
		return value;
	}

	public void GetAllEntities(List<IPotatoCombatInfo> entities)
	{
		entities.Clear();
		foreach (IPotatoCombatInfo value in AllEntities.Values)
		{
			entities.Add(value);
		}
	}

	public string? TryAddEntity(IPotatoCombatInfo entityModel)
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

	public IPotatoCombatInfo? RemoveEntity(long uid)
	{
		if (AllEntities.TryGetValue(uid, out IPotatoCombatInfo value))
		{
			AllEntities.Remove(uid);
			return value;
		}
		return null;
	}

	protected override bool OnClear()
	{
		AllEntities.Clear();
		WeaponKscEntityMap.Clear();
		DamageMap.Clear();
		GoldNum = 0;
		PropertyUpperBoundMap.Clear();
		PropertyLowerBoundMap.Clear();
		return true;
	}
}
