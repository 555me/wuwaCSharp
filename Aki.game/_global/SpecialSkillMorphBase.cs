using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot;
using UnrealEngine;

public abstract class SpecialSkillMorphBase : SpecialSkillBase, IStaticVariableResetter
{
	private static Dictionary<string, HashSet<long>>? _morphResetConfigCache;

	private static Dictionary<string, HashSet<long>>? _morphKeepConfigCache;

	private static Dictionary<string, List<int>>? _morphTagsCache;

	private static Dictionary<string, List<string>>? _morphSubMeshCache;

	private static Dictionary<string, List<long>>? _morphBuffsCache;

	private static Dictionary<string, List<long>>? _morphCueIdsCache;

	private static HashSet<USkeletalMeshComponent>? _tempMeshes;

	protected CharacterActorComponent? ActorComp;

	protected BaseAnimationComponent? AnimComp;

	protected CharacterMorphComponent? MorphComp;

	protected BaseSkillComponent? SkillComp;

	protected CharacterMontageComponent? MontageComp;

	protected BaseBuffComponent? BuffComp;

	protected BaseGameplayCueComponent? CueComp;

	protected BaseTagComponent? TagComp;

	protected RoleQteComponent? RoleQteComp;

	protected ITagTask? GlideStateListener;

	protected List<ITagTask>? ResetMorphTagListeners;

	protected readonly bool IsEnableOptimize = true;

	protected abstract string MorphBuffsConfigKey { get; }

	protected abstract string MorphCueIdConfigKey { get; }

	protected abstract string ResetMorphSkillsConfigKey { get; }

	protected abstract string NotResetMorphSkillsConfigKey { get; }

	protected abstract string ChangeRoleResetMorphTagsConfigKey { get; }

	protected virtual string LogPrefix => GetType().Name;

	static SpecialSkillMorphBase()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_morphResetConfigCache = null;
		_morphKeepConfigCache = null;
		_morphTagsCache = null;
		_morphSubMeshCache = null;
		_morphBuffsCache = null;
		_morphCueIdsCache = null;
		_tempMeshes = null;
	}

	public static void ResetStaticDefaultValue()
	{
		_morphResetConfigCache = null;
		_morphKeepConfigCache = null;
		_morphTagsCache = null;
		_morphSubMeshCache = null;
		_morphBuffsCache = null;
		_morphCueIdsCache = null;
		_tempMeshes = null;
	}

	protected abstract string GetSubMeshConfigKey(EMorphType morphType);

	protected SpecialSkillMorphBase(CharacterSpecialSkillComponent specialSkillComponent)
		: base(specialSkillComponent)
	{
	}

	public override void OnStart()
	{
		Entity entity = ((EntityComponent)SpecialSkillComponent).Entity;
		ActorComp = entity.GetComponent<CharacterActorComponent>();
		AnimComp = entity.GetComponent<BaseAnimationComponent>();
		MorphComp = entity.GetComponent<CharacterMorphComponent>();
		SkillComp = entity.GetComponent<BaseSkillComponent>();
		MontageComp = entity.GetComponent<CharacterMontageComponent>();
		BuffComp = entity.GetComponent<BaseBuffComponent>();
		CueComp = entity.GetComponent<BaseGameplayCueComponent>();
		TagComp = entity.GetComponent<BaseTagComponent>();
		RoleQteComp = entity.GetComponent<RoleQteComponent>();
		SkillComp?.NeedBroadcastSkillBeginEvent(need: true);
		RegisterMorphEvents();
		GetSkillsFromConfig(ref _morphResetConfigCache, ResetMorphSkillsConfigKey);
		GetSkillsFromConfig(ref _morphKeepConfigCache, NotResetMorphSkillsConfigKey);
	}

	public override void OnEnd()
	{
		UnregisterMorphEvents();
		GlideStateListener?.EndTask();
		GlideStateListener = null;
	}

	public override void OnActivate()
	{
		EMorphType? eMorphType = MorphComp?.GetMorphType();
		if (eMorphType.HasValue)
		{
			RefreshNoUpdateMeshes(eMorphType.Value);
		}
	}

	protected void RegisterMorphEvents()
	{
		Entity entity = ((EntityComponent)SpecialSkillComponent).Entity;
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnBeforeChangeRole, OnBeforeChangeRole);
		EventSystem.Instance.Add(EEventName.OnExecuteAfterSetPlotMode, (Action)OnExecuteAfterSetPlotMode);
		EventSystem.Instance.AddWithTarget<int, bool>(entity, EEventName.CharBeforeSkillWithTarget, OnCharBeforeSkill);
		EventSystem.Instance.AddWithTarget<ECharacterActionType>(entity, EEventName.OnBeforeCharActionWithTarget, OnBeforeCharAction);
		EventSystem.Instance.AddWithTarget<ECharMoveState, ECharMoveState>(entity, EEventName.CharOnUnifiedMoveStateChanged, OnCharOnUnifiedMoveStateChanged);
		EventSystem.Instance.AddWithTarget(entity, EEventName.CharOnRoleDeadEnd, OnRoleDeadEnd);
		EventSystem.Instance.AddWithTarget(entity, EEventName.CharOnRevive, OnRoleRevive);
		EventSystem.Instance.AddWithTarget<Entity, EMorphType, EMorphType>(entity, EEventName.OnCharacterMorphTypeChanged, OnCharacterMorphTypeChanged);
		EventSystem.Instance.AddWithTarget<int, int, int, float>(entity, EEventName.OnBeforeSkillSimulateMontage, OnBeforeSkillSimulateMontage);
		GlideStateListener = TagComp?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.滑翔"], OnGlideStateChanged);
		ResetMorphTagListeners = new List<ITagTask>();
		ITagTask tagTask = TagComp?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.正常潜水"], OnDiving);
		if (tagTask != null)
		{
			ResetMorphTagListeners.Add(tagTask);
		}
		foreach (int item in GetTagsFromConfig(ref _morphTagsCache, "ForceResetMorphTags"))
		{
			ITagTask tagTask2 = TagComp?.ListenForTagAddOrRemove(item, OnForceResetTagChanged);
			if (tagTask2 != null)
			{
				ResetMorphTagListeners.Add(tagTask2);
			}
		}
	}

	protected void UnregisterMorphEvents()
	{
		Entity entity = ((EntityComponent)SpecialSkillComponent).Entity;
		EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnBeforeChangeRole, OnBeforeChangeRole);
		EventSystem.Instance.Remove(EEventName.OnExecuteAfterSetPlotMode, (Action)OnExecuteAfterSetPlotMode);
		EventSystem.Instance.RemoveWithTarget<int, bool>(entity, EEventName.CharBeforeSkillWithTarget, OnCharBeforeSkill);
		EventSystem.Instance.RemoveWithTarget<ECharacterActionType>(entity, EEventName.OnBeforeCharActionWithTarget, OnBeforeCharAction);
		EventSystem.Instance.RemoveWithTarget<ECharMoveState, ECharMoveState>(entity, EEventName.CharOnUnifiedMoveStateChanged, OnCharOnUnifiedMoveStateChanged);
		EventSystem.Instance.RemoveWithTarget(entity, EEventName.CharOnRoleDeadEnd, OnRoleDeadEnd);
		EventSystem.Instance.RemoveWithTarget(entity, EEventName.CharOnRevive, OnRoleRevive);
		EventSystem.Instance.RemoveWithTarget<Entity, EMorphType, EMorphType>(entity, EEventName.OnCharacterMorphTypeChanged, OnCharacterMorphTypeChanged);
		EventSystem.Instance.RemoveWithTarget<int, int, int, float>(entity, EEventName.OnBeforeSkillSimulateMontage, OnBeforeSkillSimulateMontage);
		if (EventSystem.Instance.HasWithTarget((object)entity, EEventName.CharBeginSkillFinishedWithTarget, (Delegate)new Action<int>(OnForceResetSkillBeginFinished)))
		{
			EventSystem.Instance.RemoveWithTarget<int>(entity, EEventName.CharBeginSkillFinishedWithTarget, OnForceResetSkillBeginFinished);
		}
		if (ResetMorphTagListeners == null)
		{
			return;
		}
		foreach (ITagTask resetMorphTagListener in ResetMorphTagListeners)
		{
			resetMorphTagListener.EndTask();
		}
		ResetMorphTagListeners = null;
	}

	protected void ResetMorph(bool needAddCue = true)
	{
		CharacterMorphComponent? morphComp = MorphComp;
		if (morphComp == null || !morphComp.IsMorphing())
		{
			return;
		}
		OnBeforeResetMorph();
		foreach (long item in GetMorphBuffsFromConfig(MorphBuffsConfigKey))
		{
			BaseBuffComponent? buffComp = BuffComp;
			if (buffComp != null && buffComp.HasBuff(item))
			{
				BuffComp.RemoveBuff(item, -1, LogPrefix + ".ResetMorph");
			}
		}
		if (!needAddCue)
		{
			return;
		}
		foreach (long item2 in GetMorphCueIdsFromConfig(MorphCueIdConfigKey))
		{
			if (item2 > 0)
			{
				CueComp?.AddCue(item2, new GameplayCueParam
				{
					Instant = true
				});
			}
		}
	}

	protected virtual void OnBeforeResetMorph()
	{
	}

	protected void RefreshNoUpdateMeshes(EMorphType morphType)
	{
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		if (!IsEnableOptimize)
		{
			return;
		}
		TsBaseCharacter tsBaseCharacter = ActorComp?.Actor;
		if (tsBaseCharacter == null || AnimComp == null)
		{
			return;
		}
		if (_tempMeshes == null)
		{
			_tempMeshes = new HashSet<USkeletalMeshComponent>();
		}
		else
		{
			_tempMeshes.Clear();
		}
		List<string> list = new List<string>();
		Dictionary<EMorphType, IMorphData> dictionary = MorphComp?.GetMorphDataMap();
		if (dictionary != null)
		{
			foreach (EMorphType key in dictionary.Keys)
			{
				if (key == morphType)
				{
					continue;
				}
				foreach (string item in GetSubMeshNamesFromConfig(GetSubMeshConfigKey(key)))
				{
					if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
			}
		}
		if (list.Count > 0)
		{
			TArray<UActorComponent> val = ((AActor)tsBaseCharacter).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
			for (int i = 0; i < val.Num(); i++)
			{
				UActorComponent val2 = val.Get(i);
				USkeletalMeshComponent val3 = (USkeletalMeshComponent)(object)((val2 is USkeletalMeshComponent) ? val2 : null);
				string text = ((val3 != null) ? ((UnrealUObject)val3).GetName() : null);
				if (val3 != null && text != null && list.Contains(text))
				{
					_tempMeshes.Add(val3);
				}
			}
		}
		AnimComp.SetNoUpdateMeshes(_tempMeshes);
		_tempMeshes.Clear();
	}

	protected void LogResetMorph(EResetMorphReason reason, params ReadOnlySpan<(string, object?)> extraPairs)
	{
		(string, object) tuple = ("Reason", reason);
		ReadOnlySpan<(string, object)> readOnlySpan = extraPairs;
		int num = 0;
		(string, object)[] array = new (string, object)[1 + readOnlySpan.Length];
		array[num] = tuple;
		num++;
		readOnlySpan.CopyTo(new Span<(string, object)>(array).Slice(num, readOnlySpan.Length));
		num += readOnlySpan.Length;
		ReadOnlySpan<(string, object)> pairs = new ReadOnlySpan<(string, object)>(array);
		CombatLog.Instance.Info(CombatLog.EDebugModule.Skill, ((EntityComponent)SpecialSkillComponent).Entity, "还原形态", pairs);
	}

	protected void OnBeforeChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		RoleQteComponent? roleQteComp = RoleQteComp;
		if (roleQteComp == null || !roleQteComp.IsInQte)
		{
			int? num = ShouldResetMorphOnChangeRole(newEntity, oldEntity);
			if (num.HasValue)
			{
				LogResetMorph(EResetMorphReason.ChangeRole, ("TagId", (object)num.Value));
				ResetMorph();
			}
		}
	}

	protected void OnCharBeforeSkill(int skillId, bool isAutonomousProxy)
	{
		if (ShouldResetMorphBeforeSkill(skillId))
		{
			LogResetMorph(EResetMorphReason.BeforeSkill, ("SkillId", (object)skillId));
			ResetMorph();
		}
	}

	protected void OnBeforeCharAction(ECharacterActionType actionType)
	{
		CharacterMorphComponent? morphComp = MorphComp;
		if (morphComp != null && morphComp.IsMorphing())
		{
			LogResetMorph(EResetMorphReason.BeforeAction, ("ActionType", (object)actionType));
			ResetMorph();
		}
	}

	protected void OnCharOnUnifiedMoveStateChanged(ECharMoveState oldMoveState, ECharMoveState newMoveState)
	{
		CharacterMorphComponent? morphComp = MorphComp;
		if (morphComp != null && morphComp.IsMorphing() && newMoveState == ECharMoveState.NormalSki)
		{
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("OldMoveState", oldMoveState);
			buffer[1] = ("NewMoveState", newMoveState);
			LogResetMorph(EResetMorphReason.MoveStateChanged, buffer);
			ResetMorph();
		}
	}

	protected void OnRoleDeadEnd()
	{
		CharacterMorphComponent? morphComp = MorphComp;
		if (morphComp != null && morphComp.IsMorphing())
		{
			LogResetMorph(EResetMorphReason.RoleDead, default(ReadOnlySpan<(string, object)>));
			ResetMorph(needAddCue: false);
		}
	}

	protected void OnRoleRevive()
	{
		CharacterMorphComponent? morphComp = MorphComp;
		if (morphComp != null && morphComp.IsMorphing())
		{
			LogResetMorph(EResetMorphReason.RoleRevive, default(ReadOnlySpan<(string, object)>));
			ResetMorph(needAddCue: false);
		}
	}

	protected void OnExecuteAfterSetPlotMode()
	{
		if (ShouldResetMorphOnPlotMode())
		{
			LogResetMorph(EResetMorphReason.BeforePlot, default(ReadOnlySpan<(string, object)>));
			ResetMorph();
		}
	}

	protected virtual void OnCharacterMorphTypeChanged(Entity entity, EMorphType newMorphType, EMorphType oldMorphType)
	{
		RefreshNoUpdateMeshes(newMorphType);
	}

	protected void OnBeforeSkillSimulateMontage(int entityId, int skillId, int montageIndex, float startTimeSeconds)
	{
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp == null || !actorComp.IsRoleAndCtrlByMe)
		{
			SyncRemoteSkillMontage(skillId);
		}
	}

	protected void OnGlideStateChanged(int tagId, bool bTagExists)
	{
		if (bTagExists)
		{
			CharacterMorphComponent? morphComp = MorphComp;
			if (morphComp != null && morphComp.IsMorphing() && ((ObjectBase)((EntityComponent)SpecialSkillComponent).Entity).Id == ((ObjectBase)(SceneTeamModel.Instance?.GetCurrentEntity?.Entity?)).Id)
			{
				LogResetMorph(EResetMorphReason.EnterGlide, default(ReadOnlySpan<(string, object)>));
				ResetMorph();
			}
		}
	}

	protected void OnDiving(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			CharacterMorphComponent? morphComp = MorphComp;
			if (morphComp != null && morphComp.IsMorphing())
			{
				SkillComp.StopGroup1Skill("变身期间进潜水");
				LogResetMorph(EResetMorphReason.Diving, default(ReadOnlySpan<(string, object)>));
				ResetMorph();
			}
		}
	}

	protected void OnForceResetTagChanged(int tagId, bool tagExist)
	{
		if (!tagExist)
		{
			return;
		}
		CharacterMorphComponent? morphComp = MorphComp;
		if (morphComp != null && morphComp.IsMorphing())
		{
			BaseSkillComponent? skillComp = SkillComp;
			if (skillComp != null && skillComp.IsCurrentSkillBeginning())
			{
				EventSystem.Instance.AddWithTarget<int>(((EntityComponent)SpecialSkillComponent).Entity, EEventName.CharBeginSkillFinishedWithTarget, OnForceResetSkillBeginFinished);
			}
			else
			{
				DoForceResetMorph(tagId);
			}
		}
	}

	private void DoForceResetMorph(int tagId)
	{
		CharacterMorphComponent? morphComp = MorphComp;
		if (morphComp != null && morphComp.IsMorphing())
		{
			SkillComp?.StopGroup1Skill("强制还原形态Tag触发");
			LogResetMorph(EResetMorphReason.ForceResetTag, ("TagId", (object)tagId));
			ResetMorph();
		}
	}

	private void OnForceResetSkillBeginFinished(int skillId)
	{
		BaseSkillComponent? skillComp = SkillComp;
		if (skillComp == null || !skillComp.IsCurrentSkillBeginning())
		{
			EventSystem.Instance.RemoveWithTarget<int>(((EntityComponent)SpecialSkillComponent).Entity, EEventName.CharBeginSkillFinishedWithTarget, OnForceResetSkillBeginFinished);
			DoForceResetMorph(0);
		}
	}

	protected bool ShouldResetMorphBeforeSkill(int skillId)
	{
		if (SkillComp == null)
		{
			return false;
		}
		SSkillInfo skillInfo = SkillComp.GetSkillInfo(skillId);
		if ((UnrealScriptStructProxy)(object)skillInfo == (UnrealScriptStructProxy)null)
		{
			return false;
		}
		bool flag = false;
		if (IsSkillInConfig(skillId, ResetMorphSkillsConfigKey, ref _morphResetConfigCache))
		{
			flag = true;
		}
		else if (IsSkillInConfig(skillId, NotResetMorphSkillsConfigKey, ref _morphKeepConfigCache))
		{
			flag = false;
		}
		else if (skillInfo.GroupId != 1)
		{
			flag = false;
		}
		else if (SkillComp.HasSkillGenre(skillId, ESkillGenre.探索幻象技10))
		{
			flag = true;
		}
		CharacterMorphComponent? morphComp = MorphComp;
		bool flag2 = morphComp != null && morphComp.IsMorphing() && !flag;
		Skill skill = SkillComp.GetSkill(skillId);
		Entity entity = ((EntityComponent)SkillComp).Entity;
		if (skill != null && skillInfo.MontagePaths.Num() > 0)
		{
			TArray<string> montagePaths = skillInfo.MontagePaths;
			for (int i = 0; i < montagePaths.Num(); i++)
			{
				string name = montagePaths.Get(i);
				UAnimMontage montageByIndex = skill.GetMontageByIndex(i);
				UAnimMontage val = ((!flag2) ? MontageComp?.GetMontageByName(name, includeMorphMontage: false) : MorphComp?.GetMontageByName(name));
				if (montageByIndex != null && val != null && montageByIndex != val)
				{
					skill.SetMontageByIndex(i, val);
					if (entity == null)
					{
					}
				}
				else if (montageByIndex == null && val != null)
				{
					skill.SetMontageByIndex(i, val);
					if (entity == null)
					{
					}
				}
				else if (montageByIndex != null && val == null && flag2)
				{
					flag = true;
					UAnimMontage val2 = MontageComp?.GetMontageByName(name, includeMorphMontage: false);
					if (val2 != null)
					{
						skill.SetMontageByIndex(i, val2);
					}
				}
			}
		}
		return flag;
	}

	protected int? ShouldResetMorphOnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		if (((ObjectBase)(newEntity.Entity?)).Id != ((ObjectBase)((EntityComponent)SpecialSkillComponent).Entity).Id)
		{
			return null;
		}
		CharacterMorphComponent? morphComp = MorphComp;
		if (morphComp == null || !morphComp.IsMorphing())
		{
			return null;
		}
		ECharPositionState? eCharPositionState;
		if (oldEntity == null)
		{
			eCharPositionState = null;
		}
		else
		{
			WorldEntity? entity = oldEntity.Entity;
			eCharPositionState = ((entity == null) ? ((ECharPositionState?)null) : ((Entity)entity).GetComponent<CharacterUnifiedStateComponent>()?.PositionState);
		}
		if (eCharPositionState == ECharPositionState.Ground)
		{
			return null;
		}
		List<int> tagsFromConfig = GetTagsFromConfig(ref _morphTagsCache, ChangeRoleResetMorphTagsConfigKey);
		if (tagsFromConfig.Count > 0)
		{
			object obj;
			if (oldEntity == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity2 = oldEntity.Entity;
				obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseTagComponent>() : null);
			}
			BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
			foreach (int item in tagsFromConfig)
			{
				if (baseTagComponent != null && baseTagComponent.HasTag(item))
				{
					return item;
				}
			}
		}
		return null;
	}

	protected bool ShouldResetMorphOnPlotMode()
	{
		PlotConfig plotConfig = PlotModel.Instance?.PlotConfig;
		if (plotConfig == null)
		{
			return false;
		}
		EPlotLevel? plotLevel = plotConfig.PlotLevel;
		bool shouldSwitchMainRole = plotConfig.ShouldSwitchMainRole;
		if ((!plotLevel.HasValue || plotLevel != EPlotLevel.LevelC) | shouldSwitchMainRole)
		{
			return false;
		}
		if (((ObjectBase)((SceneTeamModel.Instance?.GetCurrentEntity)?.Entity?)).Id != ((ObjectBase)((EntityComponent)SpecialSkillComponent).Entity).Id)
		{
			return false;
		}
		CharacterMorphComponent? morphComp = MorphComp;
		if (morphComp == null || !morphComp.IsMorphing())
		{
			return false;
		}
		return true;
	}

	protected void SyncRemoteSkillMontage(int skillId)
	{
		Skill skill = SkillComp?.GetSkill(skillId);
		SSkillInfo sSkillInfo = skill?.SkillInfo;
		if (skill == null || (UnrealScriptStructProxy)(object)sSkillInfo == (UnrealScriptStructProxy)null)
		{
			return;
		}
		bool flag = MorphComp?.IsMorphing() ?? false;
		if (sSkillInfo.MontagePaths.Num() <= 0)
		{
			return;
		}
		TArray<string> montagePaths = sSkillInfo.MontagePaths;
		for (int i = 0; i < montagePaths.Num(); i++)
		{
			string name = montagePaths.Get(i);
			UAnimMontage montageByIndex = skill.GetMontageByIndex(i);
			UAnimMontage val = ((!flag) ? MontageComp?.GetMontageByName(name, includeMorphMontage: false) : MorphComp?.GetMontageByName(name));
			if ((montageByIndex != null && val != null && montageByIndex != val) || (montageByIndex == null && val != null))
			{
				skill.SetMontageByIndex(i, val);
				BaseSkillComponent? skillComp = SkillComp;
				if (skillComp != null)
				{
					_ = ((EntityComponent)skillComp).Entity;
				}
				else
					_ = null;
			}
		}
	}

	private static HashSet<long> GetSkillsFromConfig(ref Dictionary<string, HashSet<long>>? cache, string? configKey)
	{
		if (string.IsNullOrEmpty(configKey))
		{
			return new HashSet<long>();
		}
		if (cache == null)
		{
			cache = new Dictionary<string, HashSet<long>>();
		}
		if (!cache.TryGetValue(configKey, out HashSet<long> value))
		{
			value = new HashSet<long>();
			IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig(configKey);
			if (intArrayConfig != null)
			{
				foreach (int item in intArrayConfig)
				{
					value.Add(item);
				}
			}
			cache[configKey] = value;
		}
		return value;
	}

	private static bool IsSkillInConfig(int skillId, string? configKey, ref Dictionary<string, HashSet<long>>? cache)
	{
		if (string.IsNullOrEmpty(configKey))
		{
			return false;
		}
		return GetSkillsFromConfig(ref cache, configKey).Contains(skillId);
	}

	private static List<int> GetTagsFromConfig(ref Dictionary<string, List<int>>? cache, string? configKey)
	{
		if (string.IsNullOrEmpty(configKey))
		{
			return new List<int>();
		}
		if (cache == null)
		{
			cache = new Dictionary<string, List<int>>();
		}
		if (!cache.TryGetValue(configKey, out List<int> value))
		{
			value = new List<int>();
			IReadOnlyList<string> stringArrayConfig = ConfigCommonParamById.GetStringArrayConfig(configKey);
			if (stringArrayConfig != null)
			{
				foreach (string item in stringArrayConfig)
				{
					value.Add(GameplayTagUtils.GetTagIdByName(item));
				}
			}
			cache[configKey] = value;
		}
		return value;
	}

	private static List<string> GetSubMeshNamesFromConfig(string? configKey)
	{
		if (string.IsNullOrEmpty(configKey))
		{
			return new List<string>();
		}
		if (_morphSubMeshCache == null)
		{
			_morphSubMeshCache = new Dictionary<string, List<string>>();
		}
		if (!_morphSubMeshCache.TryGetValue(configKey, out List<string> value))
		{
			value = new List<string>();
			IReadOnlyList<string> stringArrayConfig = ConfigCommonParamById.GetStringArrayConfig(configKey);
			if (stringArrayConfig != null)
			{
				value.AddRange(stringArrayConfig);
			}
			_morphSubMeshCache[configKey] = value;
		}
		return value;
	}

	private static List<long> GetMorphBuffsFromConfig(string? configKey)
	{
		if (string.IsNullOrEmpty(configKey))
		{
			return new List<long>();
		}
		if (_morphBuffsCache == null)
		{
			_morphBuffsCache = new Dictionary<string, List<long>>();
		}
		if (!_morphBuffsCache.TryGetValue(configKey, out List<long> value))
		{
			value = new List<long>();
			IReadOnlyList<long> long54ArrayConfig = ConfigCommonParamById.GetLong54ArrayConfig(configKey);
			if (long54ArrayConfig != null)
			{
				value.AddRange(long54ArrayConfig);
			}
			_morphBuffsCache[configKey] = value;
		}
		return value;
	}

	private static List<long> GetMorphCueIdsFromConfig(string? configKey)
	{
		if (string.IsNullOrEmpty(configKey))
		{
			return new List<long>();
		}
		if (_morphCueIdsCache == null)
		{
			_morphCueIdsCache = new Dictionary<string, List<long>>();
		}
		if (!_morphCueIdsCache.TryGetValue(configKey, out List<long> value))
		{
			value = new List<long>();
			IReadOnlyList<long> long54ArrayConfig = ConfigCommonParamById.GetLong54ArrayConfig(configKey);
			if (long54ArrayConfig != null)
			{
				value.AddRange(long54ArrayConfig);
			}
			_morphCueIdsCache[configKey] = value;
		}
		return value;
	}
}
