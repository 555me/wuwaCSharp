using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.KuroSimpleCombat.PB;

public class PinballBattleSubModel : KscSubModelBase
{
	public Nullable WorldConfigCache;

	public UDataTable? BulletDataTable;

	public UKSC_DA_Shape2D_World? ShapeWorldDa;

	public UKSC_DA_Shape2D_WorldBounds? ShapeWorldBoundsDa;

	public UDataTable? ShapeMaterialDt;

	public readonly PinballBattleHeadStateManager PinballBattleHeadStateManager = new PinballBattleHeadStateManager();

	public Dictionary<int, PinballAttr> PinballPropertyConfigs = new Dictionary<int, PinballAttr>();

	public Dictionary<int, UKSC_DA_Buff> LoadedBuffDaMap = new Dictionary<int, UKSC_DA_Buff>();

	public Dictionary<int, HashSet<int>> RoleBornBuffsMap = new Dictionary<int, HashSet<int>>();

	public Dictionary<int, Dictionary<EKSC_AttrType, float>> PinballMonsterAttrConfigs = new Dictionary<int, Dictionary<EKSC_AttrType, float>>();

	private readonly Dictionary<int, Dictionary<EKSC_AttrType, float>> RoleBaseAttrsRecord = new Dictionary<int, Dictionary<EKSC_AttrType, float>>();

	private Dictionary<EKSC_AttrType, int>? DefaultAttrs;

	public float ComboEfficiency;

	private readonly Dictionary<int, IPinballBattleCombatInfo> AllEntities = new Dictionary<int, IPinballBattleCombatInfo>();

	private readonly Dictionary<int, int> TeamRoleId2CreatureId = new Dictionary<int, int>();

	public int GameState;

	public int LevelId;

	public int CurWave = 1;

	public int UsedReviveTime;

	public int MaxReviveTime;

	public List<PinballFormationRolePb>? FormationData;

	public float Score;

	public int Combo;

	public List<float> LevelScoreTargetList = new List<float>();

	public float MaxScore;

	public int[] StarInfo = new int[3];

	public Dictionary<EKSC_AttrType, float> MonsterAttrRate = new Dictionary<EKSC_AttrType, float>();

	private float ScoreRatio = 1f;

	public List<int>? TeamBuffList;

	public List<PinballFormationRolePb>? PreloadFormationData;

	public Dictionary<int, PinballRoleTotalInfo> RoleTotalMap = new Dictionary<int, PinballRoleTotalInfo>();

	public int DashTimes;

	public int FullEnergyTimes;

	public int AttackTimes;

	public int BossSkillTimes;

	public readonly EntitySpawnTracker FirstWaveMonsterTracker = new EntitySpawnTracker();

	public readonly EntitySpawnTracker CurWaveMachineTracker = new EntitySpawnTracker();

	protected override bool OnInit()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		Nullable worldConfigCache = null;
		AkiMapSource mapConfig = GameModeModel.Instance.MapConfig;
		int mapId = mapConfig.MapId;
		if (mapId != 0)
		{
			worldConfigCache = PinballBattleConfig.Instance.GetWorldConfigByMapId(mapId);
		}
		if (!worldConfigCache.HasValue)
		{
			worldConfigCache = PinballBattleConfig.Instance.GetWorldConfig(1);
		}
		WorldConfigCache = worldConfigCache;
		PinballBattleHeadStateManager?.Init();
		return true;
	}

	protected override bool OnClear()
	{
		WorldConfigCache = null;
		BulletDataTable = null;
		ShapeWorldDa = null;
		ShapeWorldBoundsDa = null;
		ShapeMaterialDt = null;
		DefaultAttrs = null;
		PinballBattleHeadStateManager?.Clear();
		PinballPropertyConfigs.Clear();
		LoadedBuffDaMap.Clear();
		RoleBornBuffsMap.Clear();
		PinballMonsterAttrConfigs.Clear();
		MonsterAttrRate.Clear();
		RoleBaseAttrsRecord.Clear();
		GameState = 0;
		LevelId = 0;
		CurWave = 1;
		UsedReviveTime = 0;
		MaxReviveTime = 0;
		FormationData = null;
		Score = 0f;
		Combo = 0;
		LevelScoreTargetList.Clear();
		MaxScore = 0f;
		StarInfo = new int[3];
		PreloadFormationData = null;
		RoleTotalMap.Clear();
		DashTimes = 0;
		FullEnergyTimes = 0;
		AttackTimes = 0;
		BossSkillTimes = 0;
		FirstWaveMonsterTracker.Reset();
		CurWaveMachineTracker.Reset();
		return true;
	}

	public override string GetSkillDtPath()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable worldConfigCache = ref WorldConfigCache;
		object obj;
		if (!worldConfigCache.HasValue)
		{
			obj = null;
		}
		else
		{
			PinballWorldConfig valueOrDefault = worldConfigCache.GetValueOrDefault();
			obj = valueOrDefault.SkillDtPath;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public override string GetEntityDtPath()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable worldConfigCache = ref WorldConfigCache;
		object obj;
		if (!worldConfigCache.HasValue)
		{
			obj = null;
		}
		else
		{
			PinballWorldConfig valueOrDefault = worldConfigCache.GetValueOrDefault();
			obj = valueOrDefault.EntityDtPath;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public string GetBulletDtPath()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable worldConfigCache = ref WorldConfigCache;
		object obj;
		if (!worldConfigCache.HasValue)
		{
			obj = null;
		}
		else
		{
			PinballWorldConfig valueOrDefault = worldConfigCache.GetValueOrDefault();
			obj = valueOrDefault.BulletDtPath;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public string GetWorldDaPath()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable worldConfigCache = ref WorldConfigCache;
		object obj;
		if (!worldConfigCache.HasValue)
		{
			obj = null;
		}
		else
		{
			PinballWorldConfig valueOrDefault = worldConfigCache.GetValueOrDefault();
			obj = valueOrDefault.ShapeWorldDaPath;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public string GetWorldBoundsDaPath()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable worldConfigCache = ref WorldConfigCache;
		object obj;
		if (!worldConfigCache.HasValue)
		{
			obj = null;
		}
		else
		{
			PinballWorldConfig valueOrDefault = worldConfigCache.GetValueOrDefault();
			obj = valueOrDefault.ShapeWorldBoundsDaPath;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public string GetShapeMaterialDtPath()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable worldConfigCache = ref WorldConfigCache;
		object obj;
		if (!worldConfigCache.HasValue)
		{
			obj = null;
		}
		else
		{
			PinballWorldConfig valueOrDefault = worldConfigCache.GetValueOrDefault();
			obj = valueOrDefault.ShapeMaterialDtPath;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public IPinballBattleCombatInfo? GetEntity(int uid)
	{
		if (!AllEntities.TryGetValue(uid, out IPinballBattleCombatInfo value))
		{
			return null;
		}
		return value;
	}

	public void GetAllEntities(List<IPinballBattleCombatInfo> entities)
	{
		entities.Clear();
		foreach (IPinballBattleCombatInfo value in AllEntities.Values)
		{
			entities.Add(value);
		}
	}

	public string? TryAddEntity(IPinballBattleCombatInfo entityModel)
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

	public IPinballBattleCombatInfo? RemoveEntity(int uid)
	{
		if (AllEntities.TryGetValue(uid, out IPinballBattleCombatInfo value))
		{
			AllEntities.Remove(uid);
		}
		return value;
	}

	public void SetRoleId2CreatureId(int roleId, int creatureId)
	{
		TeamRoleId2CreatureId[roleId] = creatureId;
	}

	public KscEntityHandle? GetKscEntityByRoleId(int roleId)
	{
		if (!TeamRoleId2CreatureId.TryGetValue(roleId, out var value))
		{
			return null;
		}
		return GetKscEntityHandle(value);
	}

	public int? GetRoleIdByEntityId(int entityId)
	{
		long entityCreatureId = GetEntityCreatureId(entityId);
		foreach (KeyValuePair<int, int> item in TeamRoleId2CreatureId)
		{
			if (item.Value == entityCreatureId)
			{
				return item.Key;
			}
		}
		return null;
	}

	public int? GetRoleSlotIndex(int roleId)
	{
		if (FormationData == null)
		{
			return null;
		}
		for (int i = 0; i < FormationData.Count; i++)
		{
			if (FormationData[i].RoleId == roleId)
			{
				return i;
			}
		}
		return null;
	}

	public void SetFormationData(List<PinballFormationRolePb> formationData)
	{
		if (FormationData != null)
		{
			return;
		}
		FormationData = formationData;
		RoleTotalMap.Clear();
		foreach (PinballFormationRolePb formationDatum in FormationData)
		{
			RoleTotalMap[formationDatum.RoleId] = new PinballRoleTotalInfo
			{
				Damage = 0f,
				SkillTimes = 0,
				DropCostHp = 0f,
				HitCostHp = 0f,
				DieTimes = 0,
				ReviveTimes = 0
			};
		}
	}

	public void SetLevelScoreTargetList(IEnumerable<float> levelScoreTargetList)
	{
		LevelScoreTargetList.Clear();
		LevelScoreTargetList.AddRange(levelScoreTargetList);
		MaxScore = LevelScoreTargetList[LevelScoreTargetList.Count - 1];
	}

	public void SetScore(float newScore)
	{
		if (MaxScore > 0f && Score >= MaxScore)
		{
			return;
		}
		float num = ((MaxScore > 0f) ? 1f : newScore);
		float num2 = ((newScore < num) ? num : newScore);
		if (num2 != Score)
		{
			if (MaxScore > 0f && num2 > MaxScore)
			{
				Score = MaxScore;
			}
			else
			{
				Score = num2;
			}
			EventSystem.Instance.Emit(EEventName.OnPinballScoreChanged, (int)num2);
		}
	}

	public void SetCombo(int newCombo)
	{
		if (newCombo != Combo)
		{
			Combo = newCombo;
			EventSystem.Instance.Emit(EEventName.OnPinballComboChanged, newCombo);
		}
	}

	public void UpdateDamageInfo(TMap<int, int> damageInfo)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		float num = 0f;
		Enumerator<int, int> enumerator = damageInfo.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				var (entityId, num4) = enumerator.Current;
				int valueOrDefault = GetRoleIdByEntityId(entityId).GetValueOrDefault();
				if (valueOrDefault != 0)
				{
					if (RoleTotalMap.TryGetValue(valueOrDefault, out PinballRoleTotalInfo value))
					{
						value.Damage = num4;
					}
					num += (float)num4;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		float score = num * ScoreRatio;
		SetScore(score);
	}

	public PinballSettlePayload GetPayloadData()
	{
		PinballSettlePayload val = PinballSettlePayload.Create();
		val.Score = (int)Score;
		val.DashTimes = DashTimes;
		val.FullEnergyTimes = FullEnergyTimes;
		val.AttackTimes = AttackTimes;
		val.BossSkillTimes = BossSkillTimes;
		if (FormationData != null)
		{
			foreach (PinballFormationRolePb formationDatum in FormationData)
			{
				PinballResultRolePb val2 = PinballResultRolePb.Create();
				val2.RoleId = formationDatum.RoleId;
				if (RoleTotalMap.TryGetValue(formationDatum.RoleId, out PinballRoleTotalInfo value))
				{
					val2.Damage = (int)value.Damage;
					val2.SkillTimes = value.SkillTimes;
					val2.DropCostHp = (int)value.DropCostHp;
					val2.HitCostHp = (int)value.HitCostHp;
					val2.TempDieTimes = value.DieTimes;
					val2.TempReviveTimes = value.ReviveTimes;
				}
				val.RolePbs.Add(val2);
			}
		}
		return val;
	}

	public bool CheckBonusFullWin()
	{
		if (MaxScore <= 0f)
		{
			return false;
		}
		return Score >= MaxScore;
	}

	public void GetRoleBornAttrs(PinballFormationRolePb roleData, Dictionary<EKSC_AttrType, float> outAttrs)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Invalid comparison between Unknown and I4
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		PinballBattleConfig instance = PinballBattleConfig.Instance;
		if (instance.GetRoleConfig(roleData.RoleId).HasValue)
		{
			Nullable roleLevelConfig = instance.GetRoleLevelConfig(roleData.LevelId);
			if (roleLevelConfig.HasValue)
			{
				PinballRoleLevelConfig value = roleLevelConfig.Value;
				Nullable attrConfig = instance.GetAttrConfig(value.Prop);
				if (attrConfig.HasValue)
				{
					LoadAttrFromConfig(outAttrs, attrConfig.Value);
				}
			}
		}
		if (!roleData.HasWeapon)
		{
			return;
		}
		Nullable weaponConfig = instance.GetWeaponConfig(roleData.WeaponId);
		if (!weaponConfig.HasValue)
		{
			return;
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			PinballWeaponConfig value2 = weaponConfig.Value;
			if (num2 >= value2.PropListLength)
			{
				break;
			}
			value2 = weaponConfig.Value;
			int configId = value2.PropList(num);
			Nullable weaponAttrConfig = instance.GetWeaponAttrConfig(configId);
			if (weaponAttrConfig.HasValue)
			{
				PinballWeaponAttr value3 = weaponAttrConfig.Value;
				if (value3.KscAttrType != 0)
				{
					value3 = weaponAttrConfig.Value;
					EKSC_AttrType val = (EKSC_AttrType)(byte)value3.KscAttrType;
					value3 = weaponAttrConfig.Value;
					AddToAttrMap(outAttrs, val, value3.ProperVal);
					if ((int)val == 2)
					{
						value3 = weaponAttrConfig.Value;
						AddToAttrMap(outAttrs, (EKSC_AttrType)3, value3.ProperVal);
						value3 = weaponAttrConfig.Value;
						AddToAttrMap(outAttrs, (EKSC_AttrType)13, value3.ProperVal);
					}
				}
			}
			num++;
		}
	}

	public HashSet<int>? GetRoleBornBuffs(PinballFormationRolePb roleData, bool isLeader)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		PinballBattleConfig instance = PinballBattleConfig.Instance;
		Nullable roleConfig = instance.GetRoleConfig(roleData.RoleId);
		if (!roleConfig.HasValue)
		{
			return null;
		}
		HashSet<int> hashSet = new HashSet<int>();
		int num = 0;
		PinballRoleConfig value;
		while (true)
		{
			int num2 = num;
			value = roleConfig.Value;
			if (num2 >= value.BornBuffLength)
			{
				break;
			}
			value = roleConfig.Value;
			int num3 = value.BornBuff(num);
			if (num3 != 0)
			{
				hashSet.Add(num3);
			}
			num++;
		}
		if (isLeader)
		{
			int num4 = 0;
			while (true)
			{
				int num5 = num4;
				value = roleConfig.Value;
				if (num5 >= value.LeaderBuffLength)
				{
					break;
				}
				value = roleConfig.Value;
				int num6 = value.LeaderBuff(num4);
				if (num6 != 0)
				{
					hashSet.Add(num6);
				}
				num4++;
			}
		}
		if (roleData.HasWeapon)
		{
			Nullable weaponConfig = instance.GetWeaponConfig(roleData.WeaponId);
			if (weaponConfig.HasValue)
			{
				PinballWeaponConfig value2 = weaponConfig.Value;
				Nullable weaponMainEntryConfig = instance.GetWeaponMainEntryConfig(value2.MainEntry);
				if (weaponMainEntryConfig.HasValue)
				{
					PinballWeaponMainEntry value3 = weaponMainEntryConfig.Value;
					if (value3.Buff != 0)
					{
						value3 = weaponMainEntryConfig.Value;
						hashSet.Add(value3.Buff);
					}
				}
			}
		}
		for (int i = 0; i < roleData.RandomAffixIds.Count; i++)
		{
			int configId = roleData.RandomAffixIds[i];
			Nullable weaponSubEntryConfig = instance.GetWeaponSubEntryConfig(configId);
			if (weaponSubEntryConfig.HasValue)
			{
				PinballWeaponSubEntry value4 = weaponSubEntryConfig.Value;
				if (value4.Buff != 0)
				{
					value4 = weaponSubEntryConfig.Value;
					hashSet.Add(value4.Buff);
				}
			}
		}
		return hashSet;
	}

	public void GetTeamAttrs(int attrId, Dictionary<EKSC_AttrType, float> outAttrs)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable attrConfig = PinballBattleConfig.Instance.GetAttrConfig(attrId);
		if (attrConfig.HasValue)
		{
			LoadAttrFromConfig(outAttrs, attrConfig.Value, isTeam: true);
		}
	}

	public void GetCommonAttrs(Dictionary<EKSC_AttrType, float> attrMap, PinballAttr attrConfig)
	{
		attrMap[(EKSC_AttrType)2] = attrConfig.LifeMax;
		attrMap[(EKSC_AttrType)3] = attrConfig.Life;
		attrMap[(EKSC_AttrType)13] = attrConfig.Life;
		attrMap[(EKSC_AttrType)7] = attrConfig.Atk;
		attrMap[(EKSC_AttrType)10] = attrConfig.Def;
		attrMap[(EKSC_AttrType)8] = attrConfig.Crit;
		attrMap[(EKSC_AttrType)9] = attrConfig.CritDamage;
		attrMap[(EKSC_AttrType)15] = attrConfig.DamageChange;
		attrMap[(EKSC_AttrType)44] = attrConfig.DamageAmplify1;
		attrMap[(EKSC_AttrType)201] = attrConfig.DamageChangeAuto;
		attrMap[(EKSC_AttrType)202] = attrConfig.DamageChangeStrong;
		attrMap[(EKSC_AttrType)203] = attrConfig.DamageChangeSkill;
		attrMap[(EKSC_AttrType)204] = attrConfig.DamageChangeSprint;
		attrMap[(EKSC_AttrType)205] = attrConfig.DamageChangeSummon;
		attrMap[(EKSC_AttrType)16] = attrConfig.DamageReduce;
		attrMap[(EKSC_AttrType)230] = attrConfig.DamageReduceAuto;
		attrMap[(EKSC_AttrType)231] = attrConfig.DamageReduceStrong;
		attrMap[(EKSC_AttrType)232] = attrConfig.DamageReduceSkill;
		attrMap[(EKSC_AttrType)233] = attrConfig.DamageReduceSprint;
		attrMap[(EKSC_AttrType)234] = attrConfig.DamageReduceSummon;
		attrMap[(EKSC_AttrType)35] = attrConfig.HealEfficiency;
		attrMap[(EKSC_AttrType)51] = attrConfig.ProtectEfficiency;
		attrMap[(EKSC_AttrType)50] = attrConfig.ProtectMax;
	}

	private void LoadAttrFromConfig(Dictionary<EKSC_AttrType, float> attrMap, PinballAttr attrConfig, bool isTeam = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		GetCommonAttrs(attrMap, attrConfig);
		if (!isTeam)
		{
			attrMap[(EKSC_AttrType)71] = attrConfig.EnergyMax;
			attrMap[(EKSC_AttrType)70] = attrConfig.Energy;
			attrMap[(EKSC_AttrType)72] = attrConfig.EnergyRecoverSpeed;
			attrMap[(EKSC_AttrType)74] = attrConfig.EnergyEfficiency;
			return;
		}
		attrMap[(EKSC_AttrType)76] = attrConfig.SprintEnergyMax;
		attrMap[(EKSC_AttrType)75] = attrConfig.SprintEnergy;
		attrMap[(EKSC_AttrType)77] = attrConfig.SprintEnergyRecoverSpeed;
		attrMap[(EKSC_AttrType)79] = attrConfig.SprintEnergyEfficiency;
		attrMap[(EKSC_AttrType)81] = attrConfig.FeverEnergyMax;
		attrMap[(EKSC_AttrType)80] = attrConfig.FeverEnergy;
		attrMap[(EKSC_AttrType)82] = attrConfig.FeverEnergyRecoverSpeed;
		attrMap[(EKSC_AttrType)84] = attrConfig.FeverEnergyEfficiency;
	}

	private void AddToAttrMap(Dictionary<EKSC_AttrType, float> attrMap, EKSC_AttrType attrType, float value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if ((int)attrType != 0)
		{
			attrMap.TryGetValue(attrType, out var value2);
			attrMap[attrType] = value2 + value;
		}
	}

	public Dictionary<EKSC_AttrType, int> GetDefaultAttrs(TMap<EKSC_AttrType, int> attrs)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (DefaultAttrs == null)
		{
			DefaultAttrs = new Dictionary<EKSC_AttrType, int>(attrs.Num());
			Enumerator<EKSC_AttrType, int> enumerator = attrs.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					var (key, value) = enumerator.Current;
					DefaultAttrs[key] = value;
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		return DefaultAttrs;
	}

	public void InitMonsterAttrConfigs()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PinballMonsterAttr> allMonsterAttrConfigs = PinballBattleConfig.Instance.GetAllMonsterAttrConfigs();
		if (allMonsterAttrConfigs == null)
		{
			return;
		}
		foreach (PinballMonsterAttr item in allMonsterAttrConfigs)
		{
			PinballMonsterAttr current = item;
			Dictionary<EKSC_AttrType, float> dictionary = new Dictionary<EKSC_AttrType, float>();
			dictionary[(EKSC_AttrType)2] = current.LifeMax;
			dictionary[(EKSC_AttrType)3] = current.Life;
			dictionary[(EKSC_AttrType)13] = current.Life;
			dictionary[(EKSC_AttrType)7] = current.Atk;
			dictionary[(EKSC_AttrType)10] = current.Def;
			dictionary[(EKSC_AttrType)8] = current.Crit;
			dictionary[(EKSC_AttrType)9] = current.CritDamage;
			dictionary[(EKSC_AttrType)44] = current.DamageAmplify1;
			dictionary[(EKSC_AttrType)16] = current.DamageReduce;
			dictionary[(EKSC_AttrType)230] = current.DamageReduceAuto;
			dictionary[(EKSC_AttrType)231] = current.DamageReduceStrong;
			dictionary[(EKSC_AttrType)232] = current.DamageReduceSkill;
			dictionary[(EKSC_AttrType)233] = current.DamageReduceSprint;
			dictionary[(EKSC_AttrType)234] = current.DamageReduceSummon;
			dictionary[(EKSC_AttrType)50] = current.ProtectMax;
			PinballMonsterAttrConfigs[current.Id] = dictionary;
		}
	}

	public void SetLevelConfig(Nullable config)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		int num;
		if (!config.HasValue)
		{
			num = 0;
		}
		else
		{
			PinballLevelConfig value = config.Value;
			num = value.ScoreRatio;
		}
		int num2 = num;
		ScoreRatio = 1f + (float)num2 * 0.0001f;
	}

	public int GetMaxWave()
	{
		return (PinballConfig.Instance?.GetPinballWaveConfigListByLevel(LevelId)?.Count).GetValueOrDefault();
	}

	public bool IsRoleLeader(int roleId)
	{
		if (FormationData != null && FormationData.Count > 0)
		{
			return FormationData[0].RoleId == roleId;
		}
		return false;
	}

	public void SetRoleBaseAttrsRecord(PinballFormationRolePb roleData, Dictionary<EKSC_AttrType, float> attrs)
	{
		if (!RoleBaseAttrsRecord.TryGetValue(roleData.RoleId, out Dictionary<EKSC_AttrType, float> value))
		{
			value = new Dictionary<EKSC_AttrType, float>();
			RoleBaseAttrsRecord[roleData.RoleId] = value;
		}
		value[(EKSC_AttrType)2] = (attrs.TryGetValue((EKSC_AttrType)2, out var value2) ? value2 : 0f);
		value[(EKSC_AttrType)7] = (attrs.TryGetValue((EKSC_AttrType)7, out var value3) ? value3 : 0f);
	}

	public float GetRoleContribution(PinballResultRolePb rolePb, float totalDamage)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		Nullable worldConfigCache = WorldConfigCache;
		if (!worldConfigCache.HasValue)
		{
			return 0f;
		}
		float num = totalDamage;
		float value = 0f;
		float value2 = 0f;
		if (RoleBaseAttrsRecord.TryGetValue(rolePb.RoleId, out Dictionary<EKSC_AttrType, float> value3))
		{
			value3.TryGetValue((EKSC_AttrType)7, out value);
			value3.TryGetValue((EKSC_AttrType)2, out value2);
		}
		float num2 = num;
		float num3 = value * value2;
		PinballWorldConfig value4 = worldConfigCache.Value;
		num = num2 * (num3 / (float)value4.DamageResultAttrRatio);
		value4 = worldConfigCache.Value;
		if (value4.DamageResultTeamRatiosLength > 1)
		{
			float num4 = num;
			float num5;
			if (!IsRoleLeader(rolePb.RoleId))
			{
				value4 = worldConfigCache.Value;
				num5 = value4.DamageResultTeamRatios(1);
			}
			else
			{
				value4 = worldConfigCache.Value;
				num5 = value4.DamageResultTeamRatios(0);
			}
			num = num4 * num5;
		}
		value4 = worldConfigCache.Value;
		if (value4.DamageResultClassRatiosLength > 2)
		{
			Nullable roleConfig = PinballBattleConfig.Instance.GetRoleConfig(rolePb.RoleId);
			if (roleConfig.HasValue)
			{
				PinballRoleConfig value5 = roleConfig.Value;
				if (value5.PinballClassLength > 0)
				{
					value5 = roleConfig.Value;
					switch (value5.PinballClass(0))
					{
					case 1:
					{
						float num8 = num;
						value4 = worldConfigCache.Value;
						num = num8 * value4.DamageResultClassRatios(0);
						break;
					}
					case 2:
					{
						float num7 = num;
						value4 = worldConfigCache.Value;
						num = num7 * value4.DamageResultClassRatios(1);
						break;
					}
					case 3:
					{
						float num6 = num;
						value4 = worldConfigCache.Value;
						num = num6 * value4.DamageResultClassRatios(2);
						break;
					}
					}
				}
			}
		}
		float num9 = num;
		float num10 = rolePb.SkillTimes;
		value4 = worldConfigCache.Value;
		return num9 * (1f + num10 * value4.DamageResultSkillRatio);
	}
}
