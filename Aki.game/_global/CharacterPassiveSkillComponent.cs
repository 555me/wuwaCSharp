using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Module.CombatMessage;
using CSharpScript.Utils;
using UnrealEngine;
using UnrealEngine.Extension;

public class CharacterPassiveSkillComponent : EntityComponent
{
	private const float DIVIDED_TEN_THOUSAND = 0.0001f;

	private const string OwnerType = "Owner";

	private const int ShareAllCdSkillEntityId = 0;

	[StaticVariableRuleIgnore]
	private static readonly long[] GlobalTriggerWhitelist = new long[1] { 1302101064L };

	private CharacterTriggerComponent triggerComp;

	private CharacterBuffComponent buffComp;

	private BaseSkillCdComponent? cdComp;

	private CharacterActorComponent actorComp;

	private readonly Dictionary<long, PassiveSkillData> SkillMap = new Dictionary<long, PassiveSkillData>();

	private ContextParam Context;

	private readonly HashSet<long> LockMap = new HashSet<long>();

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnInit()
	{
		triggerComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterTriggerComponent>();
		buffComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterBuffComponent>();
		cdComp = ((EntityComponent)this).Entity.GetComponent<BaseSkillCdComponent>();
		actorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		Context = new ContextParam
		{
			SkillId = 0L,
			Owner = ((EntityComponent)this).Entity,
			BuffComp = buffComp,
			PassiveSkillComp = this
		};
		return true;
	}

	protected override bool OnStart()
	{
		return true;
	}

	protected override void OnActivate()
	{
		Dictionary<string, EntityComponentPb> dictionary = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.ComponentDataMap;
		if (dictionary == null || (!dictionary.TryGetValue("PassiveSkillComponentPb", out var value) && !dictionary.TryGetValue("Proto_PassiveSkillComponentPb", out value)))
		{
			return;
		}
		PassiveSkillComponentPb passiveSkillComponentPb = value.PassiveSkillComponentPb;
		if (passiveSkillComponentPb == null)
		{
			return;
		}
		foreach (PassiveSkillItemPb passiveSkillItemPb in passiveSkillComponentPb.PassiveSkillItemPbList)
		{
			CombatCommon combatCommon = passiveSkillItemPb.CombatCommon;
			long combatMessageId = ((combatCommon != null) ? combatCommon.MessageId : 0);
			LearnPassiveSkill(passiveSkillItemPb.SkillId, new AddPassiveSkillParam
			{
				CombatMessageId = combatMessageId
			});
		}
	}

	protected override bool OnClear()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		PoolArray<long> val = PoolArrayExtensions.ToPoolArray<long>((IEnumerable<long>)SkillMap.Keys);
		try
		{
			for (int i = 0; i < val.Count; i++)
			{
				ForgetPassiveSkill(val[i]);
			}
			return true;
		}
		finally
		{
			((IDisposable)val/*cast due to constrained. prefix*/).Dispose();
		}
	}

	protected override void OnTick(float delta)
	{
		LockMap.Clear();
	}

	public PassiveSkillData[] GetAllPassiveSkills()
	{
		PassiveSkillData[] array = new PassiveSkillData[SkillMap.Count];
		SkillMap.Values.CopyTo(array, 0);
		return array;
	}

	public bool HasSkill(long skillId)
	{
		return SkillMap.ContainsKey(skillId);
	}

	public PassiveSkillData? GetSKill(long skillId)
	{
		return SkillMap.GetValueOrDefault(skillId);
	}

	private bool IsPassiveSkillInCd(long skillId, int cdEntityId)
	{
		return cdComp?.IsPassiveSkillInCd(skillId, cdEntityId) ?? false;
	}

	private void StartPassiveCd(long skillId, int cdEntityId)
	{
		cdComp?.StartPassiveCd(skillId, cdEntityId);
	}

	private Nullable GetPassiveSkillConfig(long skillId)
	{
		return ConfigPassiveSkillById.GetConfig(skillId, true);
	}

	private Entity? GetEntityByKey(long skillId, string targetKey, Dictionary<string, TFormulaValue>? parameters, Dictionary<string, TFormulaValue>? extraParams)
	{
		object obj = ((EntityComponent)this).Entity;
		TFormulaValue? tFormulaValue = null;
		if (!string.IsNullOrEmpty(targetKey))
		{
			TFormulaValue value3;
			if (parameters != null && parameters.TryGetValue(targetKey, out var value))
			{
				tFormulaValue = value;
				obj = (value.TryGetEntity(out Entity value2) ? value2 : null);
			}
			else if (extraParams != null && extraParams.TryGetValue(targetKey, out value3))
			{
				tFormulaValue = value3;
				obj = (value3.TryGetEntity(out Entity value4) ? value4 : null);
			}
		}
		Entity val = (Entity)((obj is Entity) ? obj : null);
		if (val != null)
		{
			return val;
		}
		if (!tFormulaValue.HasValue)
		{
			goto IL_00a0;
		}
		switch (tFormulaValue.GetValueOrDefault().Type)
		{
		case EFormulaValueType.None:
		case EFormulaValueType.Entity:
			break;
		default:
			goto IL_00a0;
		}
		bool flag = true;
		goto IL_00a3;
		IL_00a0:
		flag = false;
		goto IL_00a3;
		IL_00a3:
		if (flag)
		{
			return null;
		}
		CombatLog instance = CombatLog.Instance;
		Entity entity = ((EntityComponent)this).Entity;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("targetKey", targetKey);
		buffer[1] = ("skillId", skillId);
		instance.Error(CombatLog.EDebugModule.PassiveSkill, entity, "被动技能Entity非法", buffer);
		return null;
	}

	private int GetCdEntityId(PassiveSkill config, Entity cdEntity)
	{
		if (!config.IsShareAllCdSkill || config.CDType != "Owner")
		{
			return ((ObjectBase)cdEntity).Id;
		}
		return 0;
	}

	private static bool IsWhitelistSkill(long skillId)
	{
		for (int i = 0; i < GlobalTriggerWhitelist.Length; i++)
		{
			if (GlobalTriggerWhitelist[i] == skillId)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckAddSkillHasAuthority(PassiveSkill config)
	{
		if (buffComp.HasBuffAuthority())
		{
			return true;
		}
		return config.ActionExecuteFlag == 2;
	}

	public bool CheckSkillHasAuthority(PassiveSkill config)
	{
		if (buffComp.HasBuffAuthority())
		{
			return true;
		}
		if (Convert.ToInt32(config.ActionExecuteFlag) == 2 && actorComp.IsAutonomousProxy)
		{
			return true;
		}
		return false;
	}

	public bool LearnPassiveSkill(long skillId, AddPassiveSkillParam param)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = GetPassiveSkillConfig(skillId);
		if (!config.HasValue)
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.PassiveSkill, ((EntityComponent)this).Entity, "被动技能配置不存在", ("skillId", (object)skillId));
			return false;
		}
		if (HasSkill(skillId) || !CheckAddSkillHasAuthority(config.Value))
		{
			return false;
		}
		PassiveSkill value = config.Value;
		if (Convert.ToInt32(value.ActionExecuteFlag) == 1)
		{
			if (param.NeedBroadcast == true)
			{
				SkillMessageController.Instance.PassiveSkillAddRequest(((EntityComponent)this).Entity, skillId, param.PreMessageId);
			}
			return true;
		}
		value = config.Value;
		if (!string.IsNullOrEmpty(value.TriggerType))
		{
			value = config.Value;
			if (Enum.TryParse<ETriggerEvent>(value.TriggerType, out var result))
			{
				if (result == ETriggerEvent.GlobalDamageTrigger && !IsWhitelistSkill(skillId))
				{
					CombatLog.Instance.Error(CombatLog.EDebugModule.PassiveSkill, ((EntityComponent)this).Entity, "禁止白名单之外的被动使用全局伤害监听", ("skillId", (object)skillId));
					return false;
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("owner", ((ObjectBase)((EntityComponent)this).Entity).Id);
				buffer[1] = ("skillId", skillId);
				instance.Info((ELogModule)35, (ELogAuthor)20, "角色添加被动技能", (ReadOnlySpan<(string, object)>)buffer);
				long instigatorId = param.InstigatorId;
				CharacterTriggerComponent characterTriggerComponent = triggerComp;
				TriggerConfigData triggerConfigData = new TriggerConfigData();
				value = config.Value;
				triggerConfigData.Type = value.TriggerType;
				value = config.Value;
				triggerConfigData.Preset = value.TriggerPreset();
				value = config.Value;
				triggerConfigData.Params = value.TriggerParams;
				value = config.Value;
				triggerConfigData.Formula = value.TriggerFormula;
				value = config.Value;
				triggerConfigData.ExecuteType = (EExecuteType)Convert.ToInt32(value.ExecuteType);
				int num = characterTriggerComponent.AddTrigger(triggerConfigData, (Dictionary<string, TFormulaValue>? parameters, Dictionary<string, TFormulaValue>? extraParams) =>
				{
					//IL_0012: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Unknown result type (might be due to invalid IL or missing references)
					//IL_003d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0042: Unknown result type (might be due to invalid IL or missing references)
					//IL_0062: Unknown result type (might be due to invalid IL or missing references)
					//IL_007a: Unknown result type (might be due to invalid IL or missing references)
					//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
					CharacterPassiveSkillComponent characterPassiveSkillComponent = this;
					long skillId2 = skillId;
					PassiveSkill value2 = config.Value;
					Entity entityByKey = characterPassiveSkillComponent.GetEntityByKey(skillId2, value2.InstigatorType, parameters, extraParams);
					if (entityByKey != null)
					{
						CharacterPassiveSkillComponent characterPassiveSkillComponent2 = this;
						long skillId3 = skillId;
						value2 = config.Value;
						Entity entityByKey2 = characterPassiveSkillComponent2.GetEntityByKey(skillId3, value2.CDType, parameters, extraParams);
						if (entityByKey2 != null)
						{
							int cdEntityId = GetCdEntityId(config.Value, entityByKey2);
							if (CheckSkillHasAuthority(config.Value) && !IsPassiveSkillInCd(skillId, cdEntityId))
							{
								ExecuteAction(skillId, config.Value, entityByKey, cdEntityId, extraParams);
							}
						}
					}
				}, () =>
				{
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					//IL_000b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0063: Unknown result type (might be due to invalid IL or missing references)
					//IL_002b: Unknown result type (might be due to invalid IL or missing references)
					PassiveSkill value2 = config.Value;
					if (value2.CDType == "Owner")
					{
						int cdEntityId = GetCdEntityId(config.Value, ((EntityComponent)this).Entity);
						if (IsPassiveSkillInCd(skillId, cdEntityId))
						{
							return false;
						}
					}
					return CheckSkillHasAuthority(config.Value);
				}, instigatorId);
				Dictionary<long, PassiveSkillData> skillMap = SkillMap;
				long key = skillId;
				PassiveSkillData passiveSkillData = new PassiveSkillData
				{
					SkillId = skillId,
					TriggerHandle = num,
					Actions = ParseActions(config.Value, skillId)
				};
				value = config.Value;
				passiveSkillData.TargetKey = value.InstigatorType;
				passiveSkillData.CombatMessageId = param.CombatMessageId;
				passiveSkillData.InstigatorId = instigatorId;
				skillMap[key] = passiveSkillData;
				OnPassiveSkillAdded(skillId, num, config.Value, param);
				return true;
			}
		}
		CombatLog.Instance.Error(CombatLog.EDebugModule.PassiveSkill, ((EntityComponent)this).Entity, "被动技能配置错误，缺少触发类型", ("skillId", (object)skillId));
		return false;
	}

	public void ForgetPassiveSkill(long skillId, bool needBroadcast = false)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable passiveSkillConfig = GetPassiveSkillConfig(skillId);
		if (passiveSkillConfig.HasValue)
		{
			PassiveSkill value = passiveSkillConfig.Value;
			if (Convert.ToInt32(value.ActionExecuteFlag) == 1)
			{
				SkillMessageController.Instance.PassiveSkillRemoveRequest(((EntityComponent)this).Entity, skillId);
				return;
			}
		}
		if (!SkillMap.TryGetValue(skillId, out PassiveSkillData value2))
		{
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("owner", ((ObjectBase)((EntityComponent)this).Entity).Id);
		buffer[1] = ("skillId", skillId);
		instance.Info((ELogModule)35, (ELogAuthor)20, "角色失去被动技能", (ReadOnlySpan<(string, object)>)buffer);
		triggerComp.RemoveTrigger(value2.TriggerHandle);
		foreach (SkillActionData action in value2.Actions)
		{
			if (action.Action == ESkillAction.Customize)
			{
				action.Formula?.Dispose();
			}
		}
		SkillMap.Remove(skillId);
		OnPassiveSkillRemoved(skillId, needBroadcast);
	}

	public void SetPassiveSkillActive(long skillId, bool active)
	{
		if (SkillMap.TryGetValue(skillId, out PassiveSkillData value) && value.TriggerHandle > 0)
		{
			triggerComp.SetTriggerActive(value.TriggerHandle, active);
		}
	}

	protected List<SkillActionData> ParseActions(PassiveSkill config, long skillId)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		List<SkillActionData> list = new List<SkillActionData>();
		SkillActionData skillActionData = ParseAction(config, skillId);
		if (skillActionData != null)
		{
			list.Add(skillActionData);
		}
		foreach (long item in config.SubSkillActionIter())
		{
			Nullable passiveSkillConfig = GetPassiveSkillConfig(item);
			if (passiveSkillConfig.HasValue)
			{
				SkillActionData skillActionData2 = ParseAction(passiveSkillConfig.Value, skillId);
				if (skillActionData2 != null)
				{
					list.Add(skillActionData2);
				}
			}
		}
		return list;
	}

	protected SkillActionData? ParseAction(PassiveSkill config, long skillId)
	{
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		if (!Enum.TryParse<ESkillAction>(Convert.ToString(config.SkillAction), out var result))
		{
			return null;
		}
		string[] array = config.SkillActionParams() ?? Array.Empty<string>();
		SkillActionData skillActionData = new SkillActionData
		{
			Action = result
		};
		switch (result)
		{
		case ESkillAction.AddBullet:
		{
			skillActionData.BulletRowNames = new string[array.Length];
			for (int l = 0; l < array.Length; l++)
			{
				skillActionData.BulletRowNames[l] = array[l].Trim();
			}
			return skillActionData;
		}
		case ESkillAction.RemoveBullet:
		{
			skillActionData.BulletRowNames = new string[array.Length];
			skillActionData.SummonChild = new bool[array.Length];
			for (int j = 0; j < array.Length; j++)
			{
				string[] array3 = array[j].Split('#');
				skillActionData.BulletRowNames[j] = ((array3.Length != 0) ? array3[0].Trim() : string.Empty);
				skillActionData.SummonChild[j] = array3.Length > 1 && array3[1].Trim() == "1";
			}
			return skillActionData;
		}
		case ESkillAction.AddBuff:
		{
			skillActionData.BuffId = new long[array.Length];
			for (int m = 0; m < array.Length; m++)
			{
				skillActionData.BuffId[m] = Convert.ToInt64(array[m]);
			}
			return skillActionData;
		}
		case ESkillAction.RemoveBuff:
		{
			skillActionData.BuffId = new long[array.Length];
			skillActionData.StackCount = new int[array.Length];
			for (int k = 0; k < array.Length; k++)
			{
				string[] array4 = array[k].Split('#');
				skillActionData.BuffId[k] = ((array4.Length != 0) ? Convert.ToInt64(array4[0]) : 0);
				skillActionData.StackCount[k] = ((array4.Length > 1) ? Convert.ToInt32(array4[1]) : (-1));
			}
			return skillActionData;
		}
		case ESkillAction.StartSkill:
			skillActionData.SkillId = ((array.Length != 0) ? Convert.ToInt32(array[0]) : 0);
			return skillActionData;
		case ESkillAction.LockOn:
			skillActionData.IsHardLock = array.Length != 0 && array[0] == "1";
			skillActionData.LockOnConfigId = ((array.Length > 1) ? Convert.ToInt32(array[1]) : 0);
			skillActionData.SkillTargetPriority = ((array.Length > 2) ? ((ESkillTargetPriority)Convert.ToInt32(array[2])) : ESkillTargetPriority.系统设置);
			skillActionData.ShowTarget = array.Length <= 3 || array[3] == "1";
			skillActionData.GlobalTarget = array.Length > 4 && array[4] == "1";
			return skillActionData;
		case ESkillAction.Customize:
			skillActionData.Formula = CharacterPassiveSkillCustomAction.AddCustomAction(config, ((EntityComponent)this).Entity, triggerComp.TriggerFormulaFunc);
			skillActionData.UsesInstigator = config.SkillActionScript?.Contains("Instigator") ?? false;
			return skillActionData;
		case ESkillAction.ReduceSkillCd:
		{
			skillActionData.ReduceSkillId = new long[array.Length];
			skillActionData.CdResetType = new ESkillCdReduceType[array.Length];
			skillActionData.DecreaseMagnitude = new float[array.Length];
			skillActionData.DecreaseRatio = new float[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('#');
				skillActionData.ReduceSkillId[i] = ((array2.Length != 0) ? Convert.ToInt64(array2[0]) : 0);
				skillActionData.CdResetType[i] = ((array2.Length > 1) ? ((ESkillCdReduceType)Convert.ToInt32(array2[1])) : ESkillCdReduceType.SpecifiedSkillId);
				skillActionData.DecreaseMagnitude[i] = ((array2.Length > 2) ? Convert.ToSingle(array2[2]) : 0f);
				skillActionData.DecreaseRatio[i] = ((array2.Length > 3) ? Convert.ToSingle(array2[3]) : 0f);
			}
			return skillActionData;
		}
		default:
			return null;
		}
	}

	protected void ExecuteAction(long skillId, PassiveSkill passiveConfig, Entity targetEntity, int passiveCdEntityId, Dictionary<string, TFormulaValue>? extraParams)
	{
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		if (LockMap.Contains(skillId))
		{
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("skillId", skillId);
			buffer[1] = ("desc", passiveConfig.SkillDesc ?? string.Empty);
			buffer[2] = ("current executing skill ids", new List<long>(LockMap));
			instance.Error(CombatLog.EDebugModule.PassiveSkill, entity, "被动技能在同一次调用栈中重复触发，需要检查技能配置", buffer);
		}
		else
		{
			if (!SkillMap.TryGetValue(skillId, out PassiveSkillData value))
			{
				return;
			}
			StartPassiveCd(skillId, passiveCdEntityId);
			LockMap.Add(skillId);
			int actionBaseProbability = passiveConfig.ActionBaseProbability;
			if (actionBaseProbability >= 0)
			{
				float num = ModifyPassiveSkillProbability.CalculateFinalProbability(actionBaseProbability, skillId, buffComp.BuffEffectManager);
				if (Random.Shared.NextDouble() * 10000.0 > (double)num)
				{
					LockMap.Remove(skillId);
					return;
				}
			}
			for (int i = 0; i < value.Actions.Count; i++)
			{
				SkillActionData skillActionData = value.Actions[i];
				switch (skillActionData.Action)
				{
				case ESkillAction.AddBullet:
				{
					Nullable initialTransform = targetEntity.GetComponent<BaseActorComponent>()?.ActorTransform;
					if (!initialTransform.HasValue)
					{
						CombatLog instance2 = CombatLog.Instance;
						Entity entity2 = ((EntityComponent)this).Entity;
						_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
						buffer2[0] = ("skillId", skillId);
						buffer2[1] = ("targetEntity", ((ObjectBase)targetEntity).Id);
						instance2.Error(CombatLog.EDebugModule.PassiveSkill, entity2, "被动技能目标没有ActorTransform", buffer2);
					}
					else
					{
						for (int k = 0; k < skillActionData.BulletRowNames.Length; k++)
						{
							BulletController.Instance.CreateBulletCustomTarget(((EntityComponent)this).Entity, skillActionData.BulletRowNames[k], initialTransform, null, value.CombatMessageId);
						}
					}
					break;
				}
				case ESkillAction.RemoveBullet:
				{
					IReadOnlyCollection<BulletEntity> bulletSetByAttacker = BulletModel.Instance.GetBulletSetByAttacker(((ObjectBase)((EntityComponent)this).Entity).Id);
					if (bulletSetByAttacker == null)
					{
						break;
					}
					List<(long, bool)> list = new List<(long, bool)>();
					foreach (BulletEntity item2 in bulletSetByAttacker)
					{
						BulletInfo bulletInfo = item2.GetBulletInfo();
						for (int n = 0; n < skillActionData.BulletRowNames.Length; n++)
						{
							if (skillActionData.BulletRowNames[n] == bulletInfo.BulletRowName)
							{
								bool item = n < skillActionData.SummonChild.Length && skillActionData.SummonChild[n];
								list.Add((bulletInfo.BulletEntityId, item));
								break;
							}
						}
					}
					for (int num3 = 0; num3 < list.Count; num3++)
					{
						BulletController.Instance.DestroyBullet(Convert.ToInt32(list[num3].Item1), list[num3].Item2, EBulletDestroyReason.FromPassiveSkill);
					}
					break;
				}
				case ESkillAction.AddBuff:
				{
					CharacterBuffComponent component3 = targetEntity.GetComponent<CharacterBuffComponent>();
					string reason2 = $"被动技能{skillId}添加";
					for (int m = 0; m < skillActionData.BuffId.Length; m++)
					{
						component3?.AddBuff(skillActionData.BuffId[m], new AddBuffParam
						{
							InstigatorId = buffComp.CreatureDataId,
							PreMessageId = value.CombatMessageId,
							Reason = reason2
						});
					}
					break;
				}
				case ESkillAction.RemoveBuff:
				{
					CharacterBuffComponent component2 = targetEntity.GetComponent<CharacterBuffComponent>();
					string reason = $"被动技能{skillId}移除";
					for (int l = 0; l < skillActionData.BuffId.Length; l++)
					{
						int stackCount = ((l < skillActionData.StackCount.Length) ? skillActionData.StackCount[l] : (-1));
						component2?.RemoveBuff(skillActionData.BuffId[l], stackCount, reason);
					}
					break;
				}
				case ESkillAction.StartSkill:
					targetEntity.GetComponent<CharacterSkillComponent>()?.BeginSkillAsync(skillActionData.SkillId, new SkillParam
					{
						ContextId = value.CombatMessageId,
						Reason = "PassiveSkillComponent.ExecuteAction"
					});
					break;
				case ESkillAction.LockOn:
				{
					CharacterLockOnComponent component4 = targetEntity.GetComponent<CharacterLockOnComponent>();
					CharacterSkillComponent component5 = targetEntity.GetComponent<CharacterSkillComponent>();
					if (skillActionData.IsHardLock)
					{
						component4?.EnterLockDirection();
						break;
					}
					component5?.LockOnTargetAndSetShow(new SSkillTarget
					{
						LockOnConfigId = skillActionData.LockOnConfigId,
						SkillTargetPriority = TEnumAsByte<ESkillTargetPriority>.op_Implicit(skillActionData.SkillTargetPriority),
						ShowTarget = skillActionData.ShowTarget,
						GlobalTarget = skillActionData.GlobalTarget
					});
					break;
				}
				case ESkillAction.Customize:
				{
					Context.SkillId = skillId;
					WorldEntity worldEntity = ((value.InstigatorId <= 0) ? null : CreatureModel.Instance.GetEntity(value.InstigatorId)?.Entity);
					if (worldEntity == null || !((ObjectBase)worldEntity).Valid)
					{
						worldEntity = null;
					}
					if (skillActionData.UsesInstigator && value.InstigatorId > 0 && worldEntity == null)
					{
						CombatLog instance3 = CombatLog.Instance;
						Entity entity3 = ((EntityComponent)this).Entity;
						_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
						buffer3[0] = ("skillId", skillId);
						buffer3[1] = ("instigatorId", value.InstigatorId);
						instance3.Warn(CombatLog.EDebugModule.PassiveSkill, entity3, "被动自定义行为公式使用了施加者(Instigator)，但施加者无效或为空：将按null下发，依赖施加者的行为可能被跳过或回退为默认处理", buffer3);
					}
					skillActionData.Formula?.SetDefaultParam("Instigator", (worldEntity != null) ? TFormulaValue.FromEntity((Entity)(object)worldEntity) : default(TFormulaValue));
					skillActionData.Formula?.Evaluate(extraParams, Context);
					break;
				}
				case ESkillAction.ReduceSkillCd:
				{
					CharacterSkillCdComponent component = targetEntity.GetComponent<CharacterSkillCdComponent>();
					if (component == null)
					{
						break;
					}
					for (int j = 0; j < skillActionData.ReduceSkillId.Length; j++)
					{
						float num2 = ((j < skillActionData.DecreaseMagnitude.Length) ? skillActionData.DecreaseMagnitude[j] : 0f);
						float changeTimePercentage = (0f - ((j < skillActionData.DecreaseRatio.Length) ? skillActionData.DecreaseRatio[j] : 0f)) * 0.0001f;
						float modifyTime = 0f - num2;
						if (j < skillActionData.CdResetType.Length && skillActionData.CdResetType[j] == ESkillCdReduceType.SpecifiedSkillId)
						{
							component.ModifyCdTime(new long[1] { skillActionData.ReduceSkillId[j] }, modifyTime, changeTimePercentage);
						}
						else if (j < skillActionData.CdResetType.Length && skillActionData.CdResetType[j] == ESkillCdReduceType.SpecifiedSkillGenre)
						{
							component.ModifyCdTimeBySkillGenres(new int[1] { Convert.ToInt32(skillActionData.ReduceSkillId[j]) }, modifyTime, changeTimePercentage);
						}
					}
					break;
				}
				}
			}
			LockMap.Remove(skillId);
		}
	}

	protected void OnPassiveSkillAdded(long skillId, int handle, PassiveSkill config, AddPassiveSkillParam? param = null)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		triggerComp.GetTrigger(handle);
		cdComp?.InitPassiveSkill(config);
		if (param != null && param.NeedBroadcast == true)
		{
			long value = SkillMessageController.Instance.PassiveSkillAddRequest(((EntityComponent)this).Entity, skillId, param.PreMessageId);
			if (SkillMap.TryGetValue(skillId, out PassiveSkillData value2))
			{
				value2.CombatMessageId = value;
			}
		}
		if (config.IsDefaultActivated)
		{
			triggerComp.SetTriggerActive(handle, active: true);
		}
	}

	protected void OnPassiveSkillRemoved(long skillId, bool needBroadcast)
	{
		if (needBroadcast)
		{
			SkillMessageController.Instance.PassiveSkillRemoveRequest(((EntityComponent)this).Entity, skillId);
		}
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void PassiveSkillAddNotify(Entity? entity, PassiveSkillAddNotify data, CombatCommon? combatCommon = null)
	{
		CharacterPassiveSkillComponent characterPassiveSkillComponent = ((entity != null) ? entity.GetComponent<CharacterPassiveSkillComponent>() : null);
		foreach (PassiveSkillItemPb passiveSkillItemPb in data.PassiveSkillItemPbList)
		{
			characterPassiveSkillComponent?.LearnPassiveSkill(passiveSkillItemPb.SkillId, new AddPassiveSkillParam
			{
				CombatMessageId = passiveSkillItemPb.CombatCommon.MessageId
			});
		}
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void PassiveSkillRemoveNotify(Entity? entity, PassiveSkillRemoveNotify data, CombatCommon? combatCommon = null)
	{
		CharacterPassiveSkillComponent characterPassiveSkillComponent = ((entity != null) ? entity.GetComponent<CharacterPassiveSkillComponent>() : null);
		foreach (long skillId in data.SkillIdList)
		{
			characterPassiveSkillComponent?.ForgetPassiveSkill(skillId);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterPassiveSkillComponent characterPassiveSkillComponent = (CharacterPassiveSkillComponent)(object)componentTemplate;
		if (characterPassiveSkillComponent.triggerComp == null)
		{
			triggerComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)triggerComp), "triggerComp"))
		{
			return false;
		}
		if (characterPassiveSkillComponent.buffComp == null)
		{
			buffComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)buffComp), "buffComp"))
		{
			return false;
		}
		if (characterPassiveSkillComponent.cdComp == null)
		{
			cdComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)cdComp), "cdComp"))
		{
			return false;
		}
		if (characterPassiveSkillComponent.actorComp == null)
		{
			actorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)actorComp), "actorComp"))
		{
			return false;
		}
		if (characterPassiveSkillComponent.SkillMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillMap), "SkillMap"))
		{
			return false;
		}
		if (characterPassiveSkillComponent.Context == null)
		{
			Context = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Context), "Context"))
		{
			return false;
		}
		if (characterPassiveSkillComponent.LockMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<long>(LockMap), "LockMap"))
		{
			return false;
		}
		return true;
	}
}
