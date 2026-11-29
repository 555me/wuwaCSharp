using System;
using System.Collections.Generic;
using System.Text;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.World.Model;
using UnrealEngine;

public class CharacterStatisticsComponent : EntityComponent, IStaticVariableResetter
{
	[StaticVariableRuleIgnore]
	internal static readonly string[] skillTypeToString;

	[StaticVariableRuleIgnore]
	private static readonly string[] attackTypeToString;

	private bool StatisticsEnable;

	private static List<int>? _allStatisticsEnableEntityId;

	private static Dictionary<int, Dictionary<EDamageType, DamageStatisticsData>>? _damageStaticsBySkillTypeMap;

	private static Dictionary<int, Dictionary<EAttackType, DamageStatisticsData>>? _damageStaticsByAttackTypeMap;

	private static Dictionary<int, Dictionary<EDamageType, DamageStatisticsData>>? _healStaticsBySkillTypeMap;

	private static Dictionary<int, Dictionary<EAttackType, DamageStatisticsData>>? _healStaticsByAttackTypeMap;

	private static readonly string TargetTitleFormat;

	private static int TargetMaxCountSkillType;

	private static int TargetMaxCountAttackType;

	public static double HalfLengthRecordSquared;

	private static Dictionary<int, CharacterOperationRecord>? _characterOperationRecordMap;

	private readonly Dictionary<long, double?> OperationBeginTimeMap = new Dictionary<long, double?>();

	private readonly Dictionary<int, double> TagOperationBeginTimeMap = new Dictionary<int, double>();

	private readonly Dictionary<ECharMoveState, double?> MoveOperationBeginTimeMap = new Dictionary<ECharMoveState, double?>();

	private static bool OpenOperationRecordInternal;

	private readonly List<ITagTask> ListenOperationTasks = new List<ITagTask>();

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<ECharMoveState, string> MoveStateToString;

	[StaticVariableRuleIgnore]
	private static readonly string[] SkillGenreName;

	private static Dictionary<int, string>? _monsterStageInfo;

	private static Dictionary<int, string>? _roleStageInfo;

	private static List<int>? _inAreaEntityId;

	private static readonly string OperationRecordTitle;

	private static bool IsCombatStarted;

	private static Dictionary<ECombatDataType, bool>? _mapCombatDataType;

	private static List<int>? _arrayAttackerEntityId;

	private static List<int>? _arrayTargetEntityId;

	private static int CurrentAttackerId;

	private static int CurrentTargetId;

	private static bool ItemsResetInternal;

	private static List<CombatDataBase>? _listCombatData;

	private static List<CombatDataBase>? _listCombatDataAll;

	private static List<int> AllStatisticsEnableEntityId => _allStatisticsEnableEntityId;

	private static Dictionary<int, Dictionary<EDamageType, DamageStatisticsData>> DamageStaticsBySkillTypeMap => _damageStaticsBySkillTypeMap;

	private static Dictionary<int, Dictionary<EAttackType, DamageStatisticsData>> DamageStaticsByAttackTypeMap => _damageStaticsByAttackTypeMap;

	private static Dictionary<int, Dictionary<EDamageType, DamageStatisticsData>> HealStaticsBySkillTypeMap => _healStaticsBySkillTypeMap;

	private static Dictionary<int, Dictionary<EAttackType, DamageStatisticsData>> HealStaticsByAttackTypeMap => _healStaticsByAttackTypeMap;

	private static Dictionary<int, CharacterOperationRecord> CharacterOperationRecordMap => _characterOperationRecordMap;

	public static bool OpenOperationRecord => OpenOperationRecordInternal;

	private static Dictionary<int, string> MonsterStageInfo => _monsterStageInfo;

	private static Dictionary<int, string> RoleStageInfo => _roleStageInfo;

	private static List<int> InAreaEntityId => _inAreaEntityId;

	private static Dictionary<ECombatDataType, bool> MapCombatDataType => _mapCombatDataType;

	private static List<int> ArrayAttackerEntityId => _arrayAttackerEntityId;

	private static List<int> ArrayTargetEntityId => _arrayTargetEntityId;

	public static bool ItemReset => ItemsResetInternal;

	private static List<CombatDataBase> ListCombatData => _listCombatData;

	private static List<CombatDataBase> ListCombatDataAll => _listCombatDataAll;

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	static CharacterStatisticsComponent()
	{
		skillTypeToString = new string[7] { "常态攻击", "共鸣技能", "共鸣解放", "固有技能", "连携技能", "异能力", "声骸技能" };
		attackTypeToString = new string[7] { "普攻伤害", "蓄力攻击伤害", "大招伤害", "QTE伤害", "普通技能伤害", "战斗幻象技能伤害", "探索幻象技能伤害" };
		TargetTitleFormat = ",目标{0}类型,目标{1}名称,目标{2}配置ID,目标{3}单位Id,目标{4}伤害";
		TargetMaxCountSkillType = 0;
		TargetMaxCountAttackType = 0;
		HalfLengthRecordSquared = 0.0;
		OpenOperationRecordInternal = false;
		MoveStateToString = new Dictionary<ECharMoveState, string>
		{
			[ECharMoveState.Walk] = "走",
			[ECharMoveState.Run] = "跑",
			[ECharMoveState.Sprint] = "冲刺",
			[ECharMoveState.Dodge] = "闪避"
		};
		SkillGenreName = new string[13]
		{
			"普攻0", "蓄力1", "E技能2", "大招3", "QTE4", "极限闪避反击5", "地面闪避6", "极限闪避7", "被动技能8", "战斗幻象技9",
			"探索幻象技10", "空中闪避11", "无类别"
		};
		OperationRecordTitle = "角色ID,角色名称,配置ID,技能/阶段,时间,次数\n";
		IsCombatStarted = false;
		CurrentAttackerId = 0;
		CurrentTargetId = 0;
		ItemsResetInternal = false;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	protected override bool OnInit()
	{
		EventSystem.Instance.AddWithTarget<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(((EntityComponent)this).Entity, EEventName.CharBeDamage, OnCharDamageAll);
		EventSystem.Instance.AddWithTarget<int, int, bool>(((EntityComponent)this).Entity, EEventName.CharUseSkill, OnBeginSkillCombat);
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.CharOnRevive, OnCharReviveAll);
		return true;
	}

	protected override bool OnStart()
	{
		InitStageBeginTime();
		return true;
	}

	protected override void OnActivate()
	{
		if (OpenOperationRecord)
		{
			StatisticsEnable = IsInRecordArea(((EntityComponent)this).Entity);
		}
		OnActivateOperationRecord();
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(((EntityComponent)this).Entity, EEventName.CharBeDamage, OnCharDamageAll);
		EventSystem.Instance.RemoveWithTarget<int, int, bool>(((EntityComponent)this).Entity, EEventName.CharUseSkill, OnBeginSkillCombat);
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.CharOnRevive, OnCharReviveAll);
		if (OpenOperationRecordInternal)
		{
			RemoveListenOperation();
		}
		return true;
	}

	private void OnCharDamageAll(Entity attacker, Entity victim, RequirementPayload requirements, DamageResult damageResult, FVectorDouble damagePosition)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		int num = (int)damageResult.Damage;
		Damage damageData = damageResult.DamageData;
		switch ((ECalculationType)damageData.CalculateType)
		{
		case ECalculationType.Heal:
			if (StatisticsEnable)
			{
				OnCharHealStatistic(-num, attacker, victim, damageResult);
			}
			OnCharHealCombat(-num, attacker, victim, damageResult, requirements);
			break;
		case ECalculationType.Hurt:
			if (StatisticsEnable)
			{
				OnCharDamageStatistic(num, (int)damageResult.Element, damagePosition, attacker, victim, requirements.IsCritical == true, damageData.DamageTextType, requirements.IsImmune == true, damageData.Id, requirements.BulletId, requirements.BuffId);
			}
			OnCharDamageCombat(num, (int)damageResult.Element, damagePosition, attacker, victim, requirements.IsCritical == true, damageData.DamageTextType, requirements.IsImmune == true, damageData.Id, requirements.BulletId, requirements.BuffId, requirements.IsTargetKilled, requirements);
			break;
		}
	}

	public void OnBuffAdded(ActiveBuffInternal buff)
	{
		OnBuffAddedCombat(buff);
	}

	public void OnBuffRemoved(ActiveBuffInternal buff)
	{
		OnBuffRemovedCombat(buff);
	}

	private void OnCharReviveAll()
	{
		OnCharReviveCombat();
	}

	public bool GetStatisticsEnable()
	{
		return StatisticsEnable;
	}

	public static void SetStatisticsEnable(bool enable)
	{
		if (enable)
		{
			foreach (EntityHandle allEntity in CreatureModel.Instance.GetAllEntities())
			{
				if (IsInRecordArea((Entity)(object)allEntity.Entity))
				{
					CharacterStatisticsComponent component = ((Entity)allEntity.Entity).GetComponent<CharacterStatisticsComponent>();
					if (component != null && ((EntityComponent)component).Valid)
					{
						component.StatisticsEnable = true;
						AllStatisticsEnableEntityId.Add(allEntity.Id);
					}
				}
			}
			return;
		}
		foreach (int item in AllStatisticsEnableEntityId)
		{
			Entity val = EntitySystem.Instance.Get(item);
			if (val != null && ((ObjectBase)val).Valid)
			{
				val.GetComponent<CharacterStatisticsComponent>().StatisticsEnable = false;
			}
		}
		AllStatisticsEnableEntityId.Clear();
	}

	public static void CleanupRecordData()
	{
		DamageStaticsByAttackTypeMap.Clear();
		HealStaticsByAttackTypeMap.Clear();
		DamageStaticsBySkillTypeMap.Clear();
		HealStaticsBySkillTypeMap.Clear();
	}

	private void OnCharHealStatistic(int healMagnitude, Entity healer, Entity target, DamageResult parameters)
	{
		int damage = (int)parameters.Damage;
		long id = parameters.DamageData.Id;
		ProcessRecordBySkillType(damage, healer, target, id, isHeal: true);
		ProcessRecordByAttackType(damage, healer, target, id, isHeal: true);
	}

	private void OnCharDamageStatistic(int damage, int elementId, FVectorDouble damagePosition, Entity attacker, Entity victim, bool bCritical, int damageTextType, bool bImmune, long damageId, long? bulletId = null, long? buffId = null)
	{
		ProcessRecordBySkillType(damage, attacker, victim, damageId, isHeal: false, bulletId, buffId);
		ProcessRecordByAttackType(damage, attacker, victim, damageId, isHeal: false);
	}

	public static void ProcessRecordBySkillType(int damage, Entity attacker, Entity victim, long damageId, bool isHeal, long? bulletId = null, long? buffId = null)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		CreatureDataComponent component = attacker.GetComponent<CreatureDataComponent>();
		if ((int)component.GetEntityType() != 0)
		{
			return;
		}
		int num = (((EntityComponent)component).Valid ? component.GetRoleId() : 0);
		int baseRoleId = RoleConfig.Instance.GetBaseRoleId(num);
		if (baseRoleId == 0)
		{
			Log.Instance.Error((ELogModule)86, (ELogAuthor)21, "获取不到roleData", new ReadOnlySpan<(string, object)>(("roleId", (object)num)));
			return;
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(baseRoleId);
		if (!roleConfig.HasValue)
		{
			return;
		}
		RoleConfig instance = RoleConfig.Instance;
		RoleInfo value = roleConfig.Value;
		string roleName = instance.GetRoleName(value.Name);
		RoleSkillConfig instance2 = RoleSkillConfig.Instance;
		value = roleConfig.Value;
		IReadOnlyList<Skill> skillList = instance2.GetSkillList(value.SkillId);
		int num2 = 0;
		if (skillList != null)
		{
			foreach (Skill item in skillList)
			{
				Skill current = item;
				if (TryGetSkillContainsDamage(current, damageId))
				{
					num2 = current.SkillType;
					break;
				}
			}
		}
		Dictionary<int, Dictionary<EDamageType, DamageStatisticsData>> dictionary = (isHeal ? HealStaticsBySkillTypeMap : DamageStaticsBySkillTypeMap);
		if (!dictionary.TryGetValue(baseRoleId, out var value2))
		{
			value2 = (dictionary[baseRoleId] = new Dictionary<EDamageType, DamageStatisticsData>());
		}
		if (num2 > 0)
		{
			EDamageType key = (EDamageType)(num2 - 1);
			if (!value2.TryGetValue(key, out var value3))
			{
				string damageType = skillTypeToString[num2 - 1];
				value3 = (value2[key] = new DamageStatisticsData(baseRoleId, roleName, damageType, isHeal));
			}
			value3.AddDamageValue(((ObjectBase)victim).Id, damage);
			if (value3.GetTargetCount() > TargetMaxCountSkillType)
			{
				TargetMaxCountSkillType = value3.GetTargetCount();
			}
			return;
		}
		Nullable damageConfigById = DamageModel.Instance.GetDamageConfigById(damageId);
		int num3;
		if (!damageConfigById.HasValue)
		{
			num3 = -1;
		}
		else
		{
			Damage valueOrDefault = damageConfigById.GetValueOrDefault();
			num3 = valueOrDefault.Type;
		}
		if (num3 == 5)
		{
			if (!value2.TryGetValue(EDamageType.Vision, out var value4))
			{
				value4 = (value2[EDamageType.Vision] = new DamageStatisticsData(baseRoleId, roleName, skillTypeToString[6], isHeal));
			}
			value4.AddDamageValue(((ObjectBase)victim).Id, damage);
			if (value4.GetTargetCount() > TargetMaxCountSkillType)
			{
				TargetMaxCountSkillType = value4.GetTargetCount();
			}
		}
	}

	private static void ProcessRecordByAttackType(int damage, Entity attacker, Entity victim, long damageId, bool isHeal)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		CreatureDataComponent component = attacker.GetComponent<CreatureDataComponent>();
		if (!component.IsRole())
		{
			return;
		}
		Nullable damageConfigById = DamageModel.Instance.GetDamageConfigById(damageId);
		if (!damageConfigById.HasValue)
		{
			return;
		}
		int num = (((EntityComponent)component).Valid ? component.GetRoleId() : 0);
		int baseRoleId = RoleConfig.Instance.GetBaseRoleId(num);
		if (baseRoleId == 0)
		{
			Log.Instance.Error((ELogModule)86, (ELogAuthor)21, "获取不到roleData", new ReadOnlySpan<(string, object)>(("roleId", (object)num)));
			return;
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(baseRoleId);
		if (roleConfig.HasValue)
		{
			RoleConfig instance = RoleConfig.Instance;
			RoleInfo value = roleConfig.Value;
			string roleName = instance.GetRoleName(value.Name);
			Dictionary<int, Dictionary<EAttackType, DamageStatisticsData>> dictionary = (isHeal ? HealStaticsByAttackTypeMap : DamageStaticsByAttackTypeMap);
			if (!dictionary.TryGetValue(baseRoleId, out var value2))
			{
				value2 = (dictionary[baseRoleId] = new Dictionary<EAttackType, DamageStatisticsData>());
			}
			Damage value3 = damageConfigById.Value;
			EAttackType type = (EAttackType)value3.Type;
			if (!value2.TryGetValue(type, out var value4))
			{
				value4 = (value2[type] = new DamageStatisticsData(baseRoleId, roleName, attackTypeToString[(int)type], isHeal));
			}
			value4.AddDamageValue(((ObjectBase)victim).Id, damage);
			if (TargetMaxCountAttackType < value4.GetTargetCount())
			{
				TargetMaxCountAttackType = value4.GetTargetCount();
			}
		}
	}

	private static bool TryGetSkillContainsDamage(Skill skill, long damageId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return SkillContainsDamageInternal(skill, damageId);
	}

	private static bool SkillContainsDamageInternal(Skill skill, long damageId)
	{
		try
		{
			Span<long> damageListBytes = skill.GetDamageListBytes();
			for (int i = 0; i < damageListBytes.Length; i++)
			{
				long num = damageListBytes[i];
				if (num == damageId || num == (int)damageId)
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	public static string ExportStatisticsBySkillType()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("角色Id,名称,治疗/伤害,技能");
		for (int i = 0; i < TargetMaxCountSkillType; i++)
		{
			string text = (i + 1).ToString();
			stringBuilder.Append(StringUtils.Format(TargetTitleFormat, new string[5] { text, text, text, text, text }));
		}
		stringBuilder.Append('\n');
		foreach (Dictionary<EDamageType, DamageStatisticsData> value in DamageStaticsBySkillTypeMap.Values)
		{
			foreach (DamageStatisticsData value2 in value.Values)
			{
				stringBuilder.Append(value2.ToString());
			}
		}
		foreach (Dictionary<EDamageType, DamageStatisticsData> value3 in HealStaticsBySkillTypeMap.Values)
		{
			foreach (DamageStatisticsData value4 in value3.Values)
			{
				stringBuilder.Append(value4.ToString());
			}
		}
		return stringBuilder.ToString();
	}

	public static string ExportStatisticsByAttackType()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("角色Id,名称,治疗/伤害,伤害类型");
		for (int i = 0; i < TargetMaxCountAttackType; i++)
		{
			string text = (i + 1).ToString();
			stringBuilder.Append(StringUtils.Format(TargetTitleFormat, new string[5] { text, text, text, text, text }));
		}
		stringBuilder.Append('\n');
		foreach (Dictionary<EAttackType, DamageStatisticsData> value in DamageStaticsByAttackTypeMap.Values)
		{
			foreach (DamageStatisticsData value2 in value.Values)
			{
				stringBuilder.Append(value2.ToString());
			}
		}
		foreach (Dictionary<EAttackType, DamageStatisticsData> value3 in HealStaticsByAttackTypeMap.Values)
		{
			foreach (DamageStatisticsData value4 in value3.Values)
			{
				stringBuilder.Append(value4.ToString());
			}
		}
		return stringBuilder.ToString();
	}

	private void OnActivateOperationRecord()
	{
		if (OpenOperationRecordInternal && !CharacterOperationRecordMap.ContainsKey(((ObjectBase)((EntityComponent)this).Entity).Id) && IsInRecordArea(((EntityComponent)this).Entity))
		{
			ListenOperation();
		}
	}

	private void ListenOperation()
	{
		OperationBeginTimeMap.Clear();
		MoveOperationBeginTimeMap.Clear();
		TagOperationBeginTimeMap.Clear();
		if (((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().IsRole())
		{
			InAreaEntityId.Add(((ObjectBase)((EntityComponent)this).Entity).Id);
			EventSystem.Instance.AddWithTarget<int, int, bool>(((EntityComponent)this).Entity, EEventName.CharUseSkill, OperationRecordBeginSkill);
			EventSystem.Instance.AddWithTarget<int, int>(((EntityComponent)this).Entity, EEventName.OnSkillEnd, OperationRecordEndSkill);
			EventSystem.Instance.AddWithTarget<ECharMoveState, ECharMoveState>(((EntityComponent)this).Entity, EEventName.CharOnUnifiedMoveStateChanged, OnMoveStateChange);
			CharacterUnifiedStateComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>();
			if (component != null && ((EntityComponent)component).Valid)
			{
				OnMoveStateStart(component.MoveState);
			}
			BaseTagComponent baseTagComponent = ((EntityComponent)this).Entity.CheckGetComponent<BaseTagComponent>();
			if (baseTagComponent != null && ((EntityComponent)baseTagComponent).Valid)
			{
				ITagTask tagTask = baseTagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["功能.功能制作.被击硬直时间"], OnTagChanged);
				if (tagTask != null)
				{
					ListenOperationTasks.Add(tagTask);
				}
			}
			{
				foreach (int key in RoleStageInfo.Keys)
				{
					if (baseTagComponent.HasTag(key))
					{
						TagOperationBeginTimeMap[key] = Time.Instance.NowSeconds;
					}
				}
				return;
			}
		}
		BaseTagComponent baseTagComponent2 = ((EntityComponent)this).Entity.CheckGetComponent<BaseTagComponent>();
		if (baseTagComponent2 == null || !((EntityComponent)baseTagComponent2).Valid)
		{
			return;
		}
		InAreaEntityId.Add(((ObjectBase)((EntityComponent)this).Entity).Id);
		AddListenTagTask(baseTagComponent2, GameplayTagDefine.EGameplayTagId["Damage.Vulnerable"]);
		AddListenTagTask(baseTagComponent2, GameplayTagDefine.EGameplayTagId["功能.功能制作.白条生效"]);
		AddListenTagTask(baseTagComponent2, GameplayTagDefine.EGameplayTagId["功能.功能制作.狂暴生效"]);
		AddListenTagTask(baseTagComponent2, GameplayTagDefine.EGameplayTagId["怪物.common.状态标识.瘫痪中"]);
		foreach (int key2 in MonsterStageInfo.Keys)
		{
			if (baseTagComponent2.HasTag(key2))
			{
				TagOperationBeginTimeMap[key2] = Time.Instance.NowSeconds;
			}
		}
	}

	private void AddListenTagTask(BaseTagComponent tagComp, int tagId)
	{
		ITagTask tagTask = tagComp.ListenForTagAddOrRemove(tagId, OnTagChanged);
		if (tagTask != null)
		{
			ListenOperationTasks.Add(tagTask);
		}
	}

	private void RemoveListenOperation()
	{
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		if (component != null && component.IsRole())
		{
			EventSystem.Instance.RemoveWithTarget<int, int, bool>(((EntityComponent)this).Entity, EEventName.CharUseSkill, OperationRecordBeginSkill);
			EventSystem.Instance.RemoveWithTarget<int, int>(((EntityComponent)this).Entity, EEventName.OnSkillEnd, OperationRecordEndSkill);
			EventSystem.Instance.RemoveWithTarget<ECharMoveState, ECharMoveState>(((EntityComponent)this).Entity, EEventName.CharOnUnifiedMoveStateChanged, OnMoveStateChange);
		}
		foreach (ITagTask listenOperationTask in ListenOperationTasks)
		{
			listenOperationTask.EndTask();
		}
		ListenOperationTasks.Clear();
	}

	private void OnMoveStateChange(ECharMoveState oldMoveState, ECharMoveState newMoveState)
	{
		if (OpenOperationRecordInternal && ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().IsRole())
		{
			OnMoveStateEnd(oldMoveState);
			OnMoveStateStart(newMoveState);
		}
	}

	private void OnMoveStateStart(ECharMoveState state)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (MoveStateToString.ContainsKey(state))
		{
			if (MoveOperationBeginTimeMap.TryGetValue(state, out var value) && value.HasValue)
			{
				Nullable roleConfig = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().GetRoleConfig();
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				ref(string, object) reference = ref buffer[0];
				RoleConfig instance2 = RoleConfig.Instance;
				RoleInfo value2 = roleConfig.Value;
				reference = ("RoleName", instance2.GetRoleName(value2.Name));
				buffer[1] = ("State", state);
				instance.Error((ELogModule)29, (ELogAuthor)21, "记录移动开始时间时有未执行OnMoveStateEnd", (ReadOnlySpan<(string, object)>)buffer);
			}
			MoveOperationBeginTimeMap[state] = Time.Instance.NowSeconds;
		}
	}

	private void OnMoveStateEnd(ECharMoveState state)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (MoveStateToString.ContainsKey(state))
		{
			int id = ((ObjectBase)((EntityComponent)this).Entity).Id;
			if (!CharacterOperationRecordMap.TryGetValue(id, out CharacterOperationRecord value))
			{
				Nullable roleConfig = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().GetRoleConfig();
				RoleConfig instance = RoleConfig.Instance;
				RoleInfo value2 = roleConfig.Value;
				string roleName = instance.GetRoleName(value2.Name);
				value2 = roleConfig.Value;
				value = new CharacterOperationRecord(roleName, id, value2.Id);
				CharacterOperationRecordMap[id] = value;
			}
			if (!value.MoveOperationMap.TryGetValue(state, out SkillOperationRecord value3))
			{
				value3 = new SkillOperationRecord(MoveStateToString[state]);
				value.MoveOperationMap[state] = value3;
			}
			if (!MoveOperationBeginTimeMap.TryGetValue(state, out var value4) || !value4.HasValue)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("Name", value.Name);
				buffer[1] = ("Id", value.EntityId);
				buffer[2] = ("Map", MoveOperationBeginTimeMap);
				instance2.Error((ELogModule)86, (ELogAuthor)21, "计算出现异常 OnMoveStateEnd", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				value3.AddOptCountAndTime((int)(Time.Instance.NowSeconds - value4.Value));
			}
			MoveOperationBeginTimeMap[state] = null;
		}
	}

	private void OperationRecordBeginSkill(int entityId, int skillId, bool isAutonomousProxy)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (OpenOperationRecordInternal && ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().IsRole())
		{
			if (OperationBeginTimeMap.TryGetValue(skillId, out var value) && value.HasValue)
			{
				Nullable roleConfig = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().GetRoleConfig();
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				ref(string, object) reference = ref buffer[0];
				RoleConfig instance2 = RoleConfig.Instance;
				RoleInfo value2 = roleConfig.Value;
				reference = ("RoleName", instance2.GetRoleName(value2.Name));
				buffer[1] = ("SkillId", skillId);
				instance.Error((ELogModule)29, (ELogAuthor)21, "记录技能开始使用时间时有技能未执行EndSkill", (ReadOnlySpan<(string, object)>)buffer);
			}
			OperationBeginTimeMap[skillId] = Time.Instance.NowSeconds;
		}
	}

	private void OperationRecordEndSkill(int entityId, int skillId)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (!OpenOperationRecordInternal || !((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().IsRole())
		{
			return;
		}
		if (!CharacterOperationRecordMap.TryGetValue(entityId, out CharacterOperationRecord value))
		{
			Nullable roleConfig = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().GetRoleConfig();
			RoleConfig instance = RoleConfig.Instance;
			RoleInfo value2 = roleConfig.Value;
			string roleName = instance.GetRoleName(value2.Name);
			value2 = roleConfig.Value;
			value = new CharacterOperationRecord(roleName, entityId, value2.Id);
			CharacterOperationRecordMap[entityId] = value;
		}
		if (!OperationBeginTimeMap.TryGetValue(skillId, out var value3) || !value3.HasValue)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Name", value.Name);
			buffer[1] = ("Id", value.EntityId);
			buffer[2] = ("Map", OperationBeginTimeMap);
			instance2.Error((ELogModule)86, (ELogAuthor)21, "计算出现异常 EndSkill", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			IReadOnlyList<ESkillGenre> skillGenres = ((EntityComponent)this).Entity.GetComponent<BaseSkillComponent>().GetSkillGenres(skillId);
			int time = (int)(Time.Instance.NowSeconds - value3.Value);
			for (int i = 0; i < skillGenres.Count; i++)
			{
				int num = (int)skillGenres[i];
				if (!value.SkillOperationMap.TryGetValue(num, out SkillOperationRecord value4))
				{
					value4 = new SkillOperationRecord((num >= 0 && num < SkillGenreName.Length) ? SkillGenreName[num] : SkillGenreName[SkillGenreName.Length - 1]);
					value.SkillOperationMap[num] = value4;
				}
				value4.AddOptCountAndTime(time);
			}
		}
		OperationBeginTimeMap[skillId] = null;
	}

	public static Dictionary<int, string>? StageInfo(EEntityType entityType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if ((int)entityType == 2)
		{
			return MonsterStageInfo;
		}
		if ((int)entityType == 0)
		{
			return RoleStageInfo;
		}
		return null;
	}

	private void InitStageBeginTime()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (!OpenOperationRecordInternal)
		{
			return;
		}
		BaseTagComponent component = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		if (component == null)
		{
			return;
		}
		Dictionary<int, string> dictionary = StageInfo(((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().GetEntityType());
		if (dictionary == null)
		{
			return;
		}
		foreach (int key in dictionary.Keys)
		{
			if (component.HasTag(key))
			{
				OnTagChanged(key, exists: true);
			}
		}
	}

	private void OnTagChanged(int tagId, bool exists)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Invalid comparison between Unknown and I4
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		if (!OpenOperationRecordInternal)
		{
			return;
		}
		if (exists)
		{
			TagOperationBeginTimeMap[tagId] = Time.Instance.NowSeconds;
			return;
		}
		TagOperationBeginTimeMap.TryGetValue(tagId, out var value);
		double num = Time.Instance.NowSeconds - value;
		int id = ((ObjectBase)((EntityComponent)this).Entity).Id;
		if (!CharacterOperationRecordMap.TryGetValue(id, out CharacterOperationRecord value2))
		{
			CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
			EEntityType entityType = component.GetEntityType();
			if ((int)entityType == 2)
			{
				value2 = new CharacterOperationRecord(PublicUtil.Instance.GetConfigTextByKey(component.GetEntityTidName() ?? ""), id, component.GetPbDataId());
			}
			else
			{
				if ((int)entityType != 0)
				{
					return;
				}
				Nullable roleConfig = component.GetRoleConfig();
				RoleConfig instance = RoleConfig.Instance;
				RoleInfo value3 = roleConfig.Value;
				string roleName = instance.GetRoleName(value3.Name);
				value3 = roleConfig.Value;
				value2 = new CharacterOperationRecord(roleName, id, value3.Id);
			}
			CharacterOperationRecordMap[id] = value2;
		}
		Dictionary<int, string> dictionary = StageInfo(((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().GetEntityType());
		if (dictionary != null)
		{
			if (!value2.TagOperationMap.TryGetValue(tagId, out SkillOperationRecord value4))
			{
				value4 = new SkillOperationRecord(dictionary[tagId]);
				value2.TagOperationMap[tagId] = value4;
			}
			if (double.IsNaN(num))
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("Id", ((ObjectBase)((EntityComponent)this).Entity).Id);
				buffer[1] = ("beginTime", value);
				buffer[2] = ("Map", TagOperationBeginTimeMap);
				buffer[3] = ("TagId", tagId);
				instance2.Error((ELogModule)86, (ELogAuthor)21, "计算出现异常 OnTagChanged", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				value4.AddOptCountAndTime((int)num);
			}
		}
	}

	public static void OperationRecord(bool open)
	{
		OpenOperationRecordInternal = open;
		if (!open)
		{
			foreach (int item in InAreaEntityId)
			{
				Entity val = EntitySystem.Instance.Get(item);
				if (val != null && ((ObjectBase)val).Valid)
				{
					CharacterStatisticsComponent component = val.GetComponent<CharacterStatisticsComponent>();
					if (component != null)
					{
						component.StatisticsEnable = false;
						component.RemoveListenOperation();
					}
				}
			}
			InAreaEntityId.Clear();
			return;
		}
		foreach (EntityHandle allEntity in CreatureModel.Instance.GetAllEntities())
		{
			CharacterStatisticsComponent component2 = ((Entity)allEntity.Entity).GetComponent<CharacterStatisticsComponent>();
			if (component2 != null)
			{
				CharacterAbilityComponent component3 = ((Entity)allEntity.Entity).GetComponent<CharacterAbilityComponent>();
				if (component3 != null && ((EntityComponent)component3).Valid && IsInRecordArea((Entity)(object)allEntity.Entity))
				{
					component2.StatisticsEnable = true;
					component2.ListenOperation();
				}
			}
		}
	}

	public static bool IsInRecordArea(Entity entity)
	{
		if (entity == null || !((ObjectBase)entity).Valid)
		{
			return false;
		}
		CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
		if (component.IsRole())
		{
			return true;
		}
		if (component.IsMonster())
		{
			BaseActorComponent component2 = entity.GetComponent<BaseActorComponent>();
			if (component2 == null)
			{
				return false;
			}
			if (Vector.DistSquaredXY(component2.ActorLocationProxy, CameraModel.Instance.MainModel.CameraLocation) < HalfLengthRecordSquared)
			{
				return true;
			}
		}
		return false;
	}

	public static string? ExportRecord()
	{
		if (CharacterOperationRecordMap.Count == 0)
		{
			return null;
		}
		if (OpenOperationRecordInternal)
		{
			OperationRecord(open: false);
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(OperationRecordTitle);
		foreach (CharacterOperationRecord value in CharacterOperationRecordMap.Values)
		{
			stringBuilder.Append(value.ToString());
		}
		return stringBuilder.ToString();
	}

	public static int OperationRecordCount()
	{
		int num = 0;
		foreach (CharacterOperationRecord value in CharacterOperationRecordMap.Values)
		{
			num += value.SkillOperationMap.Count;
			num += value.MoveOperationMap.Count;
			num += value.TagOperationMap.Count;
		}
		return num;
	}

	public static void CleanupOperationRecord()
	{
		CharacterOperationRecordMap.Clear();
	}

	public static void SetCombatStarted(bool isCombatStarted, IList<ECombatDataType> combatTypeOpen, int attackerIndex, int targetIndex)
	{
		IsCombatStarted = isCombatStarted;
		if (isCombatStarted)
		{
			SetTypeOpen(combatTypeOpen);
			SetCurrentAttacker(attackerIndex);
			SetCurrentTarget(targetIndex);
		}
	}

	public static TArray<string> GetAttackerCombatEntities()
	{
		ArrayAttackerEntityId.Clear();
		TArray<string> val = new TArray<string>();
		val.Add("无");
		ArrayAttackerEntityId.Add(0);
		foreach (EntityHandle allEntity in CreatureModel.Instance.GetAllEntities())
		{
			string entityName = GetEntityName(allEntity);
			if (!string.IsNullOrEmpty(entityName))
			{
				val.Add(entityName);
				ArrayAttackerEntityId.Add(allEntity.Id);
			}
		}
		return val;
	}

	public static TArray<string> GetTargetCombatEntities()
	{
		ArrayTargetEntityId.Clear();
		TArray<string> val = new TArray<string>();
		val.Add("无");
		ArrayTargetEntityId.Add(0);
		foreach (EntityHandle allEntity in CreatureModel.Instance.GetAllEntities())
		{
			string entityName = GetEntityName(allEntity);
			if (!string.IsNullOrEmpty(entityName))
			{
				val.Add(entityName);
				ArrayTargetEntityId.Add(allEntity.Id);
			}
		}
		return val;
	}

	public static string? GetEntityName(EntityHandle handle)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (handle == null)
		{
			return null;
		}
		CreatureDataComponent component = ((Entity)handle.Entity).GetComponent<CreatureDataComponent>();
		EEntityType entityType = component.GetEntityType();
		if ((int)entityType == 0)
		{
			int id = (((EntityComponent)component).Valid ? component.GetRoleId() : 0);
			int baseRoleId = RoleConfig.Instance.GetBaseRoleId(id);
			if (baseRoleId == 0)
			{
				return null;
			}
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(baseRoleId);
			if (!roleConfig.HasValue)
			{
				return null;
			}
			RoleConfig instance = RoleConfig.Instance;
			RoleInfo value = roleConfig.Value;
			return instance.GetRoleName(value.Name);
		}
		if ((int)entityType == 2)
		{
			return PublicUtil.Instance.GetConfigTextByKey(component.GetEntityTidName() ?? "");
		}
		return null;
	}

	public static void SetTypeOpen(IList<ECombatDataType> combatTypeOpen)
	{
		if (!ItemsResetInternal)
		{
			if (MapCombatDataType.Count != combatTypeOpen.Count)
			{
				ItemsResetInternal = true;
			}
			else
			{
				for (int i = 0; i < combatTypeOpen.Count; i++)
				{
					if (!MapCombatDataType.TryGetValue(combatTypeOpen[i], out var value) || !value)
					{
						ItemsResetInternal = true;
						break;
					}
				}
			}
		}
		MapCombatDataType.Clear();
		for (int j = 0; j < combatTypeOpen.Count; j++)
		{
			MapCombatDataType[combatTypeOpen[j]] = true;
		}
	}

	public static void SetCurrentAttacker(int index)
	{
		int num = ((index >= 0 && index < ArrayAttackerEntityId.Count) ? ArrayAttackerEntityId[index] : 0);
		if (CurrentAttackerId != num)
		{
			ItemsResetInternal = true;
		}
		CurrentAttackerId = num;
	}

	public static void SetCurrentTarget(int index)
	{
		int num = ((index >= 0 && index < ArrayTargetEntityId.Count) ? ArrayTargetEntityId[index] : 0);
		if (CurrentTargetId != num)
		{
			ItemsResetInternal = true;
		}
		CurrentTargetId = num;
	}

	public static void OnItemsResetFinished()
	{
		ItemsResetInternal = false;
		ListCombatData.Clear();
		foreach (CombatDataBase item in ListCombatDataAll)
		{
			if (ListViewFilter(item))
			{
				ListCombatData.Add(item);
			}
		}
	}

	public static TArray<string> GetSubItemsListView(int startIndex, int length)
	{
		TArray<string> val = new TArray<string>();
		for (int i = 0; i < length; i++)
		{
			val.Add(ListCombatData[startIndex + i].ToString());
		}
		return val;
	}

	public static int GetItemListViewCount()
	{
		return ListCombatData.Count;
	}

	private void OnCharHealCombat(int healMagnitude, Entity healer, Entity target, DamageResult parameters, RequirementPayload requirements)
	{
		if (IsCombatStarted)
		{
			CombatDataHeal combatDataHeal = new CombatDataHeal(((ObjectBase)healer).Id, parameters.DamageData.Id, (int)parameters.Damage, requirements.SkillId.GetValueOrDefault(), ((ObjectBase)target).Id);
			combatDataHeal.ToString();
			ListCombatDataAll.Add(combatDataHeal);
			if (ListViewFilter(combatDataHeal))
			{
				ListCombatData.Add(combatDataHeal);
			}
		}
	}

	private void OnCharDamageCombat(int damage, int elementId, FVectorDouble damagePosition, Entity attacker, Entity victim, bool bCritical, int damageTextType, bool bImmune, long damageId, long? bulletId = null, long? buffId = null, bool? isTargetKilled = null, RequirementPayload? requirements = null)
	{
		if (!IsCombatStarted)
		{
			return;
		}
		CombatDataDamage combatDataDamage = new CombatDataDamage(((ObjectBase)attacker).Id, damageId, damage, (requirements?.SkillId).GetValueOrDefault(), ((ObjectBase)victim).Id);
		combatDataDamage.ToString();
		ListCombatDataAll.Add(combatDataDamage);
		if (ListViewFilter(combatDataDamage))
		{
			ListCombatData.Add(combatDataDamage);
		}
		if (isTargetKilled == true)
		{
			CombatDataKilled combatDataKilled = new CombatDataKilled(((ObjectBase)attacker).Id, ((ObjectBase)victim).Id);
			combatDataKilled.ToString();
			ListCombatDataAll.Add(combatDataKilled);
			if (ListViewFilter(combatDataKilled))
			{
				ListCombatData.Add(combatDataKilled);
			}
		}
	}

	private void OnBeginSkillCombat(int entityId, int skillId, bool isAutonomousProxy)
	{
		if (IsCombatStarted)
		{
			CombatDataSkill combatDataSkill = new CombatDataSkill(((ObjectBase)((EntityComponent)this).Entity).Id, skillId);
			combatDataSkill.ToString();
			ListCombatDataAll.Add(combatDataSkill);
			if (ListViewFilter(combatDataSkill))
			{
				ListCombatData.Add(combatDataSkill);
			}
		}
	}

	private void OnBuffAddedCombat(ActiveBuffInternal buff)
	{
		long? id = buff.Config.Id;
		if (IsCombatStarted && id.HasValue && id.Value > 0)
		{
			CombatDataBuffAdded combatDataBuffAdded = new CombatDataBuffAdded(((ObjectBase)buff.GetInstigator()).Id, id.Value, ((ObjectBase)buff.GetOwner()).Id);
			combatDataBuffAdded.ToString();
			ListCombatDataAll.Add(combatDataBuffAdded);
			if (ListViewFilter(combatDataBuffAdded))
			{
				ListCombatData.Add(combatDataBuffAdded);
			}
		}
	}

	private void OnBuffRemovedCombat(ActiveBuffInternal buff)
	{
		long? id = buff.Config.Id;
		if (IsCombatStarted && id.HasValue && id.Value > 0)
		{
			CombatDataBuffRemoved combatDataBuffRemoved = new CombatDataBuffRemoved(((ObjectBase)buff.GetInstigator()).Id, id.Value, ((ObjectBase)buff.GetOwner()).Id);
			combatDataBuffRemoved.ToString();
			ListCombatDataAll.Add(combatDataBuffRemoved);
			if (ListViewFilter(combatDataBuffRemoved))
			{
				ListCombatData.Add(combatDataBuffRemoved);
			}
		}
	}

	private void OnCharReviveCombat()
	{
		if (IsCombatStarted)
		{
			CombatDataRevive combatDataRevive = new CombatDataRevive(((ObjectBase)((EntityComponent)this).Entity).Id);
			combatDataRevive.ToString();
			ListCombatDataAll.Add(combatDataRevive);
			if (ListViewFilter(combatDataRevive))
			{
				ListCombatData.Add(combatDataRevive);
			}
		}
	}

	private static bool ListViewFilter(CombatDataBase data)
	{
		if (CurrentAttackerId > 0 && CurrentAttackerId != data.AttackerId)
		{
			return false;
		}
		if (CurrentTargetId > 0 && CurrentTargetId != data.TargetId)
		{
			return false;
		}
		if (!MapCombatDataType.ContainsKey(ECombatDataType.Damage) && data is CombatDataDamage)
		{
			return false;
		}
		if (!MapCombatDataType.ContainsKey(ECombatDataType.Heal) && data is CombatDataHeal)
		{
			return false;
		}
		if (!MapCombatDataType.ContainsKey(ECombatDataType.SkillUsed) && data is CombatDataSkill)
		{
			return false;
		}
		if (!MapCombatDataType.ContainsKey(ECombatDataType.State) && (data is CombatDataBuffRemoved || data is CombatDataBuffAdded))
		{
			return false;
		}
		if (!MapCombatDataType.ContainsKey(ECombatDataType.Kill) && data is CombatDataKilled)
		{
			return false;
		}
		if (!MapCombatDataType.ContainsKey(ECombatDataType.Revive) && data is CombatDataRevive)
		{
			return false;
		}
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
		_monsterStageInfo = new Dictionary<int, string>
		{
			[GameplayTagDefine.EGameplayTagId["功能.功能制作.白条生效"]] = "正常时间",
			[GameplayTagDefine.EGameplayTagId["功能.功能制作.狂暴生效"]] = "狂暴时间",
			[GameplayTagDefine.EGameplayTagId["怪物.common.状态标识.瘫痪中"]] = "瘫痪时间",
			[GameplayTagDefine.EGameplayTagId["Damage.Vulnerable"]] = "脆弱时间"
		};
		_roleStageInfo = new Dictionary<int, string> { [GameplayTagDefine.EGameplayTagId["功能.功能制作.被击硬直时间"]] = "受击硬直" };
		_allStatisticsEnableEntityId = new List<int>();
		_damageStaticsBySkillTypeMap = new Dictionary<int, Dictionary<EDamageType, DamageStatisticsData>>();
		_damageStaticsByAttackTypeMap = new Dictionary<int, Dictionary<EAttackType, DamageStatisticsData>>();
		_healStaticsBySkillTypeMap = new Dictionary<int, Dictionary<EDamageType, DamageStatisticsData>>();
		_healStaticsByAttackTypeMap = new Dictionary<int, Dictionary<EAttackType, DamageStatisticsData>>();
		TargetMaxCountSkillType = 0;
		TargetMaxCountAttackType = 0;
		HalfLengthRecordSquared = 25000000.0;
		_characterOperationRecordMap = new Dictionary<int, CharacterOperationRecord>();
		OpenOperationRecordInternal = false;
		_inAreaEntityId = new List<int>();
		_mapCombatDataType = new Dictionary<ECombatDataType, bool>();
		_arrayAttackerEntityId = new List<int>();
		_arrayTargetEntityId = new List<int>();
		CurrentAttackerId = 0;
		CurrentTargetId = 0;
		ItemsResetInternal = false;
		_listCombatData = new List<CombatDataBase>();
		_listCombatDataAll = new List<CombatDataBase>();
	}

	public static void ResetStaticDefaultValue()
	{
		_monsterStageInfo = null;
		_roleStageInfo = null;
		_allStatisticsEnableEntityId = null;
		_damageStaticsBySkillTypeMap = null;
		_damageStaticsByAttackTypeMap = null;
		_healStaticsBySkillTypeMap = null;
		_healStaticsByAttackTypeMap = null;
		TargetMaxCountSkillType = 0;
		TargetMaxCountAttackType = 0;
		HalfLengthRecordSquared = 25000000.0;
		_characterOperationRecordMap = null;
		OpenOperationRecordInternal = false;
		_inAreaEntityId = null;
		IsCombatStarted = false;
		_mapCombatDataType = null;
		_arrayAttackerEntityId = null;
		_arrayTargetEntityId = null;
		CurrentAttackerId = 0;
		CurrentTargetId = 0;
		ItemsResetInternal = false;
		_listCombatData = null;
		_listCombatDataAll = null;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterStatisticsComponent characterStatisticsComponent = (CharacterStatisticsComponent)(object)componentTemplate;
		StatisticsEnable = characterStatisticsComponent.StatisticsEnable;
		if (characterStatisticsComponent.OperationBeginTimeMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OperationBeginTimeMap), "OperationBeginTimeMap"))
		{
			return false;
		}
		if (characterStatisticsComponent.TagOperationBeginTimeMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagOperationBeginTimeMap), "TagOperationBeginTimeMap"))
		{
			return false;
		}
		if (characterStatisticsComponent.MoveOperationBeginTimeMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveOperationBeginTimeMap), "MoveOperationBeginTimeMap"))
		{
			return false;
		}
		if (characterStatisticsComponent.ListenOperationTasks != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ListenOperationTasks), "ListenOperationTasks"))
		{
			return false;
		}
		return true;
	}
}
