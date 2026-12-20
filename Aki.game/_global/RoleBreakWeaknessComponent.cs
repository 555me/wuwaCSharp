using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol.Summon;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.World.Model;
using UnrealEngine;

public class RoleBreakWeaknessComponent : EntityComponent
{
	private class BreakWeaknessCandidate
	{
		public required Entity TargetEntity { get; init; }

		public required string TargetSocket { get; init; }

		public required int SkillTargetEntityId { get; init; }
	}

	private const int BREAK_WEAKNESS_DELAY = 5000;

	public const int BREAK_WEAKNESS_BUTTON_CONFIG_ID = 2004;

	[StaticVariableRuleIgnore]
	private static readonly int weaknessTag = GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.弱点机制.弱点状态"];

	[StaticVariableRuleIgnore]
	private static readonly int paralyzedTag = GameplayTagDefine.EGameplayTagId["怪物.common.状态标识.瘫痪中"];

	[StaticVariableRuleIgnore]
	private static readonly int activateButtonTag = GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.弱点机制.激活破弱按钮"];

	[StaticVariableRuleIgnore]
	private static readonly int specialBreakWeaknessTag = GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.弱点机制.特殊破弱"];

	[StaticVariableRuleIgnore]
	private static readonly int[] targetForbiddenTags = new int[4]
	{
		GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.弱点机制.禁止进入弱点状态"],
		GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.无敌.通用无敌"],
		GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.隐身"],
		GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.不被敌方子弹命中"]
	};

	private BaseSkillComponent? SkillComponent;

	private CharacterAbilityComponent? AbilityComponent;

	private BaseTagComponent? TagComponent;

	private bool HasBreakWeaknessSkill;

	private EntityHandle? SummonedEntity;

	private Entity? SummonedEntityListened;

	private TimerHandle? BreakWeaknessTimer;

	private int TargetEntityId;

	private string TargetSocket = "";

	private readonly List<ITagTask> TargetForbiddenTagTasks = new List<ITagTask>();

	private ITagTask? TargetWeaknessTagTask;

	private readonly List<int> HiddenTags = new List<int>();

	private readonly List<int> DisableTags = new List<int>();

	private readonly List<ITagTask> RoleHiddenTagTasks = new List<ITagTask>();

	private readonly List<BreakWeaknessCandidate> BreakWeaknessCandidates = new List<BreakWeaknessCandidate>();

	private Dictionary<int, ITagTask>? ConsumedTargets;

	private readonly Vector TmpSocketLocation = Vector.Create();

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		SkillComponent = ((EntityComponent)this).Entity.GetComponent<BaseSkillComponent>();
		AbilityComponent = ((EntityComponent)this).Entity.GetComponent<CharacterAbilityComponent>();
		TagComponent = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		foreach (int item in SkillComponent.GetAllSkillId())
		{
			if (SkillComponent.HasSkillGenre(item, ESkillGenre.破弱技能13))
			{
				HasBreakWeaknessSkill = true;
				break;
			}
		}
		InitRoleTagConfig();
		if (HasBreakWeaknessSkill)
		{
			BindRoleHiddenTags();
			EventSystem.Instance.AddWithTarget<HitInformation, HitContext>(((EntityComponent)this).Entity, EEventName.CharHitLocal, OnHit);
			EventSystem.Instance.AddWithTarget<Entity, Entity, int, long>(((EntityComponent)this).Entity, EEventName.CharLimitDodge, OnCharLimitDodge);
			EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
			EventSystem.Instance.Add<bool>(EEventName.OnBattleStateChanged, OnBattleStateChanged);
			EventSystem.Instance.Add<int>(EEventName.MonsterBeginBroken, OnMonsterBeginBroken);
			EventSystem.Instance.Add<bool, string>(EEventName.OnSequenceCameraStatus, OnSequenceCameraStatus);
			SummonedEntity = PhantomUtil.GetSummonedEntity(((EntityComponent)this).Entity, (ESummonType)2);
			if (SummonedEntityListened != null)
			{
				EventSystem.Instance.RemoveWithTarget<HitInformation, HitContext>(SummonedEntityListened, EEventName.CharHitLocal, OnHit);
				SummonedEntityListened = null;
			}
			WorldEntity worldEntity = SummonedEntity?.Entity;
			EntityHandle? summonedEntity = SummonedEntity;
			if (summonedEntity != null && summonedEntity.Valid && worldEntity != null)
			{
				SummonedEntityListened = (Entity?)(object)worldEntity;
				EventSystem.Instance.AddWithTarget<HitInformation, HitContext>(SummonedEntityListened, EEventName.CharHitLocal, OnHit);
			}
		}
		return true;
	}

	protected override bool OnEnd()
	{
		if (HasBreakWeaknessSkill)
		{
			EventSystem.Instance.RemoveWithTarget<HitInformation, HitContext>(((EntityComponent)this).Entity, EEventName.CharHitLocal, OnHit);
			EventSystem.Instance.RemoveWithTarget<Entity, Entity, int, long>(((EntityComponent)this).Entity, EEventName.CharLimitDodge, OnCharLimitDodge);
			EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
			EventSystem.Instance.Remove<bool>(EEventName.OnBattleStateChanged, OnBattleStateChanged);
			EventSystem.Instance.Remove<int>(EEventName.MonsterBeginBroken, OnMonsterBeginBroken);
			EventSystem.Instance.Remove<bool, string>(EEventName.OnSequenceCameraStatus, OnSequenceCameraStatus);
			if (SummonedEntityListened != null)
			{
				EventSystem.Instance.RemoveWithTarget<HitInformation, HitContext>(SummonedEntityListened, EEventName.CharHitLocal, OnHit);
				SummonedEntityListened = null;
			}
		}
		UnbindRoleHiddenTags();
		ClearConsumedTargets();
		EndTask();
		return true;
	}

	protected override void OnTick(float delta)
	{
		if (BreakWeaknessCandidates.Count != 0)
		{
			BreakWeaknessCandidate[] candidates = BreakWeaknessCandidates.ToArray();
			BreakWeaknessCandidates.Clear();
			BreakWeaknessCandidate breakWeaknessSkillTargetCandidate = GetBreakWeaknessSkillTargetCandidate(candidates);
			TryStartBreakWeaknessTask(breakWeaknessSkillTargetCandidate ?? GetFirstValidBreakWeaknessCandidate(candidates));
		}
	}

	private void OnHit(HitInformation hitData, HitContext _)
	{
		Entity target = hitData.Target;
		CheckBreakWeakness(target, hitData);
	}

	private void OnCharLimitDodge(Entity attacker, Entity victim, int skillId, long bulletId)
	{
		CheckBreakWeakness(attacker);
	}

	private void CheckBreakWeakness(Entity? targetEntity = null, HitInformation? hitData = null)
	{
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		if (HasHiddenTag())
		{
			EndTask();
		}
		else
		{
			if (SceneTeamModel.Instance.GetTeamItem(((ObjectBase)((EntityComponent)this).Entity).Id, new GetTeamItemOptions
			{
				ParamType = ETeamParamType.EntityId
			})?.IsControl() != true || !IsValidBreakWeaknessTarget(targetEntity))
			{
				return;
			}
			IReadOnlyList<ESkillGenre> readOnlyList = (SkillComponent?.CurrentSkill)?.SkillGenres;
			bool flag = false;
			if (readOnlyList != null)
			{
				for (int i = 0; i < readOnlyList.Count; i++)
				{
					if (readOnlyList[i] == ESkillGenre.破弱技能13)
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				return;
			}
			if (hitData != null)
			{
				long damageId = hitData.DamageId;
				Nullable damageConfigById = DamageModel.Instance.GetDamageConfigById(damageId);
				int? num;
				if (!damageConfigById.HasValue)
				{
					num = null;
				}
				else
				{
					Damage valueOrDefault = damageConfigById.GetValueOrDefault();
					num = valueOrDefault.WeaknessLvl(0);
				}
				int? num2 = num;
				if (!num2.HasValue || num2 == 0)
				{
					return;
				}
			}
			int valueOrDefault2 = (((ObjectBase)(SkillComponent?.SkillTarget?.Entity?)).Id).GetValueOrDefault();
			BaseTagComponent? tagComponent = TagComponent;
			if (tagComponent == null || !tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.方向状态.注视方向"]) || ((ObjectBase)targetEntity).Id == valueOrDefault2)
			{
				string breakWeaknessTargetSocket = GetBreakWeaknessTargetSocket(targetEntity, valueOrDefault2, hitData);
				BreakWeaknessCandidates.Add(new BreakWeaknessCandidate
				{
					TargetEntity = targetEntity,
					TargetSocket = breakWeaknessTargetSocket,
					SkillTargetEntityId = valueOrDefault2
				});
			}
		}
	}

	private BreakWeaknessCandidate? GetBreakWeaknessSkillTargetCandidate(IReadOnlyList<BreakWeaknessCandidate> candidates)
	{
		foreach (BreakWeaknessCandidate candidate in candidates)
		{
			if (candidate.SkillTargetEntityId != 0 && ((ObjectBase)candidate.TargetEntity).Id == candidate.SkillTargetEntityId && IsValidBreakWeaknessTarget(candidate.TargetEntity))
			{
				return candidate;
			}
		}
		return null;
	}

	private BreakWeaknessCandidate? GetFirstValidBreakWeaknessCandidate(IReadOnlyList<BreakWeaknessCandidate> candidates)
	{
		foreach (BreakWeaknessCandidate candidate in candidates)
		{
			if (IsValidBreakWeaknessTarget(candidate.TargetEntity))
			{
				return candidate;
			}
		}
		return null;
	}

	private void TryStartBreakWeaknessTask(BreakWeaknessCandidate? candidate)
	{
		if (candidate == null || SceneTeamModel.Instance.GetCurrentEntity?.Id != ((ObjectBase)((EntityComponent)this).Entity).Id)
		{
			return;
		}
		Entity targetEntity = candidate.TargetEntity;
		string targetSocket = candidate.TargetSocket;
		if (TargetEntityId == ((ObjectBase)targetEntity).Id)
		{
			if (TargetSocket != targetSocket)
			{
				TargetSocket = targetSocket;
				targetEntity.GetComponent<MonsterWeaknessComponent>()?.UpdateTargetSocket(TargetSocket);
			}
			DestroyTimer();
			SetTimer();
		}
		else
		{
			if (TargetEntityId != 0)
			{
				EndTask();
			}
			StartTask(targetEntity, targetSocket);
		}
	}

	private void SetTimer()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		BreakWeaknessTimer = TimerSystem.FlowTimeInstance.Delay((TTimerAction)((float _) =>
		{
			EndTask();
		}), 5000f, (Stat)null, (string)null, true, 1f);
	}

	private bool DestroyTimer()
	{
		if (TimerSystem.FlowTimeInstance.Has(BreakWeaknessTimer))
		{
			TimerSystem.FlowTimeInstance.Remove(BreakWeaknessTimer);
			BreakWeaknessTimer = null;
			return true;
		}
		return false;
	}

	private void OnBattleStateChanged(bool inFight)
	{
		if (!inFight)
		{
			EndTask();
		}
	}

	private string GetBreakWeaknessTargetSocket(Entity? targetEntity, int skillTargetEntityId, HitInformation? hitData = null)
	{
		if (targetEntity != null && ((ObjectBase)targetEntity).Id == skillTargetEntityId)
		{
			return SkillComponent?.SkillTargetSocket ?? "";
		}
		return GetNearestLockOnSocket(targetEntity, hitData);
	}

	private string GetNearestLockOnSocket(Entity? targetEntity, HitInformation? hitData = null)
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		if (targetEntity == null || hitData == null)
		{
			return "";
		}
		CharacterActorComponent component = targetEntity.GetComponent<CharacterActorComponent>();
		if (component == null || component.LockOnParts.Count == 0)
		{
			return "";
		}
		CharacterPartComponent component2 = targetEntity.GetComponent<CharacterPartComponent>();
		CharacterSkillComponent component3 = targetEntity.GetComponent<CharacterSkillComponent>();
		double num = double.MaxValue;
		string result = "";
		foreach (LockOnPart value2 in component.LockOnParts.Values)
		{
			if ((!value2.SoftLockValid && !value2.HardLockValid) || (component3 != null && component3.IgnoreSocketName.Contains(value2.BoneNameString)))
			{
				continue;
			}
			if (component2 != null && !string.IsNullOrEmpty(value2.EnablePartName))
			{
				CharacterPart valueOrDefault = component2.PartMapByBone.GetValueOrDefault(value2.EnablePartName);
				if (valueOrDefault != null && !valueOrDefault.Active)
				{
					continue;
				}
			}
			Nullable targetSocketTransform = SkillUtils.GetTargetSocketTransform(targetEntity, value2.BoneNameString, (ERelativeTransformSpace)0, "破弱按钮", ESocketTransformDefault.BaseActor);
			if (targetSocketTransform.HasValue)
			{
				Vector tmpSocketLocation = TmpSocketLocation;
				FTransformDouble value = targetSocketTransform.Value;
				FVectorDouble location = value.GetLocation();
				tmpSocketLocation.FromUeVector(ref location);
				double num2 = Vector.DistSquared(hitData.HitPosition, TmpSocketLocation);
				if (num2 < num)
				{
					num = num2;
					result = value2.BoneNameString;
				}
			}
		}
		return result;
	}

	private int GetActiveBreakWeaknessTag()
	{
		return weaknessTag;
	}

	private bool IsValidBreakWeaknessTarget(Entity? targetEntity)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		BaseTagComponent baseTagComponent = ((targetEntity != null) ? targetEntity.GetComponent<BaseTagComponent>() : null);
		if (targetEntity == null || baseTagComponent == null || !baseTagComponent.HasTag(GetActiveBreakWeaknessTag()))
		{
			return false;
		}
		int[] array = targetForbiddenTags;
		foreach (int tagId in array)
		{
			if (baseTagComponent.HasTag(tagId))
			{
				return false;
			}
		}
		CreatureDataComponent component = targetEntity.GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			return true;
		}
		return component.GetMonsterMatchType() != (Nullable)0;
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		if ((object)oldEntity?.Entity != ((EntityComponent)this).Entity)
		{
			return;
		}
		WorldEntity? entity = newEntity.Entity;
		RoleBreakWeaknessComponent roleBreakWeaknessComponent = ((entity != null) ? ((Entity)entity).GetComponent<RoleBreakWeaknessComponent>() : null);
		if (ConsumedTargets != null && ConsumedTargets.Count > 0)
		{
			roleBreakWeaknessComponent?.InheritConsumedTargets(new List<int>(ConsumedTargets.Keys));
			ClearConsumedTargets();
		}
		if (TargetEntityId != 0)
		{
			int targetEntityId = TargetEntityId;
			string targetSocket = TargetSocket;
			EndTask(hideButton: false);
			if (roleBreakWeaknessComponent == null || !roleBreakWeaknessComponent.TakeOverTaskAfterRoleSwitch(targetEntityId, targetSocket))
			{
				Entity val = EntitySystem.Instance.Get(targetEntityId);
				((val != null) ? val.GetComponent<MonsterWeaknessComponent>() : null)?.HideWeaknessButton();
			}
		}
	}

	private bool TakeOverTaskAfterRoleSwitch(int targetEntityId, string targetSocket)
	{
		if (!HasBreakWeaknessSkill || HasHiddenTag())
		{
			return false;
		}
		Entity val = EntitySystem.Instance.Get(targetEntityId);
		if (val == null || !IsValidBreakWeaknessTarget(val))
		{
			return false;
		}
		if (TargetEntityId != 0 && TargetEntityId != targetEntityId)
		{
			EndTask();
		}
		StartTask(val, targetSocket, showButton: false);
		return true;
	}

	public int GetBreakWeaknessTargetEntityId()
	{
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent == null || !tagComponent.HasTag(activateButtonTag))
		{
			return 0;
		}
		return TargetEntityId;
	}

	private void StartTask(Entity targetEntity, string targetSocket, bool showButton = true)
	{
		TargetEntityId = ((ObjectBase)targetEntity).Id;
		TargetSocket = targetSocket;
		BindTargetStatusTags(targetEntity);
		if (showButton)
		{
			targetEntity.GetComponent<MonsterWeaknessComponent>()?.ShowWeaknessButton(TargetSocket);
		}
		TagComponent?.AddTag(activateButtonTag);
		SetTimer();
	}

	private void EndTask(bool hideButton = true)
	{
		BreakWeaknessCandidates.Clear();
		UnbindTargetStatusTags();
		if (TargetEntityId != 0)
		{
			DestroyTimer();
			if (hideButton)
			{
				Entity val = EntitySystem.Instance.Get(TargetEntityId);
				((val != null) ? val.GetComponent<MonsterWeaknessComponent>() : null)?.HideWeaknessButton();
			}
			TagComponent?.RemoveTag(activateButtonTag);
			TargetEntityId = 0;
			TargetSocket = "";
		}
	}

	private void BindTagTasks(BaseTagComponent tagComp, IReadOnlyList<int> tags, List<ITagTask> tasks, BaseTagComponent.TTagSwitchedCallback callback)
	{
		foreach (int tag in tags)
		{
			ITagTask tagTask = tagComp.ListenForTagAddOrRemove(tag, callback);
			if (tagTask != null)
			{
				tasks.Add(tagTask);
			}
		}
	}

	private void UnbindTagTasks(List<ITagTask> tasks)
	{
		if (tasks.Count == 0)
		{
			return;
		}
		foreach (ITagTask task in tasks)
		{
			task.EndTask();
		}
		tasks.Clear();
	}

	private void BindTargetStatusTags(Entity targetEntity)
	{
		UnbindTargetStatusTags();
		BaseTagComponent component = targetEntity.GetComponent<BaseTagComponent>();
		if (component != null)
		{
			BindTagTasks(component, targetForbiddenTags, TargetForbiddenTagTasks, OnTargetForbiddenTagChange);
			TargetWeaknessTagTask = component.ListenForTagAddOrRemove(GetActiveBreakWeaknessTag(), OnTargetWeaknessTagChange);
		}
	}

	private void UnbindTargetStatusTags()
	{
		UnbindTagTasks(TargetForbiddenTagTasks);
		if (TargetWeaknessTagTask != null)
		{
			TargetWeaknessTagTask.EndTask();
			TargetWeaknessTagTask = null;
		}
	}

	private void OnTargetForbiddenTagChange(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			EndTask();
		}
	}

	private void OnTargetWeaknessTagChange(int tagId, bool tagExist)
	{
		if (!tagExist)
		{
			EndTask();
		}
	}

	private void InitRoleTagConfig()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		HiddenTags.Clear();
		DisableTags.Clear();
		Nullable behaviorCommonButtonConfig = SkillButtonConfig.Instance.GetBehaviorCommonButtonConfig(2004);
		if (behaviorCommonButtonConfig.HasValue)
		{
			List<int> hiddenTags = HiddenTags;
			BehaviorCommonButton value = behaviorCommonButtonConfig.Value;
			hiddenTags.AddRange(value.HiddenTags());
			List<int> disableTags = DisableTags;
			value = behaviorCommonButtonConfig.Value;
			disableTags.AddRange(value.DisableTags());
		}
	}

	private bool HasHiddenTag()
	{
		return TagComponent?.HasAnyTag(HiddenTags) ?? false;
	}

	private bool HasDisableTag()
	{
		return TagComponent?.HasAnyTag(DisableTags) ?? false;
	}

	private int? GetSpecialBreakWeaknessChildTag()
	{
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent == null || !tagComponent.HasTag(specialBreakWeaknessTag))
		{
			return null;
		}
		foreach (int allExactTag in TagComponent.TagContainer.GetAllExactTags())
		{
			if (allExactTag != specialBreakWeaknessTag && GameplayTagUtils.IsChildTag(allExactTag, specialBreakWeaknessTag))
			{
				return allExactTag;
			}
		}
		return null;
	}

	private void BindRoleHiddenTags()
	{
		UnbindRoleHiddenTags();
		if (TagComponent != null && HiddenTags.Count != 0)
		{
			BindTagTasks(TagComponent, HiddenTags, RoleHiddenTagTasks, OnRoleHiddenTagChange);
		}
	}

	private void UnbindRoleHiddenTags()
	{
		UnbindTagTasks(RoleHiddenTagTasks);
	}

	private void OnRoleHiddenTagChange(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			EndTask();
		}
	}

	private void OnMonsterBeginBroken(int entityId)
	{
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected Obj, but got Unknown
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		if (entityId != TargetEntityId)
		{
			return;
		}
		if (!HasBreakWeaknessSkill)
		{
			Log.Instance.Info((ELogModule)35, (ELogAuthor)17, "破弱技能不存在，不往下执行", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!InputFunctionCommon.CanResponseInput(((EntityComponent)this).Entity))
		{
			Log.Instance.Info((ELogModule)35, (ELogAuthor)17, "破弱 玩家当前不能响应输入，不往下执行", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (HasDisableTag())
		{
			Log.Instance.Info((ELogModule)35, (ELogAuthor)17, "破弱 玩家有禁止使用的Tag，不往下执行", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Entity val = EntitySystem.Instance.Get(TargetEntityId);
		if (val == null)
		{
			Log.Instance.Info((ELogModule)35, (ELogAuthor)17, "破弱目标不存在，不往下执行", default(ReadOnlySpan<(string, object)>));
			EndTask();
			return;
		}
		int? specialBreakWeaknessChildTag = GetSpecialBreakWeaknessChildTag();
		if (specialBreakWeaknessChildTag.HasValue)
		{
			Log.Instance.Info((ELogModule)35, (ELogAuthor)17, "存在特殊破弱Tag,走发送游戏事件逻辑", default(ReadOnlySpan<(string, object)>));
			AActor target = val.GetComponent<BaseActorComponent>()?.Owner;
			FGameplayEventData val2 = new FGameplayEventData();
			val2.Target = target;
			AbilityComponent.SendGameplayEventToActor(GameplayTagUtils.GetGameplayTagById(specialBreakWeaknessChildTag.Value).Value, val2);
			LockTargetUntilParalyzedRefresh(val);
			EndTask();
		}
		else
		{
			Log.Instance.Info((ELogModule)35, (ELogAuthor)17, "发送破弱触发器事件", default(ReadOnlySpan<(string, object)>));
			SceneTeamController.Instance.EmitEvent<Entity, Entity, string>(((EntityComponent)this).Entity, EEventName.TriggerBreakWeakness, ((EntityComponent)this).Entity, val, TargetSocket);
			LockTargetUntilParalyzedRefresh(val);
			EndTask();
		}
	}

	private void OnSequenceCameraStatus(bool status, string cameraName)
	{
		if (!(cameraName != "MainCamera") && status)
		{
			EndTask();
		}
	}

	private void LockTargetUntilParalyzedRefresh(Entity targetEntity)
	{
		BaseTagComponent component = targetEntity.GetComponent<BaseTagComponent>();
		if (component == null || !component.HasTag(paralyzedTag))
		{
			return;
		}
		if (ConsumedTargets == null)
		{
			ConsumedTargets = new Dictionary<int, ITagTask>();
		}
		else if (ConsumedTargets.ContainsKey(((ObjectBase)targetEntity).Id))
		{
			return;
		}
		int entityId = ((ObjectBase)targetEntity).Id;
		ITagTask task = null;
		task = component.ListenForTagAddOrRemove(paralyzedTag, (int tagId, bool tagExist) =>
		{
			if (!tagExist)
			{
				ConsumedTargets?.Remove(entityId);
				task?.EndTask();
			}
		});
		if (task != null)
		{
			ConsumedTargets.Add(entityId, task);
		}
	}

	private void InheritConsumedTargets(IReadOnlyList<int> entityIds)
	{
		if (entityIds.Count == 0)
		{
			return;
		}
		foreach (int entityId in entityIds)
		{
			Entity val = EntitySystem.Instance.Get(entityId);
			if (val != null)
			{
				LockTargetUntilParalyzedRefresh(val);
			}
		}
	}

	private void ClearConsumedTargets()
	{
		if (ConsumedTargets == null)
		{
			return;
		}
		foreach (ITagTask value in ConsumedTargets.Values)
		{
			value.EndTask();
		}
		ConsumedTargets.Clear();
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		RoleBreakWeaknessComponent roleBreakWeaknessComponent = (RoleBreakWeaknessComponent)(object)componentTemplate;
		if (roleBreakWeaknessComponent.SkillComponent == null)
		{
			SkillComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillComponent), "SkillComponent"))
		{
			return false;
		}
		if (roleBreakWeaknessComponent.AbilityComponent == null)
		{
			AbilityComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AbilityComponent), "AbilityComponent"))
		{
			return false;
		}
		if (roleBreakWeaknessComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		HasBreakWeaknessSkill = roleBreakWeaknessComponent.HasBreakWeaknessSkill;
		if (roleBreakWeaknessComponent.SummonedEntity == null)
		{
			SummonedEntity = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SummonedEntity), "SummonedEntity"))
		{
			return false;
		}
		if (roleBreakWeaknessComponent.SummonedEntityListened == null)
		{
			SummonedEntityListened = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SummonedEntityListened), "SummonedEntityListened"))
		{
			return false;
		}
		if (roleBreakWeaknessComponent.BreakWeaknessTimer == null)
		{
			BreakWeaknessTimer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BreakWeaknessTimer), "BreakWeaknessTimer"))
		{
			return false;
		}
		TargetEntityId = roleBreakWeaknessComponent.TargetEntityId;
		TargetSocket = roleBreakWeaknessComponent.TargetSocket;
		if (roleBreakWeaknessComponent.TargetForbiddenTagTasks != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TargetForbiddenTagTasks), "TargetForbiddenTagTasks"))
		{
			return false;
		}
		if (roleBreakWeaknessComponent.TargetWeaknessTagTask == null)
		{
			TargetWeaknessTagTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TargetWeaknessTagTask), "TargetWeaknessTagTask"))
		{
			return false;
		}
		if (roleBreakWeaknessComponent.HiddenTags != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HiddenTags), "HiddenTags"))
		{
			return false;
		}
		if (roleBreakWeaknessComponent.DisableTags != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DisableTags), "DisableTags"))
		{
			return false;
		}
		if (roleBreakWeaknessComponent.RoleHiddenTagTasks != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RoleHiddenTagTasks), "RoleHiddenTagTasks"))
		{
			return false;
		}
		if (roleBreakWeaknessComponent.BreakWeaknessCandidates != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BreakWeaknessCandidates), "BreakWeaknessCandidates"))
		{
			return false;
		}
		if (roleBreakWeaknessComponent.ConsumedTargets == null)
		{
			ConsumedTargets = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ConsumedTargets), "ConsumedTargets"))
		{
			return false;
		}
		if (roleBreakWeaknessComponent.TmpSocketLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpSocketLocation), "TmpSocketLocation"))
		{
			return false;
		}
		return true;
	}
}
