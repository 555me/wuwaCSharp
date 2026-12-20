using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class RoleBuffComponent : CharacterBuffComponent
{
	[StaticVariableRuleIgnore]
	protected static readonly int[] FrozenImmuneTags = new int[8]
	{
		GameplayTagDefine.EGameplayTagId["角色.BaseRole.技能通用标识.钩锁"],
		GameplayTagDefine.EGameplayTagId["角色.BaseRole.技能通用标识.幻象变身中"],
		GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.定点钩索"],
		GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.极限闪避"],
		GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.大招"],
		GameplayTagDefine.EGameplayTagId["行为状态.位置状态.水中"],
		GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.无敌"],
		GameplayTagDefine.EGameplayTagId["角色.机甲通用.状态.水中"]
	};

	protected long SeamlessTravelRetainBuffPreMessage;

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	public override bool NeedChangeTimeDilationInternal => true;

	protected override bool OnStart()
	{
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Add(EEventName.DoLeaveLevel, (Action)ClearCurrentRoleId);
		EventSystem.Instance.Add(EEventName.OnEnterOnlineWorld, (Action)ClearCurrentRoleId);
		EventSystem.Instance.Add(EEventName.OnLeaveOnlineWorld, (Action)ClearCurrentRoleId);
		EventSystem.Instance.Add(EEventName.EnterInstanceDungeon, (Action)ClearCurrentRoleId);
		EventSystem.Instance.Add(EEventName.LeaveInstanceDungeon, (Action)ClearCurrentRoleId);
		return true;
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
		EventSystem.Instance.Remove(EEventName.DoLeaveLevel, (Action)ClearCurrentRoleId);
		EventSystem.Instance.Remove(EEventName.OnEnterOnlineWorld, (Action)ClearCurrentRoleId);
		EventSystem.Instance.Remove(EEventName.OnLeaveOnlineWorld, (Action)ClearCurrentRoleId);
		EventSystem.Instance.Remove(EEventName.EnterInstanceDungeon, (Action)ClearCurrentRoleId);
		EventSystem.Instance.Remove(EEventName.LeaveInstanceDungeon, (Action)ClearCurrentRoleId);
		return true;
	}

	public PlayerBuffComponent? GetFormationBuffComp()
	{
		if (HasBuffAuthority())
		{
			WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(CreatureModel.Instance.GetPlayerId());
			if (playerEntity == null)
			{
				return null;
			}
			return ((Entity)playerEntity).GetComponent<PlayerBuffComponent>();
		}
		CombatLog.Instance.Warn(CombatLog.EDebugModule.Buff, ((EntityComponent)this).Entity, "暂不支持对其它玩家操作编队buff", default(ReadOnlySpan<(string, object)>));
		return null;
	}

	protected override bool OnInit()
	{
		base.OnInit();
		SetBuffComponentType(EBuffComponentType.RoleBuffComponent);
		return true;
	}

	public override int AddBuffInner(long buffId, BuffDefinition? config, long? instigatorId, int level, int? outerStackCount, Nullable applyType, long? preMessageId, long? messageId, float? duration, bool? isActive, int serverId, string? reason, bool fromServer, bool isIterable, bool isServerOrder, int? handle, long? bulletMessageId = null, bool? bornBuff = null)
	{
		bool flag = false;
		long[] abnormalBuffIds = AbnormalBuffIds.abnormalBuffIds;
		for (int i = 0; i < abnormalBuffIds.Length; i++)
		{
			if (abnormalBuffIds[i] == buffId)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			BaseTagComponent? tagComponent = TagComponent;
			if (tagComponent == null || !tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台"]))
			{
				return -1;
			}
		}
		if (config != null && config.FormationPolicy == EBuffFormationPolicy.FormationBuff)
		{
			return GetFormationBuffComp()?.AddBuffInner(buffId, config, instigatorId, level, outerStackCount, applyType, preMessageId, messageId, duration, isActive, serverId, reason, fromServer, isIterable, isServerOrder, handle, bulletMessageId, bornBuff) ?? (-1);
		}
		return base.AddBuffInner(buffId, config, instigatorId, level, outerStackCount, applyType, preMessageId, messageId, duration, isActive, serverId, reason, fromServer, isIterable, isServerOrder, handle, bulletMessageId, bornBuff);
	}

	public override int RemoveBuffLocal(long buffId, int stackCount, string reason, long? preMessageId = null, bool? isServerRequest = null, long? instigatorId = null)
	{
		BuffDefinition buffDefinition = BuffController.Instance.GetBuffDefinition(buffId, reason);
		if (buffDefinition == null)
		{
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("buffId", buffId);
			buffer[1] = ("持有者", GetDebugName());
			buffer[2] = ("原因", reason);
			instance.Error(CombatLog.EDebugModule.Buff, entity, "[buffComp] 尝试本地移除buff时找不到合法配置", buffer);
			return 0;
		}
		if (buffDefinition.FormationPolicy == EBuffFormationPolicy.FormationBuff)
		{
			return GetFormationBuffComp()?.RemoveBuffLocal(buffId, stackCount, reason, preMessageId, isServerRequest, instigatorId) ?? 0;
		}
		return base.RemoveBuffLocal(buffId, stackCount, reason, preMessageId, isServerRequest, instigatorId);
	}

	protected override void RemoveBuffOrder(long buffId, int stackCount, string? reason, long? instigatorId = null)
	{
		BuffDefinition? buffDefinition = BuffController.Instance.GetBuffDefinition(buffId, reason);
		if (buffDefinition != null && buffDefinition.FormationPolicy == EBuffFormationPolicy.FormationBuff)
		{
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("buffId", buffId);
			buffer[1] = ("原因", reason);
			instance.Warn(CombatLog.EDebugModule.Buff, entity, "暂不支持移除远端编队buff", buffer);
		}
		else
		{
			base.RemoveBuffOrder(buffId, stackCount, reason, instigatorId);
		}
	}

	public override void RefreshBuffDuration(long[] buffIds, string? reason)
	{
		List<long> list = new List<long>();
		List<long> list2 = new List<long>();
		foreach (long num in buffIds)
		{
			BuffDefinition buffDefinition = BuffController.Instance.GetBuffDefinition(num, reason);
			if (buffDefinition == null)
			{
				CombatLog instance = CombatLog.Instance;
				Entity entity = ((EntityComponent)this).Entity;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("buffId", num);
				buffer[1] = ("原因", reason ?? "");
				instance.Warn(CombatLog.EDebugModule.Buff, entity, "找不到buff配置，跳过刷新", buffer);
			}
			else if (buffDefinition.FormationPolicy == EBuffFormationPolicy.FormationBuff)
			{
				list.Add(num);
			}
			else
			{
				list2.Add(num);
			}
		}
		if (list.Count > 0)
		{
			GetFormationBuffComp()?.RefreshBuffDuration(list.ToArray(), reason);
		}
		if (list2.Count > 0)
		{
			base.RefreshBuffDuration(list2.ToArray(), reason);
		}
	}

	public override void RemoveBuffByServerId(int serverId, int stackCount, long preMessageId, string reason, long? instigatorId = null)
	{
		base.RemoveBuffByServerId(serverId, stackCount, preMessageId, reason, instigatorId);
		GetFormationBuffComp()?.RemoveBuffByServerId(serverId, stackCount, preMessageId, reason, instigatorId);
	}

	public override void RemoveBuffByTagLocal(int tagId, string? reason, long? instigatorId = null, IReadOnlyList<int>? excludeHandles = null)
	{
		if (HasBuffAuthority())
		{
			GetFormationBuffComp()?.RemoveBuffByTagLocal(tagId, reason, instigatorId, excludeHandles);
		}
		base.RemoveBuffByTagLocal(tagId, reason, instigatorId, excludeHandles);
	}

	public override int RemoveBuffInner(int handle, int removeStackCount, bool isPrematureRemoval, string? reason, long? preMessageId = null, bool? isServerRequest = null, long? instigatorId = null)
	{
		return (GetFormationBuffComp()?.RemoveBuffInner(handle, removeStackCount, isPrematureRemoval, reason, preMessageId, isServerRequest, instigatorId) ?? 0) + base.RemoveBuffInner(handle, removeStackCount, isPrematureRemoval, reason, preMessageId, isServerRequest, instigatorId);
	}

	public override bool HasBuffAuthority()
	{
		return CreatureDataComponent?.GetPlayerId() == CreatureModel.Instance?.GetPlayerId();
	}

	protected override void ShareApplyBuffInner(ActiveBuffInternal newBuff, int? outerStackCount, ApplyGEType applyType, long? preMessageId, float? duration, int serverId)
	{
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		if (!HasBuffAuthority())
		{
			return;
		}
		BuffDefinition config = newBuff.Config;
		if (config != null && config.FormationPolicy == EBuffFormationPolicy.SharedByFormation)
		{
			List<CharacterBuffComponent> list = new List<CharacterBuffComponent>();
			List<EntityHandle> teamEntities = SceneTeamModel.Instance.GetTeamEntities(onlyMyRole: true);
			bool flag = false;
			foreach (EntityHandle item in teamEntities)
			{
				if ((object)item.Entity == ((EntityComponent)this).Entity)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				foreach (EntityHandle item2 in teamEntities)
				{
					WorldEntity? entity = item2.Entity;
					CharacterBuffComponent characterBuffComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterBuffComponent>() : null);
					if ((object)item2.Entity != ((EntityComponent)this).Entity && characterBuffComponent != null)
					{
						list.Add(characterBuffComponent);
					}
				}
			}
			long id = newBuff.Id;
			int handle = newBuff.Handle;
			{
				foreach (CharacterBuffComponent item3 in list)
				{
					item3.AddBuffLocal(id, new AddBuffParam
					{
						InstigatorId = newBuff.InstigatorId.GetValueOrDefault(),
						Level = newBuff.Level,
						OuterStackCount = outerStackCount,
						ApplyType = applyType,
						PreMessageId = newBuff.MessageId,
						Duration = duration,
						ServerId = serverId,
						IsIterable = false,
						Reason = $"因为buff{id}(handle={handle})的队伍共享机制导致的buff添加"
					});
				}
				return;
			}
		}
		base.ShareApplyBuffInner(newBuff, outerStackCount, applyType, newBuff.MessageId, duration, serverId);
	}

	public override bool CheckImmune(BuffDefinition config)
	{
		PlayerBuffComponent formationBuffComp = GetFormationBuffComp();
		if (formationBuffComp != null && formationBuffComp.CheckImmune(config))
		{
			return true;
		}
		bool flag = false;
		ExtraEffectParameters[] effectInfos = config.EffectInfos;
		for (int i = 0; i < effectInfos.Length; i++)
		{
			if (effectInfos[i].ExtraEffectId == EExtraEffectId.Frozen)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			BaseTagComponent? tagComponent = TagComponent;
			if (tagComponent != null && tagComponent.HasAnyTag((IEnumerable<int>)FrozenImmuneTags))
			{
				return true;
			}
		}
		return base.CheckImmune(config);
	}

	public override bool HasBuffRoutineExpirationLock(long buffId)
	{
		if (BuffRoutineExpirationLock.GetValueOrDefault(buffId, 0) <= 0)
		{
			PlayerBuffComponent? formationBuffComp = GetFormationBuffComp();
			if (formationBuffComp == null)
			{
				return false;
			}
			return formationBuffComp.BuffRoutineExpirationLock.GetValueOrDefault(buffId, 0) > 0;
		}
		return true;
	}

	public override void TriggerEvents(EBuffTriggerType passiveEffectType, BaseBuffComponent? opponentBuffComp, Partial_RequirementPayload payload)
	{
		base.TriggerEvents(passiveEffectType, opponentBuffComp, payload);
		GetFormationBuffComp()?.TriggerEvents(passiveEffectType, opponentBuffComp, payload);
	}

	public override void AddPauseLock(string key, float timeScale = 0f)
	{
		base.AddPauseLock(key, timeScale);
		GetFormationBuffComp()?.RefreshTimeScale();
	}

	public override void RemovePauseLock(string key)
	{
		base.RemovePauseLock(key);
		GetFormationBuffComp()?.RefreshTimeScale();
	}

	protected override bool NeedBroadcastBuff(ActiveBuffInternal? buff, bool fromServer = false)
	{
		if (buff != null && NoBroadCastBuff.Values.Contains(buff.Id))
		{
			return false;
		}
		return base.NeedBroadcastBuff(buff, fromServer);
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		if (newEntity.Entity != null && CurrentRoleIdHolder.currentRoleId != ((ObjectBase)newEntity.Entity).Id && ((ObjectBase)((EntityComponent)this).Entity).Id == ((ObjectBase)newEntity.Entity).Id)
		{
			if (CurrentRoleIdHolder.currentRoleId != 0)
			{
				TriggerEvents(EBuffTriggerType.ForOnStage, this, new Partial_RequirementPayload());
			}
			CurrentRoleIdHolder.currentRoleId = ((ObjectBase)newEntity.Entity).Id;
		}
	}

	private void ClearCurrentRoleId()
	{
		CurrentRoleIdHolder.currentRoleId = 0;
	}

	public override float CalculateDurationExtraRate(long buffId, bool asInstigator)
	{
		float num = base.CalculateDurationExtraRate(buffId, asInstigator);
		PlayerBuffComponent formationBuffComp = GetFormationBuffComp();
		if (formationBuffComp != null)
		{
			(asInstigator ? formationBuffComp.InstigatorBuffTimeModifiers : formationBuffComp.OwnerBuffTimeModifiers).TryGetValue(buffId, out Dictionary<int, (float, float)> value);
			if (value != null)
			{
				foreach (KeyValuePair<int, (float, float)> item2 in value)
				{
					float item = item2.Value.Item2;
					num += item;
				}
			}
		}
		return num;
	}

	public override float CalculatePeriodExtraRate(long buffId, bool asInstigator)
	{
		float num = base.CalculatePeriodExtraRate(buffId, asInstigator);
		PlayerBuffComponent formationBuffComp = GetFormationBuffComp();
		if (formationBuffComp != null)
		{
			(asInstigator ? formationBuffComp.InstigatorBuffTimeModifiers : formationBuffComp.OwnerBuffTimeModifiers).TryGetValue(buffId, out Dictionary<int, (float, float)> value);
			if (value != null)
			{
				foreach (KeyValuePair<int, (float, float)> item2 in value)
				{
					float item = item2.Value.Item1;
					num += item;
				}
			}
		}
		return num;
	}

	public override BaseBuffComponent? GetBuffApplyTarget(long buffId, long instigatorId)
	{
		BuffDefinition? buffDefinition = BuffController.Instance.GetBuffDefinition(buffId);
		if (buffDefinition != null && buffDefinition.FormationPolicy == EBuffFormationPolicy.FormationBuff)
		{
			return GetFormationBuffComp();
		}
		return this;
	}

	protected override bool NeedAddBuffOrder(long buffId)
	{
		return true;
	}

	protected new bool SeamlessTravelBuffRetain(IActiveBuff buff)
	{
		if (NoBroadCastBuff.Values.Contains(buff.Id))
		{
			return true;
		}
		if (SeamlessTravelRetainBuffPreMessage != 0L && buff.PreMessageId == SeamlessTravelRetainBuffPreMessage)
		{
			return true;
		}
		return base.SeamlessTravelBuffRetain(buff);
	}

	public void SetSeamlessTravelBuffPreMessageId(long preMessageId)
	{
		SeamlessTravelRetainBuffPreMessage = preMessageId;
	}

	protected override void OnSeamlessTravelingRefreshEnd()
	{
		SeamlessTravelRetainBuffPreMessage = 0L;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		RoleBuffComponent roleBuffComponent = (RoleBuffComponent)(object)componentTemplate;
		SeamlessTravelRetainBuffPreMessage = roleBuffComponent.SeamlessTravelRetainBuffPreMessage;
		return true;
	}
}
