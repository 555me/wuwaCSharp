using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Pawn.Component;
using Google.Protobuf;
using Google.Protobuf.Collections;

public class PlayerBuffComponent : BaseBuffComponent
{
	public int PlayerId;

	public PawnTimeScaleComponent? TimeScaleComponent;

	private long[]? DelayAddCueBuffIds;

	private Dictionary<long, HashSet<int>> BuffRefEntityIdMap = new Dictionary<long, HashSet<int>>();

	[StaticVariableRuleIgnore]
	private static readonly Stat OnAnyBuffInhibitionChangedStat = Stat.Create("PlayerBuffComponent.OnAnyBuffInhibitionChangedInternal", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat OnBuffAddedStat = Stat.Create("PlayerBuffComponent.OnBuffAdded", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat OnBuffRemovedStat = Stat.Create("PlayerBuffComponent.OnBuffRemoved", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat OnPlayerBuffStackIncreasedStat = Stat.Create("PlayerBuffComponent.OnBuffStackIncreased", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat OnPlayerBuffStackDecreasedStat = Stat.Create("PlayerBuffComponent.OnBuffStackDecreased", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat OnBuffActiveChangedStat = Stat.Create("PlayerBuffComponent.OnBuffActiveChanged", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat BroadcastActivateBuffStat = Stat.Create("PlayerBuffComponent.BroadcastActivateBuff", "", "");

	public override bool NeedCreateInternal => true;

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	public override bool NeedChangeTimeDilationInternal => true;

	protected override bool OnCreate(IEntityArgs? args = null)
	{
		BuffEffectManager = new ExtraEffectManager(this);
		return true;
	}

	protected override bool OnInit()
	{
		base.OnInit();
		TimeScaleComponent = ((EntityComponent)this).Entity.GetComponent<PawnTimeScaleComponent>();
		SetBuffComponentType(EBuffComponentType.TeamBuffComponent);
		return true;
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		PlayerId = ((EntityComponent)this).Entity.CheckGetComponent<CreatureDataComponent>()?.GetPlayerId() ?? 0;
		if (PlayerId == 0)
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Actor, ((EntityComponent)this).Entity, "PlayerId为0", ("EntityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id));
			return false;
		}
		return true;
	}

	protected override bool OnStart()
	{
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnUpdateSceneTeam);
		return true;
	}

	protected override void OnActivate()
	{
		InitBornBuff();
	}

	protected override bool OnClear()
	{
		TriggerMap.Clear();
		BuffRefEntityIdMap.Clear();
		foreach (ActiveBuffInternal value in BuffContainer.Values)
		{
			value.Destroy();
		}
		DelayAddCueBuffIds = null;
		base.OnClear();
		return true;
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
		EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnUpdateSceneTeam);
		return true;
	}

	public override bool IsPaused()
	{
		return GetCurrentBuffComponent()?.IsPaused() ?? false;
	}

	protected override void InitBornBuff()
	{
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		CreatureDataComponent creatureDataComponent = ((EntityComponent)this).Entity.CheckGetComponent<CreatureDataComponent>();
		if (creatureDataComponent == null)
		{
			return;
		}
		creatureDataComponent.ComponentDataMap.TryGetValue("FightBuffComponent", out EntityComponentPb value);
		FightBuffComponentPb val = ((value != null) ? value.FightBuffComponent : null);
		if (val == null)
		{
			return;
		}
		RepeatedField<BuffEffectCd> listBuffEffectCd = val.ListBuffEffectCd;
		if (listBuffEffectCd != null)
		{
			foreach (BuffEffectCd item in listBuffEffectCd)
			{
				long buffId = MathUtils.Instance.LongToNumber(item.BuffId);
				for (int i = 0; i < item.ListCdRemaining.Count; i++)
				{
					SetBuffEffectCd(buffId, i, item.ListCdRemaining[i] * 1000);
				}
			}
		}
		RepeatedField<FightBuffInformation> fightBuffInfos = val.FightBuffInfos;
		if (fightBuffInfos == null)
		{
			return;
		}
		foreach (FightBuffInformation item2 in fightBuffInfos)
		{
			long buffId2 = item2.BuffId;
			long instigatorId = item2.InstigatorId;
			int handleId = item2.HandleId;
			long overrideConfigId = 0L;
			if (item2.ConfBuffId != 0L)
			{
				overrideConfigId = item2.ConfBuffId;
			}
			AddBuffRemote(buffId2, handleId, overrideConfigId, new AddBuffParam
			{
				Level = item2.Level,
				InstigatorId = instigatorId,
				ApplyType = item2.ApplyType,
				Duration = item2.Duration,
				RemainDuration = item2.LeftDuration,
				IsActive = item2.IsActive,
				ServerId = item2.ServerId,
				OuterStackCount = item2.StackCount,
				Reason = "服务器通过通知FightBuffComponent恢复PlayerBuff",
				MessageId = MathUtils.Instance.LongToBigInt(item2.MessageId),
				BornBuff = true
			});
			BuffContainer.TryGetValue(handleId, out ActiveBuffInternal value2);
			value2?.SetRemainDuration(item2.LeftDuration);
		}
	}

	protected override void OnAnyBuffInhibitionChanged(IActiveBuff buff)
	{
		if (buff.Config.FormationPolicy == EBuffFormationPolicy.FormationBuff && !SceneTeamModel.Instance.IsTeamReady)
		{
			List<long> list = ((DelayAddCueBuffIds != null) ? new List<long>(DelayAddCueBuffIds) : new List<long>());
			list.Add(buff.Id);
			DelayAddCueBuffIds = list.ToArray();
		}
		else
		{
			OnAnyBuffInhibitionChangedInternal(buff);
		}
	}

	private void OnAnyBuffInhibitionChangedInternal(IActiveBuff buff)
	{
		if (buff.IsActive())
		{
			CreateGameplayCueByBuff(buff);
		}
		else
		{
			DestroyGameplayCueByBuff(buff);
		}
	}

	public override string GetDebugName()
	{
		return $"player_{PlayerId}";
	}

	public override Entity? GetEntity()
	{
		long? num = SceneTeamModel.Instance.GetTeamPlayerData(PlayerId)?.GetCurrentGroup()?.GetCurrentRole()?.CreatureDataId;
		return (Entity?)(object)CreatureModel.Instance.GetEntity(num.GetValueOrDefault())?.Entity;
	}

	public override float GetTimeScale()
	{
		Entity entity = ((EntityComponent)this).Entity;
		return (((entity != null) ? new float?(entity.TimeDilation) : ((float?)null)) * (TimeScaleComponent?.CurrentTimeScale ?? 1f)).GetValueOrDefault();
	}

	public override float GetLogicTimeScale()
	{
		return ((EntityComponent)this).Entity.TimeDilation * (TimeScaleComponent?.GetTopForeverTimeScale(ESourceEffectGroup.LogicAndView) ?? 1f);
	}

	public CharacterBuffComponent? GetCurrentBuffComponent()
	{
		Entity? entity = GetEntity();
		if (entity == null)
		{
			return null;
		}
		return entity.GetComponent<CharacterBuffComponent>();
	}

	public override BaseSkillComponent? GetSkillComponent()
	{
		Entity? entity = GetEntity();
		if (entity == null)
		{
			return null;
		}
		return entity.GetComponent<BaseSkillComponent>();
	}

	public override BaseAttributeComponent? GetAttributeComponent()
	{
		Entity? entity = GetEntity();
		if (entity == null)
		{
			return null;
		}
		return entity.GetComponent<BaseAttributeComponent>();
	}

	public override BaseTagComponent? GetTagComponent()
	{
		Entity? entity = GetEntity();
		if (entity == null)
		{
			return null;
		}
		return entity.GetComponent<BaseTagComponent>();
	}

	protected override bool CheckAdd(BuffDefinition config, long instigatorId, bool fromServer)
	{
		if (GetTagComponent() == null)
		{
			return true;
		}
		return base.CheckAdd(config, instigatorId, fromServer);
	}

	protected override bool CheckActivate(BuffDefinition config, Entity? instigator)
	{
		if (GetTagComponent() == null)
		{
			return true;
		}
		return base.CheckActivate(config, instigator);
	}

	public override bool HasBuffRoutineExpirationLock(long buffId)
	{
		if (BuffRoutineExpirationLock.GetValueOrDefault(buffId, 0) <= 0)
		{
			return (GetCurrentBuffComponent()?.BuffRoutineExpirationLock.GetValueOrDefault(buffId, 0) ?? 0) > 0;
		}
		return true;
	}

	public override BaseActorComponent? GetActorComponent()
	{
		Entity? entity = GetEntity();
		if (entity == null)
		{
			return null;
		}
		return entity.GetComponent<BaseActorComponent>();
	}

	public override int? GetBuffLevel(long buffId)
	{
		Entity? entity = GetEntity();
		if (entity == null)
		{
			return null;
		}
		return entity.GetComponent<CharacterBuffComponent>()?.GetBuffLevel(buffId);
	}

	public override BaseGameplayCueComponent? GetCueComponent()
	{
		return ((EntityComponent)this).Entity.GetComponent<BaseGameplayCueComponent>();
	}

	public int GetFormationBuffTotalStackById(long buffId, bool onlyActiveBuff = false)
	{
		return base.GetBuffTotalStackById(buffId, onlyActiveBuff);
	}

	public override int GetBuffTotalStackById(long buffId, bool onlyActiveBuff = false)
	{
		return (GetCurrentBuffComponent()?.GetBuffTotalStackById(buffId, onlyActiveBuff) ?? 0) + base.GetBuffTotalStackById(buffId, onlyActiveBuff);
	}

	public override bool HasBuffAuthority()
	{
		return PlayerInfoModel.Instance.GetId() == PlayerId;
	}

	public override int AddBuffInner(long buffId, BuffDefinition? config, long? instigatorId, int level, int? outerStackCount, Nullable applyType, long? preMessageId, long? messageId, float? duration, bool? isActive, int serverId, string reason, bool fromServer, bool isIterable, bool isServerOrder, int? handle, long? bulletMessageId = null, bool? bornBuff = null)
	{
		if ((config == null || config.FormationPolicy != EBuffFormationPolicy.FormationBuff) && buffId != -3)
		{
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("buffId", buffId);
			buffer[1] = ("reason", reason);
			instance.Warn(CombatLog.EDebugModule.Buff, entity, "暂不支持对编队实体增删非编队buff", buffer);
			return -1;
		}
		return base.AddBuffInner(buffId, config, instigatorId, level, outerStackCount, applyType, preMessageId, messageId, duration, isActive, serverId, reason, fromServer, isIterable, isServerOrder, handle, bulletMessageId, bornBuff);
	}

	protected override void OnBuffAdded(ActiveBuffInternal buff, int? stackCount, ApplyGEType applyType, long? preMessageId, float? duration, bool? isActive, int serverId, bool fromServer, bool isIterable, bool isServerRequest, string reason)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (buff == null)
		{
			return;
		}
		BroadcastAddBuff(buff, applyType, isServerRequest, fromServer, reason);
		BuffDefinition config = buff.Config;
		base.OnBuffAdded(buff, stackCount, applyType, preMessageId, duration, isActive, serverId, fromServer, isIterable, isServerRequest, reason);
		foreach (SceneTeamItem item in SceneTeamModel.Instance?.GetTeamItemsByPlayer(PlayerId) ?? new List<SceneTeamItem>())
		{
			WorldEntity worldEntity = item.EntityHandle?.Entity;
			EntityHandle? entityHandle = item.EntityHandle;
			if (entityHandle == null || !entityHandle.Valid || worldEntity == null)
			{
				continue;
			}
			CharacterBuffComponent characterBuffComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CharacterBuffComponent>() : null);
			if (characterBuffComponent == null)
			{
				continue;
			}
			if (config.RemoveBuffWithTags != null && config.RemoveBuffWithTags.Length != 0)
			{
				string reason2 = $"因为buff{buff.Id}(handle={buff.Handle})的RemoveBuffWithTags导致移除";
				int[] removeBuffWithTags = config.RemoveBuffWithTags;
				foreach (int value in removeBuffWithTags)
				{
					if (characterBuffComponent.HasBuffAuthority())
					{
						characterBuffComponent.RemoveBuffByTag(value, reason2);
					}
					characterBuffComponent.TagComponent.RemoveTag(value);
				}
			}
			if (config.RemoveBuffWithTags2 != null && config.RemoveBuffWithTags2.Length != 0 && characterBuffComponent.HasBuffAuthority())
			{
				string reason3 = $"因为buff{buff.Id}(handle={buff.Handle})的RemoveBuffWithTags2导致移除";
				List<int> excludeHandles = new List<int> { buff.Handle };
				int[] removeBuffWithTags = config.RemoveBuffWithTags2;
				foreach (int value2 in removeBuffWithTags)
				{
					characterBuffComponent.RemoveBuffByTag(value2, reason3, null, excludeHandles);
				}
			}
		}
	}

	protected override void OnBuffRemoved(ActiveBuffInternal buff, bool isPrematureRemoval, string? reason, bool? isServerRequest = null, long? preMessageId = null, long? instigatorId = null)
	{
		if (buff != null)
		{
			BroadcastRemoveBuff(buff, isPrematureRemoval, isServerRequest, preMessageId, reason, instigatorId);
			base.OnBuffRemoved(buff, isPrematureRemoval, reason, isServerRequest, preMessageId, instigatorId);
			DestroyGameplayCueByBuff(buff);
		}
	}

	protected override void OnBuffStackIncreased(ActiveBuffInternal buff, int oldStack, int newStack, long? instigatorId, int level, int? outerStackCount, ApplyGEType applyType, long? preMessageId, float? duration, int serverId, bool isIterable, bool isServerOrder, string? reason, EBuffStackDurationOverride stackDurationRefreshPolicy = EBuffStackDurationOverride.Default, EBuffStackPeriodResetOverride stackPeriodResetPolicy = EBuffStackPeriodResetOverride.Default)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (buff != null)
		{
			base.OnBuffStackIncreased(buff, oldStack, newStack, instigatorId, level, outerStackCount, applyType, preMessageId, duration, serverId, isIterable, isServerOrder, reason, stackDurationRefreshPolicy, stackPeriodResetPolicy);
			BroadcastBuffStackChanged(buff, oldStack, newStack, isPrematureRemoval: false, stackDurationRefreshPolicy, stackPeriodResetPolicy, reason, instigatorId);
		}
	}

	protected override void OnBuffStackDecreased(ActiveBuffInternal buff, int oldStack, int newStack, bool isPrematureRemoval, string? reason, EBuffStackPeriodResetOverride stackPeriodResetPolicy = EBuffStackPeriodResetOverride.Default, long? instigatorId = null)
	{
		if (buff != null)
		{
			base.OnBuffStackDecreased(buff, oldStack, newStack, isPrematureRemoval, reason, stackPeriodResetPolicy, instigatorId);
			BroadcastBuffStackChanged(buff, oldStack, newStack, isPrematureRemoval, EBuffStackDurationOverride.Default, stackPeriodResetPolicy, reason, instigatorId);
		}
	}

	protected override void OnBuffActiveChanged(ActiveBuffInternal? buff, bool isActive, bool? syncedActive = null)
	{
		base.OnBuffActiveChanged(buff, isActive, syncedActive);
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		BuffLock++;
		HashSet<int> hashSet = new HashSet<int>();
		foreach (HashSet<int> value in TagListenerDict.Values)
		{
			foreach (int item in value)
			{
				hashSet.Add(item);
			}
		}
		foreach (int item2 in hashSet)
		{
			if (!(GetBuffByHandle(item2) is ActiveBuffInternal activeBuffInternal))
			{
				continue;
			}
			if (CheckRemove(activeBuffInternal.Config, activeBuffInternal.GetInstigator()))
			{
				RemoveBuffInner(item2, -1, isPrematureRemoval: true, "因为切人导致不满足tag条件");
				continue;
			}
			bool flag = CheckActivate(activeBuffInternal.Config, activeBuffInternal.GetInstigator());
			if (flag != activeBuffInternal.IsActive())
			{
				OnBuffActiveChanged(activeBuffInternal, flag);
			}
		}
		BuffLock--;
	}

	private void OnUpdateSceneTeam()
	{
		if (DelayAddCueBuffIds == null)
		{
			return;
		}
		long[] delayAddCueBuffIds = DelayAddCueBuffIds;
		foreach (long buffId in delayAddCueBuffIds)
		{
			ActiveBuffInternal buffById = GetBuffById(buffId);
			if (buffById != null && buffById.IsValid())
			{
				OnAnyBuffInhibitionChangedInternal(buffById);
			}
		}
		DelayAddCueBuffIds = null;
	}

	protected void BroadcastAddBuff(ActiveBuffInternal buff, ApplyGEType applyType, bool isServerRequest, bool fromServer, string reason)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		if (buff == null || buff.Id < 0 || !NeedBroadcastBuff(buff, fromServer) || (!buff.IsInstantBuff() && buff.Handle < 0))
		{
			return;
		}
		ApplyGameplayEffectPush val = ApplyGameplayEffectPush.Create();
		val.Handle = buff.Handle;
		val.Id = MathUtils.Instance.NumberToLong(buff.Id);
		val.Level = buff.Level;
		if (buff.InstigatorId.HasValue)
		{
			val.InstigatorId = MathUtils.Instance.NumberToLong(buff.InstigatorId.Value);
		}
		val.ApplyType = applyType;
		val.Duration = buff.GetRemainDuration();
		val.ServerId = buff.ServerId;
		val.StackCount = buff.StackCount;
		val.ConfBuffId = MathUtils.Instance.NumberToLong(0L);
		if (buff.GetConfigOverrideListenerId().HasValue)
		{
			long? id = buff.Config.Id;
			if (id.HasValue && id != buff.Id)
			{
				val.ConfBuffId = MathUtils.Instance.NumberToLong(id.Value);
			}
		}
		CombatNet.Instance.Send((EPushMessageId)24034, ((EntityComponent)this).Entity, (IMessage)(object)val, buff.PreMessageId, buff.MessageId, isServerRequest);
	}

	protected override void BroadcastActivateBuff(ActiveBuffInternal buff, bool on)
	{
		if (buff.Id >= 0 && NeedBroadcastBuff(buff))
		{
			ActivateBuffPush val = ActivateBuffPush.Create();
			val.Handle = buff.Handle;
			val.On = on;
			CombatNet.Instance.Send((EPushMessageId)26852, ((EntityComponent)this).Entity, (IMessage)(object)val);
		}
	}

	protected void BroadcastBuffStackChanged(ActiveBuffInternal buff, int oldStack, int newStack, bool isPrematureRemoval, EBuffStackDurationOverride stackDurationRefreshPolicy, EBuffStackPeriodResetOverride stackPeriodResetPolicy, string? reason, long? instigatorId = null)
	{
		if (buff.Id >= 0 && NeedBroadcastBuff(buff))
		{
			BuffStackCountPush val = BuffStackCountPush.Create();
			val.HandleId = buff.Handle;
			val.NewStackCount = newStack;
			val.IsPrematureRemoval = isPrematureRemoval;
			val.InstigatorId = instigatorId.GetValueOrDefault();
			val.NotRefreshDuration = stackDurationRefreshPolicy == EBuffStackDurationOverride.ForceNoRefresh;
			val.NotRefreshPeriod = stackPeriodResetPolicy == EBuffStackPeriodResetOverride.ForceNoRefresh;
			float remainDuration = buff.GetRemainDuration();
			if (remainDuration > 0f)
			{
				val.Duration = remainDuration;
			}
			CombatNet.Instance.Send((EPushMessageId)25122, ((EntityComponent)this).Entity, (IMessage)(object)val);
		}
	}

	protected void BroadcastRemoveBuff(ActiveBuffInternal buff, bool isPrematureRemoval, bool? isServerRequest = null, long? preMessageId = null, string? reason = null, long? instigatorId = null)
	{
		if (buff.Id >= 0 && NeedBroadcastBuff(buff))
		{
			long? num = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetCreatureDataId();
			RemoveGameplayEffectPush val = RemoveGameplayEffectPush.Create();
			val.Handle = buff.Handle;
			val.EntityId = MathUtils.Instance.NumberToLong(num.GetValueOrDefault());
			val.IsPrematureRemoval = isPrematureRemoval;
			val.Reason = reason ?? "";
			val.InstigatorId = MathUtils.Instance.NumberToLong(instigatorId.GetValueOrDefault());
			CombatNet.Instance.Send((EPushMessageId)20960, ((EntityComponent)this).Entity, (IMessage)(object)val, preMessageId, null, isServerRequest);
		}
	}

	protected override void AddBuffOrder(long buffId, AddBuffParam @params)
	{
		CombatLog instance = CombatLog.Instance;
		Entity entity = ((EntityComponent)this).Entity;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("buffId", buffId);
		buffer[1] = ("持有者", GetDebugName());
		buffer[2] = ("原因", @params.Reason);
		instance.Warn(CombatLog.EDebugModule.Buff, entity, "[buffComp] 客户端暂不能给其它玩家添加队伍buff", buffer);
	}

	protected override void RemoveBuffOrder(long buffId, int stackCount, string? reason, long? instigatorId = null)
	{
		CombatLog instance = CombatLog.Instance;
		Entity entity = ((EntityComponent)this).Entity;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("buffId", buffId);
		buffer[1] = ("持有者", GetDebugName());
		buffer[2] = ("原因", reason);
		instance.Warn(CombatLog.EDebugModule.Buff, entity, "[buffComp] 客户端暂不能给其它玩家移除队伍buff", buffer);
	}

	protected override void RefreshBuffDurationOrder(long[] buffIds, string? reason)
	{
		CombatLog instance = CombatLog.Instance;
		Entity entity = ((EntityComponent)this).Entity;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("buffId", buffIds);
		buffer[1] = ("持有者", GetDebugName());
		buffer[2] = ("原因", reason);
		instance.Warn(CombatLog.EDebugModule.Buff, entity, "[buffComp] 客户端暂不能刷新其他玩家队伍buff的持续时长", buffer);
	}

	protected void FormationBuffApplyRequest()
	{
	}

	public override float CalculateDurationExtraRate(long buffId, bool asInstigator)
	{
		float num = base.CalculateDurationExtraRate(buffId, asInstigator);
		CharacterBuffComponent currentBuffComponent = GetCurrentBuffComponent();
		if (currentBuffComponent != null)
		{
			(asInstigator ? currentBuffComponent.InstigatorBuffTimeModifiers : currentBuffComponent.OwnerBuffTimeModifiers).TryGetValue(buffId, out Dictionary<int, (float, float)> value);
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
		CharacterBuffComponent currentBuffComponent = GetCurrentBuffComponent();
		if (currentBuffComponent != null)
		{
			(asInstigator ? currentBuffComponent.InstigatorBuffTimeModifiers : currentBuffComponent.OwnerBuffTimeModifiers).TryGetValue(buffId, out Dictionary<int, (float, float)> value);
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

	public override void AddBuffRefEntityId(long buffId, int entityId)
	{
		if (!BuffRefEntityIdMap.TryGetValue(buffId, out HashSet<int> value))
		{
			value = new HashSet<int>();
			BuffRefEntityIdMap[buffId] = value;
		}
		value.Add(entityId);
	}

	public override void RemoveBuffRefEntityId(long buffId, int entityId)
	{
		if (BuffRefEntityIdMap.TryGetValue(buffId, out HashSet<int> value))
		{
			value.Remove(entityId);
			if (value.Count == 0)
			{
				BuffRefEntityIdMap.Remove(buffId);
			}
		}
	}

	public override bool HasBuffRefEntityId(long buffId)
	{
		if (BuffRefEntityIdMap.TryGetValue(buffId, out HashSet<int> value))
		{
			return value.Count > 0;
		}
		return false;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		PlayerBuffComponent playerBuffComponent = (PlayerBuffComponent)(object)componentTemplate;
		PlayerId = playerBuffComponent.PlayerId;
		if (playerBuffComponent.TimeScaleComponent == null)
		{
			TimeScaleComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TimeScaleComponent), "TimeScaleComponent"))
		{
			return false;
		}
		if (playerBuffComponent.DelayAddCueBuffIds == null)
		{
			DelayAddCueBuffIds = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DelayAddCueBuffIds), "DelayAddCueBuffIds"))
		{
			return false;
		}
		if (playerBuffComponent.BuffRefEntityIdMap == null)
		{
			BuffRefEntityIdMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BuffRefEntityIdMap), "BuffRefEntityIdMap"))
		{
			return false;
		}
		return true;
	}
}
