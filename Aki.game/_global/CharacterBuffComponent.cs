using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Aki.Protocol;
using Aki.Protocol.BattleDefine;
using CSharpScript.Game.NewWorld.Pawn.Component;
using Google.Protobuf;
using Google.Protobuf.Collections;
using UnrealEngine;

public class CharacterBuffComponent : BaseBuffComponent
{
	private const double NO_BROADCAST_CD_THRESHOLD = 10000.0;

	public BaseActorComponent? ActorComponent;

	public BaseAttributeComponent? AttributeComponent;

	public BaseTagComponent? TagComponent;

	public PawnTimeScaleComponent? TimeScaleComponent;

	protected CharacterGameplayCueComponent? CueComponent;

	protected HashSet<string> PauseLocks = new HashSet<string>();

	protected readonly Dictionary<string, float> PauseRateLocks = new Dictionary<string, float>();

	[StaticVariableRuleIgnore]
	private static readonly Stat AddBuffBornStat = Stat.Create("AddBuff_Born", "", "");

	private bool CueInited;

	[StaticVariableRuleIgnore]
	private static readonly Stat OnCharacterBuffAddedStat = Stat.Create("CharacterBuffComponent.OnBuffAdded", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat OnCharacterBuffRemovedStat = Stat.Create("CharacterBuffComponent.OnBuffRemoved", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat OnCharacterBuffStackIncreasedStat = Stat.Create("CharacterBuffComponent.OnBuffStackIncreased", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat OnCharacterBuffStackDecreasedStat = Stat.Create("CharacterBuffComponent.OnBuffStackDecreased", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat OnCharacterBuffActiveChangedStat = Stat.Create("CharacterBuffComponent.OnBuffActiveChanged", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat BroadcastActivateBuffStat = Stat.Create("CharacterBuffComponent.BroadcastActivateBuff", "", "");

	private int SystemGrowBuffHandle = -1;

	[StaticVariableRuleIgnore]
	private static readonly Stat AddBuffSysGrowStat = Stat.Create("AddBuff_SysGrow", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat AttributeRateModifierStat = Stat.Create("AddBuff_AttributeRateModifier", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat AddTagStat = Stat.Create("AddBuff_AddTag", "", "");

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedTickInternal => true;

	public override bool NeedChangeTimeDilationInternal => true;

	public override string GetDebugName()
	{
		return (CreatureDataComponent?.GetCreatureDataId() ?? ((ObjectBase)(((EntityComponent)this).Entity?)).Id ?? 0).ToString() ?? "";
	}

	public override Entity GetEntity()
	{
		return ((EntityComponent)this).Entity;
	}

	public virtual void AddPauseLock(string key, float timeScale = 0f)
	{
		if (timeScale <= 0f)
		{
			PauseLocks.Add(key);
			PauseRateLocks.Remove(key);
		}
		else
		{
			PauseLocks.Remove(key);
			PauseRateLocks[key] = MathUtils.Instance.Clamp(timeScale, 0f, 1f);
		}
		RefreshTimeScale();
	}

	public virtual void RemovePauseLock(string key)
	{
		PauseLocks.Remove(key);
		PauseRateLocks.Remove(key);
		RefreshTimeScale();
	}

	public override bool IsPaused()
	{
		return PauseLocks.Count > 0;
	}

	private float GetPauseRate()
	{
		float num = 1f;
		foreach (float value in PauseRateLocks.Values)
		{
			num = Math.Min(num, value);
		}
		return num;
	}

	public override float GetTimeScale()
	{
		return ((EntityComponent)this).Entity.TimeDilation * (TimeScaleComponent?.CurrentTimeScale ?? 1f) * GetPauseRate();
	}

	public override float GetLogicTimeScale()
	{
		return ((EntityComponent)this).Entity.TimeDilation * (TimeScaleComponent?.GetTopForeverTimeScale(ESourceEffectGroup.LogicAndView) ?? 1f) * GetPauseRate();
	}

	public override BaseAttributeComponent? GetAttributeComponent()
	{
		return AttributeComponent;
	}

	public override BaseTagComponent? GetTagComponent()
	{
		return TagComponent;
	}

	public override BaseSkillComponent? GetSkillComponent()
	{
		return ((EntityComponent)this).Entity.GetComponent<BaseSkillComponent>();
	}

	public override BaseActorComponent? GetActorComponent()
	{
		return ActorComponent;
	}

	public override BaseGameplayCueComponent? GetCueComponent()
	{
		return CueComponent;
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		BuffEffectManager = new ExtraEffectManager(this);
		return true;
	}

	protected override bool OnInit()
	{
		base.OnInit();
		ActorComponent = ((EntityComponent)this).Entity.CheckGetComponent<BaseActorComponent>();
		AttributeComponent = ((EntityComponent)this).Entity.CheckGetComponent<BaseAttributeComponent>();
		TagComponent = ((EntityComponent)this).Entity.CheckGetComponent<BaseTagComponent>();
		CueComponent = ((EntityComponent)this).Entity.GetComponent<CharacterGameplayCueComponent>();
		DeathComponent = ((EntityComponent)this).Entity.GetComponent<BaseDeathComponent>();
		TimeScaleComponent = ((EntityComponent)this).Entity.GetComponent<PawnTimeScaleComponent>();
		return true;
	}

	protected override bool OnStart()
	{
		BuffEffectManager?.Clear();
		return true;
	}

	protected override void InitBornBuff()
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, EntityComponentPb> componentDataMap = CreatureDataComponent.ComponentDataMap;
		componentDataMap.TryGetValue("SysBuffComponent", out var value);
		object obj;
		if (value == null)
		{
			obj = null;
		}
		else
		{
			SysBuffComponentPb sysBuffComponent = value.SysBuffComponent;
			obj = ((sysBuffComponent != null) ? sysBuffComponent.SysBuffInfos : null);
		}
		RepeatedField<SysBuffInformation> val = (RepeatedField<SysBuffInformation>)obj;
		if (val != null && HasBuffAuthority())
		{
			foreach (SysBuffInformation item in val)
			{
				long instigatorId = item.InstigatorId;
				long? num = ((item.MessageId != 0L) ? new long?(MathUtils.Instance.LongToBigInt(item.MessageId)) : ((long?)null));
				long buffId = item.BuffId;
				AddBuffLocal(buffId, new AddBuffParam
				{
					InstigatorId = instigatorId,
					Level = item.Level,
					ApplyType = item.ApplyType,
					PreMessageId = num,
					Duration = item.Duration,
					IsIterable = item.IsIterable,
					OuterStackCount = item.StackCount,
					ServerId = item.ServerId,
					IsServerOrder = true,
					Reason = $"服务端或其它客户端请求添加Buff(缓冲) messageId={num}",
					BornBuff = true
				});
			}
		}
		componentDataMap.TryGetValue("FightBuffComponent", out var value2);
		FightBuffComponentPb val2 = ((value2 != null) ? value2.FightBuffComponent : null);
		if (val2 == null)
		{
			return;
		}
		RepeatedField<BuffEffectCd> listBuffEffectCd = val2.ListBuffEffectCd;
		RepeatedField<FightBuffInformation> fightBuffInfos = val2.FightBuffInfos;
		if (listBuffEffectCd != null)
		{
			foreach (BuffEffectCd item2 in listBuffEffectCd)
			{
				long buffId2 = item2.BuffId;
				for (int i = 0; i < item2.ListCdRemaining.Count; i++)
				{
					SetBuffEffectCd(buffId2, i, item2.ListCdRemaining[i] * 1000);
				}
			}
		}
		if (fightBuffInfos != null)
		{
			foreach (FightBuffInformation item3 in fightBuffInfos)
			{
				long buffId3 = item3.BuffId;
				long instigatorId2 = item3.InstigatorId;
				int handleId = item3.HandleId;
				long overrideConfigId = 0L;
				if (item3.ConfBuffId != 0L)
				{
					overrideConfigId = item3.ConfBuffId;
				}
				AddBuffRemote(buffId3, handleId, overrideConfigId, new AddBuffParam
				{
					Level = item3.Level,
					InstigatorId = instigatorId2,
					ApplyType = item3.ApplyType,
					Duration = item3.Duration,
					RemainDuration = item3.LeftDuration,
					IsActive = item3.IsActive,
					ServerId = item3.ServerId,
					OuterStackCount = item3.StackCount,
					Reason = "服务器通过通知FightBuffComponent恢复Buff",
					MessageId = MathUtils.Instance.LongToBigInt(item3.MessageId),
					BornBuff = true
				});
				BuffContainer.TryGetValue(handleId, out ActiveBuffInternal value3);
				value3?.SetRemainDuration(item3.LeftDuration);
			}
		}
		RepeatedField<long> needClientApplyBuffIds = val2.NeedClientApplyBuffIds;
		long value4 = MathUtils.Instance.LongToBigInt(val2.NeedClientApplyBuffIdsMessageId);
		if (needClientApplyBuffIds == null)
		{
			return;
		}
		foreach (long item4 in needClientApplyBuffIds)
		{
			AddBuff(item4, new AddBuffParam
			{
				InstigatorId = CreatureDataId,
				Reason = "客户端出生buff",
				PreMessageId = value4
			});
		}
	}

	protected override bool OnClear()
	{
		TriggerMap.Clear();
		List<ActiveBuffInternal> list = new List<ActiveBuffInternal>(BuffContainer.Values);
		PauseLocks.Clear();
		PauseRateLocks.Clear();
		base.OnClear();
		foreach (ActiveBuffInternal item in list)
		{
			item.Destroy();
		}
		return true;
	}

	protected override void OnActivate()
	{
		IActiveBuff[] allBuffs = GetAllBuffs();
		foreach (IActiveBuff buff in allBuffs)
		{
			CreateGameplayCueByBuff(buff);
		}
		CueInited = true;
		InitBornBuff();
	}

	protected override void OnAnyBuffInhibitionChanged(IActiveBuff buff)
	{
		if (CueInited)
		{
			base.OnAnyBuffInhibitionChanged(buff);
		}
	}

	public override bool HasBuffAuthority()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if (CreatureDataComponent != null)
		{
			if ((int)CreatureDataComponent.GetEntityType() == 2)
			{
				BaseDeathComponent? deathComponent = DeathComponent;
				if (deathComponent != null && deathComponent.IsDead())
				{
					goto IL_002a;
				}
			}
			int? num = CreatureDataComponent?.GetSummonerPlayerId();
			return PlayerInfoModel.Instance.GetId() == num;
		}
		goto IL_002a;
		IL_002a:
		return true;
	}

	protected override bool NeedAddBuffOrder(long buffId)
	{
		BuffDefinition buffDefinition = BuffController.Instance.GetBuffDefinition(buffId);
		if (buffDefinition == null)
		{
			return false;
		}
		if (buffDefinition.FormationPolicy == EBuffFormationPolicy.FormationBuff)
		{
			CreatureDataComponent? creatureDataComponent = CreatureDataComponent;
			if (creatureDataComponent != null && creatureDataComponent.IsMonster())
			{
				CreatureDataComponent? creatureDataComponent2 = CreatureDataComponent;
				if (creatureDataComponent2 != null && creatureDataComponent2.GetSummonerPlayerId() == 0)
				{
					return false;
				}
			}
		}
		return true;
	}

	public void AddBuffWithServerId(long buffId, int level, int addTimes, int serverId, string reason)
	{
		if (buffId <= 0)
		{
			return;
		}
		for (int i = 0; i < addTimes; i++)
		{
			int num = AddBuffLocal(buffId, new AddBuffParam
			{
				InstigatorId = CreatureDataId,
				Level = level,
				Duration = -1f,
				ServerId = serverId,
				Reason = reason
			});
			BuffDefinition buffDefinition = BuffController.Instance.GetBuffDefinition(buffId, reason);
			if (num == -1)
			{
				CombatLog instance = CombatLog.Instance;
				Entity entity = ((EntityComponent)this).Entity;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("buffId", buffId);
				buffer[1] = ("serverId", serverId);
				buffer[2] = ("持有者", GetDebugName());
				buffer[3] = ("说明", buffDefinition?.Desc);
				instance.Error(CombatLog.EDebugModule.Buff, entity, "系统buff添加失败", buffer);
			}
		}
	}

	public void RemoveBuffByTagName(string tagName, string? reason = null)
	{
		int tagIdByName = GameplayTagUtils.GetTagIdByName(tagName);
		RemoveBuffByTag(tagIdByName, reason);
	}

	public void RemoveBuffByTag(int? tagId, string? reason = null, long? instigatorId = null, IReadOnlyList<int>? excludeHandles = null)
	{
		if (!tagId.HasValue)
		{
			return;
		}
		if (HasBuffAuthority())
		{
			RemoveBuffByTagLocal(tagId.Value, reason, instigatorId, excludeHandles);
			return;
		}
		OrderRemoveBuffByTagsRequest val = OrderRemoveBuffByTagsRequest.Create();
		val.TagIds.Add(tagId.Value);
		val.InstigatorId = MathUtils.Instance.NumberToLong(instigatorId.GetValueOrDefault());
		CombatNet.Instance.Call((ERequestMessageId)22965, ((EntityComponent)this).Entity, (IMessage)(object)val, (IMessage? msg) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Invalid comparison between Unknown and I4
			OrderRemoveBuffByTagsResponse val2 = (OrderRemoveBuffByTagsResponse)msg;
			if ((int)val2 != 0 && (int)val2.ErrorCode == 700056)
			{
				string nameByTagId = GameplayTagUtils.GetNameByTagId(tagId.Value);
				foreach (ActiveBuffInternal value in BuffContainer.Values)
				{
					if ((excludeHandles == null || !NoLinq.Contains<int>((IEnumerable<int>)excludeHandles, value.Handle)) && value.Config.GrantedTags != null)
					{
						bool flag = false;
						int[] grantedTags = value.Config.GrantedTags;
						for (int i = 0; i < grantedTags.Length; i++)
						{
							if (GameplayTagUtils.IsChildTag(grantedTags[i], tagId.Value))
							{
								flag = true;
								break;
							}
						}
						if (flag)
						{
							RemoveBuffInner(value.Handle, -1, isPrematureRemoval: true, reason ?? ("移除tag " + nameByTagId), null, false, instigatorId);
						}
					}
				}
			}
		});
	}

	public void RemoveAllBuffs(string reason)
	{
		if (HasBuffAuthority())
		{
			foreach (int item in new List<int>(BuffContainer.Keys))
			{
				RemoveBuffByHandle(item, -1, reason);
			}
			return;
		}
		foreach (ActiveBuffInternal value in BuffContainer.Values)
		{
			if (value != null && value.IsValid())
			{
				RemoveBuffOrder(value.Id, -1, reason);
			}
		}
	}

	public void RemoveAllBuffsByInstigator(CharacterBuffComponent instigator, string reason)
	{
		long? num = instigator?.CreatureDataId;
		List<int> list = new List<int>(BuffContainer.Keys);
		if (HasBuffAuthority())
		{
			foreach (int item in list)
			{
				IActiveBuff? buffByHandle = GetBuffByHandle(item);
				if ((buffByHandle != null) ? (buffByHandle.InstigatorId == num) : (!num.HasValue))
				{
					RemoveBuffByHandle(item, -1, reason);
				}
			}
			return;
		}
		foreach (int item2 in list)
		{
			IActiveBuff buffByHandle2 = GetBuffByHandle(item2);
			if ((buffByHandle2 != null) ? (buffByHandle2.InstigatorId == num) : (!num.HasValue))
			{
				RemoveBuffOrder(buffByHandle2.Id, -1, reason);
			}
		}
	}

	public void RemoveAllDurationBuffs(string reason, ERemoveAllBuffsReasonType reasonType = ERemoveAllBuffsReasonType.Death)
	{
		List<int> list = new List<int>();
		foreach (ActiveBuffInternal value in BuffContainer.Values)
		{
			if (value.Config.DurationPolicy != EBuffDurationType.HasDuration)
			{
				continue;
			}
			switch (reasonType)
			{
			case ERemoveAllBuffsReasonType.Death:
				if (value.Config.DeadRemove)
				{
					list.Add(value.Handle);
				}
				break;
			case ERemoveAllBuffsReasonType.Dying:
				if (value.Config.DyingRemove)
				{
					list.Add(value.Handle);
				}
				break;
			}
		}
		foreach (int item in list)
		{
			RemoveBuffByHandle(item, -1, reason);
		}
	}

	public override int? GetBuffLevel(long buffId)
	{
		int? num = ((EntityComponent)this).Entity.GetComponent<RoleGrowComponent>()?.GetSkillLevelByBuffId(buffId);
		if (num.HasValue && num > 0)
		{
			return num;
		}
		int? num2 = ((EntityComponent)this).Entity.GetComponent<CharacterVisionComponent>()?.GetVisionLevelByBuffId(buffId);
		if (num2.HasValue && num2 > 0)
		{
			return num2;
		}
		return null;
	}

	protected override void OnBuffAdded(ActiveBuffInternal buff, int? stackCount, ApplyGEType applyType, long? preMessageId, float? duration, bool? isActive, int serverId, bool fromServer, bool isIterable, bool isServerRequest, string reason)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		if (buff == null)
		{
			return;
		}
		BroadcastAddBuff(buff, applyType, isServerRequest, fromServer, reason);
		BuffDefinition config = buff.Config;
		base.OnBuffAdded(buff, stackCount, applyType, preMessageId, duration, isActive, serverId, fromServer, isIterable, isServerRequest, reason);
		if (config.RemoveBuffWithTags != null && config.RemoveBuffWithTags.Length != 0)
		{
			string reason2 = $"因为buff{buff.Id}(handle={buff.Handle})的RemoveBuffWithTags导致移除";
			int[] removeBuffWithTags = config.RemoveBuffWithTags;
			foreach (int value in removeBuffWithTags)
			{
				if (HasBuffAuthority())
				{
					RemoveBuffByTag(value, reason2);
				}
				TagComponent.RemoveTag(value);
			}
		}
		if (config.RemoveBuffWithTags2 != null && config.RemoveBuffWithTags2.Length != 0 && HasBuffAuthority())
		{
			string reason3 = $"因为buff{buff.Id}(handle={buff.Handle})的RemoveBuffWithTags2导致移除";
			List<int> excludeHandles = new List<int> { buff.Handle };
			int[] removeBuffWithTags = config.RemoveBuffWithTags2;
			foreach (int value2 in removeBuffWithTags)
			{
				RemoveBuffByTag(value2, reason3, null, excludeHandles);
			}
		}
		if (isIterable)
		{
			ShareApplyBuffInner(buff, stackCount, applyType, buff.MessageId, duration, serverId);
		}
	}

	protected virtual void ShareApplyBuffInner(ActiveBuffInternal newBuff, int? outerStackCount, ApplyGEType applyType, long? preMessageId, float? duration, int serverId)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		if (!HasBuffAuthority())
		{
			return;
		}
		long? num = CreatureDataComponent?.GetSummonerId();
		if (!num.HasValue)
		{
			return;
		}
		BuffDefinition config = newBuff.Config;
		if (config != null && config.FormationPolicy == EBuffFormationPolicy.SharedToSummoner)
		{
			EntityHandle? entity = CreatureModel.Instance.GetEntity(num.Value);
			object obj;
			if (entity == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity2 = entity.Entity;
				obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterBuffComponent>() : null);
			}
			CharacterBuffComponent characterBuffComponent = (CharacterBuffComponent)obj;
			if (characterBuffComponent != null)
			{
				long id = newBuff.Id;
				int handle = newBuff.Handle;
				characterBuffComponent.AddBuffLocal(id, new AddBuffParam
				{
					InstigatorId = newBuff.InstigatorId.GetValueOrDefault(),
					Level = newBuff.Level,
					OuterStackCount = outerStackCount,
					ApplyType = applyType,
					PreMessageId = preMessageId,
					Duration = duration,
					ServerId = serverId,
					IsIterable = false,
					Reason = $"因为buff{id}(handle={handle})的队伍共享机制导致的buff添加"
				});
			}
		}
	}

	protected override void OnBuffRemoved(ActiveBuffInternal buff, bool isPrematureRemoval, string? reason, bool? isServerRequest = null, long? preMessageId = null, long? instigatorId = null)
	{
		if (buff != null)
		{
			BroadcastRemoveBuff(buff, isPrematureRemoval, isServerRequest, preMessageId, reason, instigatorId);
			base.OnBuffRemoved(buff, isPrematureRemoval, reason, isServerRequest, preMessageId, instigatorId);
			if (CueInited)
			{
				DestroyGameplayCueByBuff(buff);
			}
		}
	}

	protected override void OnBuffStackIncreased(ActiveBuffInternal buff, int oldStack, int newStack, long? instigatorId, int level, int? outerStackCount, ApplyGEType applyType, long? preMessageId, float? duration, int serverId, bool isIterable, bool isServerOrder, string? reason, EBuffStackDurationOverride stackDurationRefreshPolicy = EBuffStackDurationOverride.Default, EBuffStackPeriodResetOverride stackPeriodResetPolicy = EBuffStackPeriodResetOverride.Default)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (buff != null)
		{
			base.OnBuffStackIncreased(buff, oldStack, newStack, instigatorId, level, outerStackCount, applyType, preMessageId, duration, serverId, isIterable, isServerOrder, reason, stackDurationRefreshPolicy, stackPeriodResetPolicy);
			BroadcastBuffStackChanged(buff, oldStack, newStack, isPrematureRemoval: false, stackDurationRefreshPolicy, stackPeriodResetPolicy, reason, instigatorId);
			if (HasBuffAuthority() & isIterable)
			{
				ShareApplyBuffInner(buff, outerStackCount, applyType, buff.MessageId, duration, serverId);
			}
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

	protected void BroadcastAddBuff(ActiveBuffInternal buff, ApplyGEType applyType, bool isServerRequest, bool fromServer, string reason)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		if (buff.Id < 0 || !NeedBroadcastBuff(buff, fromServer) || (!buff.IsInstantBuff() && buff.Handle < 0))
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
		val.Reason = reason;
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
		if (buff != null && buff.Id >= 0 && NeedBroadcastBuff(buff))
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
			val.Reason = reason ?? "";
			CombatNet.Instance.Send((EPushMessageId)25122, ((EntityComponent)this).Entity, (IMessage)(object)val);
		}
	}

	protected void BroadcastRemoveBuff(ActiveBuffInternal buff, bool isPrematureRemoval, bool? isServerRequest = null, long? preMessageId = null, string? reason = null, long? instigatorId = null)
	{
		if (buff.Id >= 0 && NeedBroadcastBuff(buff))
		{
			RemoveGameplayEffectPush val = RemoveGameplayEffectPush.Create();
			val.Handle = buff.Handle;
			val.EntityId = MathUtils.Instance.NumberToLong(CreatureDataId);
			val.IsPrematureRemoval = isPrematureRemoval;
			val.Reason = reason ?? "";
			val.InstigatorId = MathUtils.Instance.NumberToLong(instigatorId.GetValueOrDefault());
			CombatNet.Instance.Send((EPushMessageId)20960, ((EntityComponent)this).Entity, (IMessage)(object)val, preMessageId, null, isServerRequest);
		}
	}

	protected override void RemoveBuffOrder(long buffId, int stackCount, string? reason, long? instigatorId = null)
	{
		if (buffId <= 0)
		{
			return;
		}
		BuffController.Instance.GetBuffDefinition(buffId, reason);
		OrderRemoveBuffRequest val = OrderRemoveBuffRequest.Create();
		val.Id = MathUtils.Instance.NumberToLong(buffId);
		val.StackCount = stackCount;
		val.Reason = reason ?? "";
		val.InstigatorId = MathUtils.Instance.NumberToLong(instigatorId.GetValueOrDefault());
		WaitRemoveBuffResponse[buffId] = WaitRemoveBuffResponse.GetValueOrDefault(buffId, 0) + 1;
		CombatNet.Instance.Call((ERequestMessageId)27441, ((EntityComponent)this).Entity, (IMessage)(object)val, (IMessage? msg) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Invalid comparison between Unknown and I4
			OrderRemoveBuffResponse val2 = (OrderRemoveBuffResponse)msg;
			int num = WaitRemoveBuffResponse.GetValueOrDefault(buffId, 0) - 1;
			if (num <= 0)
			{
				WaitRemoveBuffResponse.Remove(buffId);
			}
			else
			{
				WaitRemoveBuffResponse[buffId] = num;
			}
			if ((int)val2 != 0 && (int)val2.ErrorCode == 700056)
			{
				ActiveBuffInternal buffById = GetBuffById(buffId);
				if (buffById != null)
				{
					RemoveBuffInner(buffById.Handle, stackCount, isPrematureRemoval: true, reason, null, false, instigatorId);
				}
			}
		});
	}

	protected override void AddBuffOrder(long buffId, AddBuffParam param)
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Expected Obj, but got Unknown
		if (buffId <= 0)
		{
			return;
		}
		PendingAddBuff[buffId] = Time.Instance.Now;
		OrderApplyBuffRequest val = OrderApplyBuffRequest.Create();
		val.Id = MathUtils.Instance.NumberToLong(buffId);
		val.Level = param.Level ?? 1;
		val.StackCount = param.OuterStackCount.GetValueOrDefault();
		val.InstigatorId = MathUtils.Instance.NumberToLong(param.InstigatorId);
		val.ApplyType = param.ApplyType.GetValueOrDefault();
		if (param.Duration.HasValue)
		{
			val.Duration = param.Duration.Value;
		}
		val.ServerId = param.ServerId.GetValueOrDefault();
		val.IsIterable = param.IsIterable ?? true;
		val.Reason = param.Reason ?? "";
		if (param.BulletMessageId.HasValue)
		{
			val.TransferContextId = new TransferContextId
			{
				BulletContextId = MathUtils.Instance.BigIntToLong(param.BulletMessageId.Value)
			};
		}
		CombatNet.Instance.Call((ERequestMessageId)24344, ((EntityComponent)this).Entity, (IMessage)(object)val, (IMessage? msg) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Invalid comparison between Unknown and I4
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Invalid comparison between Unknown and I4
			OrderApplyBuffResponse val2 = (OrderApplyBuffResponse)msg;
			PendingAddBuff.Remove(buffId);
			if ((int)val2 != 0 && (int)val2.ErrorCode == 700056)
			{
				AddBuffInner(buffId, BuffController.Instance.GetBuffDefinition(buffId, param.Reason), param.InstigatorId, param.Level ?? 1, param.OuterStackCount, param.ApplyType.GetValueOrDefault(), param.PreMessageId, null, param.Duration, null, param.ServerId.GetValueOrDefault(), param.Reason, fromServer: false, param.IsIterable ?? true, isServerOrder: false, null, param.BulletMessageId);
			}
			if (((int)val2 == 0 || (int)val2.ErrorCode > 0) && param.InstigatorId != 0L)
			{
				WorldEntity worldEntity = CreatureModel.Instance.GetEntity(param.InstigatorId)?.Entity;
				BuffDefinition buffDefinition = BuffController.Instance.GetBuffDefinition(buffId, param.Reason);
				if (worldEntity != null && buffDefinition != null)
				{
					SceneTeamController.Instance.EmitAbilityEvent<long, Entity, Entity, int, long?>((Entity?)(object)worldEntity, EAbilityEventName.AddBuffFailure, buffId, buffId, ((EntityComponent)this).Entity, (Entity)(object)worldEntity, (param.OuterStackCount.HasValue && param.OuterStackCount > 0) ? param.OuterStackCount.Value : buffDefinition.DefaultStackCount, param.BulletMessageId);
				}
			}
		}, param.PreMessageId);
	}

	protected override void RefreshBuffDurationOrder(long[] buffIds, string? reason)
	{
		RefreshBuffDurationPush val = RefreshBuffDurationPush.Create();
		val.BuffIds.AddRange((IEnumerable<long>)buffIds);
		CombatNet.Instance.Send((EPushMessageId)23990, ((EntityComponent)this).Entity, (IMessage)(object)val);
	}

	public void UpdateSysGrowBuff(Dictionary<EAttributeType, float> growList)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		if (SystemGrowBuffHandle >= 0)
		{
			RemoveBuffByHandleLocal(SystemGrowBuffHandle, -1, "更新系统成长值");
		}
		BuffDefinition buffDefinition = BuffController.Instance.CreateDynamicBuffRef();
		buffDefinition.StackingType = EBuffStackingType.None;
		buffDefinition.DurationPolicy = EBuffDurationType.Infinite;
		buffDefinition.Modifiers = Array.Empty<IBuffModifierData>();
		buffDefinition.Desc = "系统成长buff";
		List<IBuffModifierData> list = new List<IBuffModifierData>();
		foreach (KeyValuePair<EAttributeType, float> grow in growList)
		{
			EAttributeType key = grow.Key;
			float value = grow.Value;
			if (value != 0f)
			{
				list.Add(new BuffModifierData
				{
					AttributeId = key,
					Value1 = new float[1] { value },
					Value2 = new float[1],
					CalculationPolicy = new int[1]
				});
			}
		}
		buffDefinition.Modifiers = list.ToArray();
		SystemGrowBuffHandle = AddBuffInner(-3L, buffDefinition, CreatureDataId, 1, null, (ApplyGEType)0, null, null, ActiveBuffConfigs.USE_INTERNAL_DURATION, null, -1, "更新系统成长值", fromServer: false, isIterable: true, isServerOrder: false, null);
	}

	public int AddAttributeRateModifierLocal(EAttributeType attributeId, float rate, string reason)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (rate == 0f)
		{
			return -1;
		}
		BuffDefinition buffDefinition = BuffController.Instance.CreateDynamicBuffRef();
		buffDefinition.StackingType = EBuffStackingType.None;
		buffDefinition.DurationPolicy = EBuffDurationType.Infinite;
		buffDefinition.Modifiers = new IBuffModifierData[1]
		{
			new BuffModifierData
			{
				AttributeId = attributeId,
				Value1 = new float[1] { rate * 10000f },
				Value2 = new float[1],
				CalculationPolicy = new int[1] { 1 }
			}
		};
		buffDefinition.Desc = reason;
		return AddBuffInner(-3L, buffDefinition, CreatureDataId, 1, null, (ApplyGEType)0, null, null, ActiveBuffConfigs.USE_INTERNAL_DURATION, null, -1, reason, fromServer: false, isIterable: true, isServerOrder: false, null);
	}

	public int AddTagWithReturnHandle(IReadOnlyList<int>? tags, float duration = -1f)
	{
		if (tags == null || tags.Count <= 0)
		{
			return -1;
		}
		BuffDefinition buffDefinition = BuffController.Instance.CreateDynamicBuffRef();
		int[] array = new int[tags.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = tags[i];
		}
		buffDefinition.GrantedTags = array;
		buffDefinition.StackingType = EBuffStackingType.None;
		buffDefinition.DurationPolicy = EBuffDurationType.Infinite;
		if (duration > 0f)
		{
			buffDefinition.DurationPolicy = EBuffDurationType.HasDuration;
			buffDefinition.DurationCalculationPolicy = new int[1];
			buffDefinition.DurationMagnitude = new float[1] { duration };
		}
		buffDefinition.Desc = "AddTagWithReturnHandle";
		return AddBuffInner(-3L, buffDefinition, CreatureDataId, 1, null, (ApplyGEType)0, null, null, duration, null, -1, "添加tag", fromServer: false, isIterable: true, isServerOrder: false, null);
	}

	public override void SetBuffEffectCd(long buffId, int index, float remainCd)
	{
		base.SetBuffEffectCd(buffId, index, remainCd);
		int num = GetBuffById(buffId)?.Handle ?? (-1);
		if (HasBuffAuthority() && num != -1 && (double)remainCd > 10000.0)
		{
			BuffEffectPush val = BuffEffectPush.Create();
			val.HandleId = num;
			val.Index = index;
			CombatNet.Instance.Send((EPushMessageId)17489, ((EntityComponent)this).Entity, (IMessage)(object)val);
		}
	}

	public string GetDebugBuffString(string filterStr = "")
	{
		string text = "";
		List<string> list = new List<string>();
		foreach (Match item in Regex.Matches(filterStr, "[0-9]+"))
		{
			list.Add(item.Value ?? "");
		}
		foreach (ActiveBuffInternal value2 in BuffContainer.Values)
		{
			string text2 = value2.Id.ToString();
			if (list.Count > 0)
			{
				bool flag = false;
				foreach (string item2 in list)
				{
					if (text2.StartsWith(item2))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					continue;
				}
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(57, 9);
			defaultInterpolatedStringHandler.AppendFormatted((value2.Id == -3) ? "系统buff" : ((HasBuffAuthority() ? "RemoteBuff_" : "Buff_") + text2));
			defaultInterpolatedStringHandler.AppendLiteral("(");
			string value;
			if (BuffGarbageSet.Contains(value2.Handle))
			{
				value = "销毁";
			}
			else
			{
				value = (value2.IsActive() ? "激活" : "失效");
			}
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(")  handle: ");
			defaultInterpolatedStringHandler.AppendFormatted(value2.Handle);
			defaultInterpolatedStringHandler.AppendLiteral(",  层数: ");
			defaultInterpolatedStringHandler.AppendFormatted(value2.StackCount);
			defaultInterpolatedStringHandler.AppendLiteral(",  等级: ");
			defaultInterpolatedStringHandler.AppendFormatted(value2.Level);
			defaultInterpolatedStringHandler.AppendLiteral(" \n    施加者: ");
			CharacterActorComponent? instigatorActorComponent = value2.GetInstigatorActorComponent();
			defaultInterpolatedStringHandler.AppendFormatted((instigatorActorComponent != null) ? ((UnrealUObject)instigatorActorComponent.Actor).GetName() : null);
			defaultInterpolatedStringHandler.AppendLiteral(",  时长: ");
			defaultInterpolatedStringHandler.AppendFormatted((value2.Duration < 0f) ? "无限" : $"{value2.GetRemainDuration():F1}/{value2.Duration:F1}");
			defaultInterpolatedStringHandler.AppendLiteral(",  ");
			defaultInterpolatedStringHandler.AppendFormatted((value2.Period > 0f) ? $"周期: {value2.GetRemainPeriod()?.ToString("F1")}/{value2.Period:F1}" : "");
			defaultInterpolatedStringHandler.AppendLiteral("\n    说明: ");
			defaultInterpolatedStringHandler.AppendFormatted(value2.Config?.Desc);
			defaultInterpolatedStringHandler.AppendLiteral("\n");
			string text3 = defaultInterpolatedStringHandler.ToStringAndClear();
			if (value2.Config.GrantedTags != null)
			{
				int[] grantedTags = value2.Config.GrantedTags;
				foreach (int num in grantedTags)
				{
					text3 = text3 + "    +附加标签 " + GameplayTagUtils.GetNameByTagId(num) + "\n";
				}
			}
			foreach (BuffEffect item3 in BuffEffectManager.GetEffectsByHandle(value2.Handle))
			{
				text3 += $"    +持续效果 {item3.GetDebugString()}(cd:{GetBuffEffectCd(value2.Id, item3.Index) / 1000.0:F1}s{GetTargetCdDebugStr(value2.Id, item3.Index)})\n";
			}
			ExtraEffectParameters[] effectInfos = value2.Config.EffectInfos;
			for (int i = 0; i < effectInfos.Length; i++)
			{
				BuffExecution executionEffect = effectInfos[i].ExecutionEffect;
				if (executionEffect != null)
				{
					text3 = text3 + "    +周期效果 " + executionEffect.GetDebugString() + "\n";
				}
			}
			text = text + text3 + "\n";
		}
		return text;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterBuffComponent characterBuffComponent = (CharacterBuffComponent)(object)componentTemplate;
		if (characterBuffComponent.ActorComponent == null)
		{
			ActorComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComponent), "ActorComponent"))
		{
			return false;
		}
		if (characterBuffComponent.AttributeComponent == null)
		{
			AttributeComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AttributeComponent), "AttributeComponent"))
		{
			return false;
		}
		if (characterBuffComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		if (characterBuffComponent.TimeScaleComponent == null)
		{
			TimeScaleComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TimeScaleComponent), "TimeScaleComponent"))
		{
			return false;
		}
		if (characterBuffComponent.CueComponent == null)
		{
			CueComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CueComponent), "CueComponent"))
		{
			return false;
		}
		if (characterBuffComponent.PauseLocks == null)
		{
			PauseLocks = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<string>(PauseLocks), "PauseLocks"))
		{
			return false;
		}
		if (characterBuffComponent.PauseRateLocks != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PauseRateLocks), "PauseRateLocks"))
		{
			return false;
		}
		CueInited = characterBuffComponent.CueInited;
		SystemGrowBuffHandle = characterBuffComponent.SystemGrowBuffHandle;
		return true;
	}
}
