using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Abilities.GA;
using AkiClient.Game.Aki.Core.Fight;
using CSharpScript.Game.AI.StateMachine;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.CombatMessage;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.Utils;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;
using UnrealEngine.Extension;

public class BaseSkillComponent : EntityComponent, ISkillTableChangeListener
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBeginSkillAsync_003Ed__183 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ISkillParam skillParam;

		public BaseSkillComponent _003C_003E4__this;

		public int skillId;

		private bool _003Cresult_003E5__2;

		private Awaiter<Skill?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BaseSkillComponent baseSkillComponent = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<Skill> val;
				if (num != 0)
				{
					if (skillParam == null)
					{
						skillParam = new SkillParam();
					}
					_003Cresult_003E5__2 = false;
					val = baseSkillComponent.TryGetSkillAsync(skillId, skillParam).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Skill>, _003CBeginSkillAsync_003Ed__183>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val.GetResult() != null)
				{
					skillParam.IsAsync = true;
					_003Cresult_003E5__2 = baseSkillComponent.BeginSkill(skillId, skillParam);
				}
				else if (((EntityComponent)baseSkillComponent).Valid)
				{
					CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, ((EntityComponent)baseSkillComponent).Entity, "BeginSkill使用了不存在的技能", ("技能Id", (object)skillId));
				}
				result = _003Cresult_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CTryGetSkillAsync_003Ed__181 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Skill> _003C_003Et__builder;

		public BaseSkillComponent _003C_003E4__this;

		public int skillId;

		public ISkillParam skillParam;

		private Awaiter<ELoadResultType> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BaseSkillComponent baseSkillComponent = _003C_003E4__this;
			Skill result2;
			try
			{
				Awaiter<ELoadResultType> val;
				if (num != 0)
				{
					if ((baseSkillComponent.LoadedSkills.ContainsKey(skillId) || !PreloadSetting.UseNewPreload) && !baseSkillComponent.DtSkillDebugMode)
					{
						goto IL_0221;
					}
					val = baseSkillComponent.PreloadComponent.LoadSkillAsync(skillId, (EResourceLoadPriority)105).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ELoadResultType>, _003CTryGetSkillAsync_003Ed__181>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ELoadResultType result = val.GetResult();
				if (!((EntityComponent)baseSkillComponent).Valid)
				{
					result2 = null;
				}
				else if (result != ELoadResultType.Done)
				{
					CombatLog instance = CombatLog.Instance;
					Entity entity = ((EntityComponent)baseSkillComponent).Entity;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("技能Id", skillId);
					buffer[1] = ("loadResult", result);
					buffer[2] = ("reason", skillParam?.Reason);
					instance.Error(CombatLog.EDebugModule.Skill, entity, "TryGetSkillAsync 没有预加载数据", buffer);
					result2 = null;
				}
				else
				{
					SSkillInfo skillInfo = baseSkillComponent.GetSkillInfo(skillId);
					if (!((UnrealScriptStructProxy)(object)skillInfo == (UnrealScriptStructProxy)null))
					{
						baseSkillComponent.GiveSkillInternal(skillId, skillInfo);
						Entity entity2 = ((EntityComponent)baseSkillComponent).Entity;
						_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
						buffer2[0] = ("技能Id", skillId);
						buffer2[1] = ("技能名", ((object)skillInfo.SkillName/*cast due to constrained. prefix*/).ToString());
						buffer2[2] = ("reason", skillParam?.Reason);
						SkillUtils.Log(CombatLog.ELogType.Info, ESkillLogType.Skill, entity2, "TryGetSkillAsync done", buffer2);
						goto IL_0221;
					}
					result2 = null;
				}
				goto end_IL_000e;
				IL_0221:
				result2 = ((!baseSkillComponent.LoadedSkills.TryGetValue(skillId, out Skill value)) ? null : value);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StaticVariableRuleIgnore]
	private static readonly Stat StatBeginSkill = Stat.Create("BeginSkill", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatBeginSkill1 = Stat.Create("BeginSkill1 CheckSkillCanUse", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatBeginSkill2 = Stat.Create("BeginSkill2 InterruptSkill", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatBeginSkill3 = Stat.Create("BeginSkill3 StateMachine", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatBeginSkill4 = Stat.Create("BeginSkill4 SelectTarget", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatBeginSkill5 = Stat.Create("BeginSkill5 ActiveSkill", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatBeginSkill6 = Stat.Create("BeginSkill6 EmitSkillBegin", "", "");

	private readonly Dictionary<long, Stat> StatBeginSkillMap = new Dictionary<long, Stat>();

	[StaticVariableRuleIgnore]
	private static readonly Stat StatDoSkillBegin = Stat.Create("DoSkillBegin", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatDoSkillBegin1 = Stat.Create("DoSkillBegin1 NetSend", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatDoSkillBegin2 = Stat.Create("DoSkillBegin2 SkillBehaviorStart", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatDoSkillBegin3 = Stat.Create("DoSkillBegin3 CD&Cost", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatDoSkillBegin4 = Stat.Create("DoSkillBegin4 Buff&Tag", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatRequestEndSkill = Stat.Create("RequestEndSkill", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatDoSkillEnd = Stat.Create("DoSkillEnd", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatDoSkillEnd1 = Stat.Create("DoSkillEnd1 SkillBehaviorEnd", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatDoSkillEnd2 = Stat.Create("DoSkillEnd2 RestoreSkillInfoStaff", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatDoSkillEnd3 = Stat.Create("DoSkillEnd3 RestoreMoveState", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatDoSkillEnd4 = Stat.Create("DoSkillEnd4 NetSend", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatDoSkillEnd5 = Stat.Create("DoSkillEnd5 EmitSkillEnd", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatDoSkillEnd6 = Stat.Create("DoSkillEnd6 CodeSkillEnd", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat OnSkillIdsChangedStat = Stat.Create("BaseSkillComponent.OnSkillIdsChanged", "", "");

	private static readonly int interruptTag = GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.可被技能打断"];

	private bool IsLoaded;

	private bool IsAutonomousProxy;

	public readonly Dictionary<int, Skill> LoadedSkills = new Dictionary<int, Skill>();

	private readonly Dictionary<int, UDataTable> LoadedSkillSources = new Dictionary<int, UDataTable>();

	private readonly HashSet<int> PendingReloadSkillIds = new HashSet<int>();

	private readonly List<ISkillTableChangeListener> ExternalSkillTableListeners = new List<ISkillTableChangeListener>();

	private readonly Dictionary<int, List<Skill>> ActivatedSkillGroup = new Dictionary<int, List<Skill>>();

	private readonly HashSet<int> SkillLock = new HashSet<int>();

	private bool InterruptSkillScopeLock;

	public readonly List<int> StartOnGivenList = new List<int>();

	private readonly List<ISkillParam> SkillWaitingBeginList = new List<ISkillParam>();

	private readonly HashSet<ISkillBeginReplacer> SkillBeginReplacerSet = new HashSet<ISkillBeginReplacer>();

	private Skill? ContextSkillForAbility;

	private FightDataTableCollection? FightTables;

	private readonly Dictionary<string, int> SkillNameToIdMap = new Dictionary<string, int>();

	private bool DtSkillDebugMode;

	public UDataTable? DtKuroBulletInfo;

	private CreatureDataComponent? CreatureDataComp;

	private BaseAttributeComponent? AttrComp;

	protected BaseTagComponent? TagComp;

	protected CharacterBuffComponent? BuffComp;

	protected BaseAbilityComponent? AbilityComp;

	protected BaseActorComponent? ActorComp;

	private BaseFrozenComponent? FrozenComp;

	protected BaseLockOnComponent? LockOnComp;

	private RoleGrowComponent? RoleGrowComp;

	private CharacterAiComponent? AiComp;

	private PawnTimeScaleComponent? TimeScaleComp;

	private CharacterSkillCdComponent? SkillCdComp;

	public CharacterFightStateComponent? FightStateComp;

	public CharacterStateMachineNewComponent? StateMachineComp;

	public BaseMontageComponent? MontageComp;

	private RolePreloadComponent? PreloadComponent;

	private BaseAnimationComponent? AnimationComponent;

	private CharacterSpecialSkillComponent? SpecialSkillComp;

	private readonly Vector Direct = Vector.Create();

	protected readonly Vector TmpVector = Vector.Create();

	protected readonly Rotator TmpRotator = Rotator.Create();

	protected readonly Transform TmpTransform = Transform.Create();

	private AnimNotifyStateSkillRotateStyle? AnimNotifyStateSkillRotateStyle;

	private SkillRotateTarget? SkillRotateTarget;

	private Dictionary<int, bool>? SkillBeginningMap;

	private bool IsNeedBroadcastSkillBeginEvent;

	public EntityHandle? SkillTarget;

	public string SkillTargetSocket = "";

	private bool IsMainSkillEasyInterrupt;

	public bool IsMainSkillReadyEnd = true;

	protected bool SkillCanRotateInternal;

	protected float SkillRotateSpeedInternal;

	protected bool SkillRotateToTargetInternal;

	public HashSet<string> IgnoreSocketName = new HashSet<string>();

	private int CurrentPriorityInternal;

	private const int MONTAGE_DEFAULT_INDEX = 0;

	private const int MONTAGE_INVALID_INDEX = -1;

	private const int DEFAULT_SOURCE_SKILL_LEVEL = 1;

	private readonly Dictionary<UClass, int> GaPassiveClassToSkillMap = new Dictionary<UClass, int>();

	public Skill? CurrentSkill
	{
		get
		{
			if (!ActivatedSkillGroup.TryGetValue(1, out List<Skill> value) || value == null || value.Count <= 0)
			{
				return null;
			}
			return value[0];
		}
	}

	public UDataTable? DtSkillInfo
	{
		get
		{
			return GetFightDataTable(EFightDataTableKind.Skill);
		}
		set
		{
			SetFightDataTable(EFightDataTableKind.Skill, value, EFightDataTableSourceType.Self);
		}
	}

	public Dictionary<ECharacterLoadType, UDataTable> DtSkillInfoMapForDebug => GetDebugFightDataTables(EFightDataTableKind.Skill);

	public UDataTable? DtBulletInfo
	{
		get
		{
			return GetFightDataTable(EFightDataTableKind.Bullet);
		}
		set
		{
			SetFightDataTable(EFightDataTableKind.Bullet, value, EFightDataTableSourceType.Self);
		}
	}

	public UDataTable? DtHitEffect
	{
		get
		{
			return GetFightDataTable(EFightDataTableKind.HitEffect);
		}
		set
		{
			SetFightDataTable(EFightDataTableKind.HitEffect, value, EFightDataTableSourceType.Self);
		}
	}

	public bool SkillAcceptInput => IsMainSkillEasyInterrupt;

	public int CurrentPriority => CurrentPriorityInternal;

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	public override bool NeedChangeTimeDilationInternal => true;

	private bool GetInterruptSkillScopeLock(int skillId)
	{
		SSkillInfo skillInfo = GetSkillInfo(skillId);
		if (InterruptSkillScopeLock)
		{
			if (skillInfo == null)
			{
				return false;
			}
			return skillInfo.GroupId == 1;
		}
		return false;
	}

	private void SetInterruptSkillScopeLock(int skillId, bool value)
	{
		SSkillInfo? skillInfo = GetSkillInfo(skillId);
		if (skillInfo != null && skillInfo.GroupId == 1)
		{
			InterruptSkillScopeLock = value;
		}
	}

	public bool IsStrengthCostEffective(float strengthCost)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		CreatureDataComponent creatureDataComp = CreatureDataComp;
		if (Math.Abs(strengthCost) > 0f && !creatureDataComp.IsAutoRole() && (!creatureDataComp.IsMonster() || (int)creatureDataComp.GetMonsterMatchType().GetValueOrDefault() != 4))
		{
			BaseTagComponent? tagComp = TagComp;
			if (tagComp == null)
			{
				return true;
			}
			return !tagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台Ai控制"]);
		}
		return false;
	}

	public int? GetSkillIdByName(string skillName)
	{
		if (!SkillNameToIdMap.ContainsKey(skillName))
		{
			return null;
		}
		return SkillNameToIdMap[skillName];
	}

	public bool IsSkillMontageInvalid(string montageName)
	{
		MontageInfo montageInfo = MontageComp?.GetMontageInfo(montageName);
		if (montageInfo == null)
		{
			return false;
		}
		return montageInfo.SkillId.GetValueOrDefault() != (CurrentSkill?.SkillId ?? 0);
	}

	public SSkillInfo? GetSkillInfo(int skillId)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (skillId == 0)
		{
			return null;
		}
		if (!GlobalData.IsPlayInEditor && LoadedSkills.TryGetValue(skillId, out Skill value))
		{
			return value.SkillInfo;
		}
		SSkillInfo sSkillInfo = FightTables.FindSkillInfo(skillId, CreatureDataComp.GetEntityType())?.Info;
		if ((UnrealScriptStructProxy)(object)sSkillInfo == (UnrealScriptStructProxy)null)
		{
			foreach (long customServerEntityId in CreatureDataComp.CustomServerEntityIds)
			{
				EntityHandle entity = CreatureModel.Instance.GetEntity(customServerEntityId);
				if (entity != null)
				{
					WorldEntity? entity2 = entity.Entity;
					sSkillInfo = ((entity2 == null) ? null : ((Entity)entity2).GetComponent<BaseSkillComponent>()?.GetSkillInfo(skillId));
					break;
				}
			}
		}
		if ((UnrealScriptStructProxy)(object)sSkillInfo == (UnrealScriptStructProxy)null)
		{
			foreach (long visionServerEntityId in CreatureDataComp.VisionServerEntityIds)
			{
				EntityHandle entity3 = CreatureModel.Instance.GetEntity(visionServerEntityId);
				if (entity3 != null)
				{
					WorldEntity? entity4 = entity3.Entity;
					sSkillInfo = ((entity4 == null) ? null : ((Entity)entity4).GetComponent<BaseSkillComponent>()?.GetSkillInfo(skillId));
					break;
				}
			}
		}
		if ((UnrealScriptStructProxy)(object)sSkillInfo == (UnrealScriptStructProxy)null && CreatureDataComp.VisionControlCreatureDataId.HasValue)
		{
			EntityHandle entity5 = CreatureModel.Instance.GetEntity(CreatureDataComp.VisionControlCreatureDataId.Value);
			if (entity5 != null)
			{
				WorldEntity? entity6 = entity5.Entity;
				sSkillInfo = ((entity6 == null) ? null : ((Entity)entity6).GetComponent<BaseSkillComponent>()?.GetSkillInfo(skillId));
			}
		}
		return sSkillInfo;
	}

	public ResolvedSkillInfo? FindSkillInfo(int skillId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		return FightTables.FindSkillInfo(skillId, CreatureDataComp.GetEntityType());
	}

	public void RegisterSkillBeginReplacer(ISkillBeginReplacer replacer)
	{
		SkillBeginReplacerSet.Add(replacer);
	}

	public void UnregisterSkillBeginReplacer(ISkillBeginReplacer replacer)
	{
		SkillBeginReplacerSet.Remove(replacer);
	}

	public void SetFightDataTable(EFightDataTableKind kind, UDataTable? data, EFightDataTableSourceType tableSourceType)
	{
		FightTables.SetTable(kind, data, tableSourceType);
	}

	public void ClearFightDataTables(EFightDataTableKind kind, EFightDataTableSourceType tableSourceType)
	{
		FightTables.ClearTables(kind, tableSourceType);
	}

	public void AddFightDataTable(EFightDataTableKind kind, UDataTable? data, EFightDataTableSourceType tableSourceType)
	{
		FightTables.AddTable(kind, data, tableSourceType);
	}

	public void RemoveFightDataTable(EFightDataTableKind kind, UDataTable? data, EFightDataTableSourceType tableSourceType)
	{
		FightTables.RemoveTable(kind, data, tableSourceType);
	}

	public void ReplaceFightDataTable(EFightDataTableKind kind, UDataTable? oldData, UDataTable? newData, EFightDataTableSourceType tableSourceType)
	{
		FightTables.ReplaceTable(kind, oldData, newData, tableSourceType);
	}

	public void AddSkillTableChangeListener(ISkillTableChangeListener listener)
	{
		if (!ExternalSkillTableListeners.Contains(listener))
		{
			ExternalSkillTableListeners.Add(listener);
		}
	}

	public void RemoveSkillTableChangeListener(ISkillTableChangeListener listener)
	{
		ExternalSkillTableListeners.Remove(listener);
	}

	public void OnSkillIdsChanged(IReadOnlyList<int> candidateSkillIds)
	{
		try
		{
			foreach (int candidateSkillId in candidateSkillIds)
			{
				RefreshSkillNameMappingById(candidateSkillId);
				RefreshLoadedSkillById(candidateSkillId);
			}
			foreach (ISkillTableChangeListener externalSkillTableListener in ExternalSkillTableListeners)
			{
				externalSkillTableListener.OnSkillIdsChanged(candidateSkillIds);
			}
		}
		finally
		{
		}
	}

	private void RefreshSkillNameMappingById(int skillId)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<string, int> item in new List<KeyValuePair<string, int>>(SkillNameToIdMap))
		{
			if (item.Value == skillId)
			{
				SkillNameToIdMap.Remove(item.Key);
			}
		}
		ResolvedSkillInfo resolvedSkillInfo = FindSkillInfo(skillId);
		if (resolvedSkillInfo != null)
		{
			SkillNameToIdMap[((object)resolvedSkillInfo.Info.SkillName/*cast due to constrained. prefix*/).ToString()] = skillId;
		}
	}

	private void RefreshLoadedSkillById(int skillId)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (!LoadedSkills.TryGetValue(skillId, out Skill value))
		{
			return;
		}
		ResolvedSkillInfo resolvedSkillInfo = FindSkillInfo(skillId);
		UDataTable value2;
		if (resolvedSkillInfo == null)
		{
			if (LoadedSkillSources.ContainsKey(skillId))
			{
				if (value.Active)
				{
					PendingReloadSkillIds.Add(skillId);
				}
				else
				{
					ClearLoadedSkillById(skillId);
				}
			}
		}
		else if (!LoadedSkillSources.TryGetValue(skillId, out value2) || value2 != resolvedSkillInfo.SourceTable)
		{
			UClass? abilityClass = value.AbilityClass;
			if (abilityClass != null && abilityClass.IsChildOf(Ga_Passive_C.StaticClass()))
			{
				CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, ((EntityComponent)this).Entity, "不允许用新技能表覆盖已加载的被动GA技能", ("技能Id", (object)skillId));
			}
			else if (value.Active)
			{
				PendingReloadSkillIds.Add(skillId);
			}
			else
			{
				ReloadSkill(skillId, resolvedSkillInfo);
			}
		}
	}

	private void ReloadSkill(int skillId, ResolvedSkillInfo resolved)
	{
		ClearLoadedSkillById(skillId);
		GiveSkillInternal(skillId, resolved.Info, resolved.SourceTable);
	}

	private void ClearLoadedSkillById(int skillId)
	{
		LoadedSkills.GetValueOrDefault(skillId)?.Clear();
		LoadedSkills.Remove(skillId);
		LoadedSkillSources.Remove(skillId);
		PendingReloadSkillIds.Remove(skillId);
	}

	public void SetDebugFightDataTable(EFightDataTableKind kind, ECharacterLoadType loadType, UDataTable? data)
	{
		FightTables.SetDebugTable(kind, loadType, data);
	}

	public UDataTable? GetFightDataTable(EFightDataTableKind kind, EFightDataTableSourceType tableSourceType = EFightDataTableSourceType.Self)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		return FightTables.GetTable(kind, tableSourceType, CreatureDataComp.GetEntityType());
	}

	public Dictionary<ECharacterLoadType, UDataTable> GetDebugFightDataTables(EFightDataTableKind kind)
	{
		return FightTables.GetDebugTables(kind);
	}

	public IEnumerable<DataTableKeyRow<SSkillInfo>> GetSkillInfoRows(EFightDataTableSourceType tableSourceType = EFightDataTableSourceType.Self)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		return FightTables.EnumerateSkillInfoRows(tableSourceType, CreatureDataComp.GetEntityType());
	}

	public ResolvedBulletDataMain? FindBulletDataMain(string rowName)
	{
		return FightTables.FindBulletDataMain(rowName);
	}

	public SHitEffect? GetHitEffectInfo(string rowName)
	{
		return FightTables.FindHitEffect(rowName);
	}

	public Skill? GetSkill(int skillId)
	{
		return LoadedSkills.GetValueOrDefault(skillId);
	}

	public IReadOnlyList<ESkillGenre> GetSkillGenres(int skillId)
	{
		Skill skill = GetSkill(skillId);
		if (skill != null)
		{
			return skill.SkillGenres;
		}
		return SkillUtils.GetSkillGenres(GetSkillInfo(skillId));
	}

	public bool HasSkillGenre(int skillId, ESkillGenre genre)
	{
		Skill skill = GetSkill(skillId);
		if (skill != null)
		{
			IReadOnlyList<ESkillGenre> skillGenres = skill.SkillGenres;
			for (int i = 0; i < skillGenres.Count; i++)
			{
				if (skillGenres[i] == genre)
				{
					return true;
				}
			}
			return false;
		}
		SSkillInfo skillInfo = GetSkillInfo(skillId);
		if ((UnrealScriptStructProxy)(object)skillInfo != (UnrealScriptStructProxy)null)
		{
			return SkillUtils.HasSkillGenre(skillInfo, genre);
		}
		return false;
	}

	public Dictionary<int, Skill> GetSkillMap()
	{
		return LoadedSkills;
	}

	public int GetPriority(int skillId)
	{
		if (!CheckIsLoaded())
		{
			return -1;
		}
		Skill skill = GetSkill(skillId);
		if (skill != null)
		{
			return skill.InterruptLevel;
		}
		SSkillInfo skillInfo = GetSkillInfo(skillId);
		if ((UnrealScriptStructProxy)(object)skillInfo != (UnrealScriptStructProxy)null)
		{
			return skillInfo.InterruptLevel;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("玩家id", ((ObjectBase)((EntityComponent)this).Entity).Id);
		buffer[1] = ("skillID", skillId);
		instance.Warn((ELogModule)29, (ELogAuthor)23, "没有该技能的打断等级", (ReadOnlySpan<(string, object)>)buffer);
		return -1;
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		AnimNotifyStateSkillRotateStyle = new AnimNotifyStateSkillRotateStyle();
		SkillRotateTarget = new SkillRotateTarget();
		FightTables = new FightDataTableCollection(((ObjectBase)((EntityComponent)this).Entity).Id);
		FightTables.SetSkillTableChangeListener(this);
		CreatureDataComp = ((EntityComponent)this).Entity.CheckGetComponent<CreatureDataComponent>();
		ActorComp = ((EntityComponent)this).Entity.CheckGetComponent<BaseActorComponent>();
		return true;
	}

	protected override bool OnStart()
	{
		GiveSkills();
		IsLoaded = true;
		IsAutonomousProxy = ActorComp?.IsAutonomousProxy ?? false;
		EventSystem.Instance.Add(EEventName.CharOnEndPlay, (Delegate)new Action<Entity>(OnCharacterEndPlay));
		EventSystem.Instance.Add(EEventName.CharOnRoleDead, (Delegate)new Action<int>(CharOnRoleDead));
		EventSystem.Instance.Add<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnRemoveEntity);
		EventSystem.Instance.Add<bool>(EEventName.TeleportStart, OnTeleportStart);
		EventSystem.Instance.Add(EEventName.TeleportOpenLoadingEnd, (Action)OnTeleportOpenLoadingEnd);
		EventSystem.Instance.Add(EEventName.SetFightDtTypeForDebug, (Action)OnSetFightDtTypeForDebug);
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.CharBeHitAnim, OnCharBeHitAnim);
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharSwitchControl, (Delegate)new Action<bool>(OnSwitchControl));
		EventSystem.Instance.AddWithTarget<int?, int?>(((EntityComponent)this).Entity, EEventName.AiHateTargetChanged, OnHateTargetChanged);
		EventSystem.Instance.AddWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, OnStateInherit);
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.ElevatorMove, OnElevatorMove);
		return true;
	}

	protected override bool OnInit()
	{
		AttrComp = ((EntityComponent)this).Entity.CheckGetComponent<BaseAttributeComponent>();
		TagComp = ((EntityComponent)this).Entity.CheckGetComponent<BaseTagComponent>();
		AbilityComp = ((EntityComponent)this).Entity.CheckGetComponent<BaseAbilityComponent>();
		BuffComp = ((EntityComponent)this).Entity.GetComponent<CharacterBuffComponent>();
		FrozenComp = ((EntityComponent)this).Entity.GetComponent<BaseFrozenComponent>();
		LockOnComp = ((EntityComponent)this).Entity.GetComponent<BaseLockOnComponent>();
		AiComp = ((EntityComponent)this).Entity.GetComponent<CharacterAiComponent>();
		RoleGrowComp = ((EntityComponent)this).Entity.GetComponent<RoleGrowComponent>();
		TimeScaleComp = ((EntityComponent)this).Entity.GetComponent<PawnTimeScaleComponent>();
		SkillCdComp = ((EntityComponent)this).Entity.GetComponent<CharacterSkillCdComponent>();
		FightStateComp = ((EntityComponent)this).Entity.GetComponent<CharacterFightStateComponent>();
		StateMachineComp = ((EntityComponent)this).Entity.GetComponent<CharacterStateMachineNewComponent>();
		MontageComp = ((EntityComponent)this).Entity.GetComponent<BaseMontageComponent>();
		PreloadComponent = ((EntityComponent)this).Entity.GetComponent<RolePreloadComponent>();
		AnimationComponent = ((EntityComponent)this).Entity.GetComponent<BaseAnimationComponent>();
		SpecialSkillComp = ((EntityComponent)this).Entity.GetComponent<CharacterSpecialSkillComponent>();
		return true;
	}

	protected override void OnDisable(string reason)
	{
		StopGroup1Skill(reason);
	}

	protected override void OnTick(float delta)
	{
		ISkillParam skillParam = ((SkillWaitingBeginList.Count > 0) ? SkillWaitingBeginList[0] : null);
		if (skillParam != null)
		{
			SkillWaitingBeginList.RemoveAt(0);
			if (skillParam.NextSkillId.HasValue)
			{
				BeginSkill(skillParam.NextSkillId.Value, skillParam);
			}
		}
	}

	private void OnCharacterEndPlay(Entity entity)
	{
		if (SkillTarget?.Id == ((ObjectBase)entity).Id)
		{
			SkillTarget = null;
		}
	}

	private void OnTeleportStart(bool loading)
	{
		CreatureDataComponent? creatureDataComp = CreatureDataComp;
		if (creatureDataComp == null || !creatureDataComp.IsRole() || !ActorComp.IsAutonomousProxy)
		{
			return;
		}
		if (loading)
		{
			LevelLoadingModel instance = LevelLoadingModel.Instance;
			if (instance == null || !instance.IsLoading)
			{
				return;
			}
		}
		SkillTarget = null;
		SkillTargetSocket = "";
		StopAllSkills("BaseSkillComponent.OnTeleportStart");
	}

	private void OnTeleportOpenLoadingEnd()
	{
		CreatureDataComponent? creatureDataComp = CreatureDataComp;
		if (creatureDataComp != null && creatureDataComp.IsRole() && ActorComp.IsAutonomousProxy)
		{
			StopAllSkills("BaseSkillComponent.OnTeleportOpenLoadingEnd");
		}
	}

	private void OnCharBeHitAnim()
	{
		StopGroup1Skill("受击打断技能");
	}

	private void OnSetFightDtTypeForDebug()
	{
		DtSkillDebugMode = true;
		FightTables.NotifyDebugSkillIdsChanged();
	}

	public void OnSwitchControl(bool control)
	{
		CreatureDataComponent? creatureDataComp = CreatureDataComp;
		if (creatureDataComp != null && creatureDataComp.IsRole() && ActorComp?.IsAutonomousProxy == IsAutonomousProxy)
		{
			return;
		}
		IsAutonomousProxy = ActorComp?.IsAutonomousProxy ?? false;
		foreach (var (num2, skill2) in LoadedSkills)
		{
			if (skill2.Active)
			{
				CombatLog.Instance.Info(CombatLog.EDebugModule.Skill, ((EntityComponent)this).Entity, "切换控制权，结束当前技能", ("技能Id", (object)num2));
				if (skill2.IsSimulated)
				{
					SimulateEndSkill(num2);
				}
				else
				{
					EndSkill(num2, "BaseSkillComponent.OnSwitchControl");
				}
			}
		}
	}

	public bool CheckIsLoaded()
	{
		if (!IsLoaded)
		{
			CombatLog.Instance.Info(CombatLog.EDebugModule.Skill, ((EntityComponent)this).Entity, "SkillComponent没有Activate或已经End", default(ReadOnlySpan<(string, object)>));
		}
		return IsLoaded;
	}

	private void GiveSkills()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		foreach (int preloadedSkillId in PreloadComponent.GetPreloadedSkillIds())
		{
			SSkillInfo skillInfo = GetSkillInfo(preloadedSkillId);
			if ((UnrealScriptStructProxy)(object)skillInfo != (UnrealScriptStructProxy)null)
			{
				GiveSkillInternal(preloadedSkillId, skillInfo);
			}
		}
		foreach (int item in GetAllSkillId(EFightDataTableSourceType.Self | EFightDataTableSourceType.Extra))
		{
			SSkillInfo skillInfo2 = GetSkillInfo(item);
			if ((UnrealScriptStructProxy)(object)skillInfo2 != (UnrealScriptStructProxy)null)
			{
				SkillNameToIdMap[((object)skillInfo2.SkillName/*cast due to constrained. prefix*/).ToString()] = item;
			}
		}
	}

	private void GiveSkillInternal(int skillId, SSkillInfo info, UDataTable? source = null)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if (LoadedSkills.ContainsKey(skillId) && !DtSkillDebugMode)
		{
			return;
		}
		try
		{
			Skill skill = new Skill();
			LoadedSkills[skillId] = skill;
			skill.Initialize(skillId, info, this);
			UDataTable val = source ?? FindSkillInfo(skillId)?.SourceTable;
			if (val != null)
			{
				LoadedSkillSources[skillId] = val;
			}
		}
		catch (Exception ex)
		{
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("skillId", skillId);
			buffer[1] = ("skillName", info?.SkillName);
			buffer[2] = ("error", ex.Message);
			instance.ErrorWithStack(CombatLog.EDebugModule.Skill, entity, "加载技能异常", ex, buffer);
		}
	}

	protected override void OnActivate()
	{
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		SkillComponentPb val;
		if (CreatureDataComp.ComponentDataMap.TryGetValue("SkillComponentPb", out EntityComponentPb value))
		{
			val = ((value != null) ? value.SkillComponentPb : null);
		}
		else
		{
			val = null;
		}
		if (!ActorComp.IsAutonomousProxy && ((val != null) ? val.SkillInfoList : null) != null)
		{
			foreach (SkillExecuteInfoPb skillInfo in val.SkillInfoList)
			{
				UseSkillInformation useSkillInfo = skillInfo.UseSkillInfo;
				if (useSkillInfo == null)
				{
					continue;
				}
				_ = useSkillInfo.SkillId;
				if (false)
				{
					continue;
				}
				long targetId = skillInfo.UseSkillInfo.TargetId;
				long messageId = skillInfo.MessageId;
				int skillId = (int)skillInfo.UseSkillInfo.SkillId;
				if (SimulatedBeginSkill(skillId, targetId, skillInfo.UseSkillInfo.IsSpecialSkill, (float)skillInfo.UseSkillInfo.Duration * 0.001f, messageId))
				{
					SkillMessageController.Instance.AddSkillMessageId(messageId);
					if (skillInfo.MontageIndex >= 0)
					{
						long montageContext = skillInfo.MontageContext;
						SimulatePlayMontage(skillId, skillInfo.MontageIndex, skillInfo.SpeedRatio, skillInfo.Section, (float)skillInfo.MontagePlayTime / 1000f, montageContext);
					}
				}
			}
		}
		foreach (int startOnGiven in StartOnGivenList)
		{
			if (LoadedSkills.TryGetValue(startOnGiven, out Skill value2) && value2 != null)
			{
				UClass abilityClass = value2.AbilityClass;
				if (abilityClass != null && abilityClass.IsChildOf(Ga_Passive_C.StaticClass()))
				{
					AbilityComp.TryActivateAbilityByClass(abilityClass.ClassStackOnlyPtr, bAllowRemoteActivation: false);
					continue;
				}
				BeginSkill(startOnGiven, new SkillParam
				{
					Reason = "BaseSkillComponent.StartOnGivenList"
				});
			}
		}
		StartOnGivenList.Clear();
	}

	protected override void OnChangeTimeDilation(float timeDilation)
	{
		foreach (Skill item in GetAllActivatedSkill())
		{
			item.SetTimeDilation(TimeScaleComp, timeDilation);
		}
	}

	protected override bool OnEnd()
	{
		ExternalSkillTableListeners.Clear();
		EventSystem.Instance.Remove(EEventName.CharOnEndPlay, (Delegate)new Action<Entity>(OnCharacterEndPlay));
		EventSystem.Instance.Remove(EEventName.CharOnRoleDead, (Delegate)new Action<int>(CharOnRoleDead));
		EventSystem.Instance.Remove(EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
		EventSystem.Instance.Remove(EEventName.TeleportStart, (Delegate)new Action<bool>(OnTeleportStart));
		EventSystem.Instance.Remove(EEventName.TeleportOpenLoadingEnd, (Action)OnTeleportOpenLoadingEnd);
		EventSystem.Instance.Remove(EEventName.SetFightDtTypeForDebug, (Action)OnSetFightDtTypeForDebug);
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.CharBeHitAnim, OnCharBeHitAnim);
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharSwitchControl, (Delegate)new Action<bool>(OnSwitchControl));
		EventSystem.Instance.RemoveWithTarget<int?, int?>(((EntityComponent)this).Entity, EEventName.AiHateTargetChanged, OnHateTargetChanged);
		EventSystem.Instance.RemoveWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, OnStateInherit);
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.ElevatorMove, OnElevatorMove);
		IgnoreSocketName.Clear();
		AnimNotifyStateSkillRotateStyle.Reset();
		if (LoadedSkills != null)
		{
			foreach (Skill value in LoadedSkills.Values)
			{
				value.Clear();
			}
		}
		LoadedSkills.Clear();
		LoadedSkillSources.Clear();
		PendingReloadSkillIds.Clear();
		IsMainSkillEasyInterrupt = false;
		IsMainSkillReadyEnd = true;
		SkillCanRotateInternal = false;
		SkillRotateToTargetInternal = false;
		SkillRotateSpeedInternal = 0f;
		CurrentPriorityInternal = 0;
		IsLoaded = false;
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	public void AttachEffectToSkill(int effect, Skill.ESkillEffectType type, FName boneName, float whenSkillEndEnableTime)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (CheckIsLoaded())
		{
			Skill currentSkill = CurrentSkill;
			if (currentSkill != null)
			{
				EffectUtil.SetEffectTimeScale(effect, TimeScaleComp, ((EntityComponent)this).TimeDilation);
				currentSkill.AttachEffect(effect, type, boneName, whenSkillEndEnableTime);
			}
		}
	}

	private float GetSkillRate(Skill skill)
	{
		float num = 1f;
		if (AttrComp == null)
		{
			return num;
		}
		IReadOnlyList<ESkillGenre> skillGenres = skill.SkillGenres;
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < skillGenres.Count; i++)
		{
			if (skillGenres[i] == ESkillGenre.普攻0)
			{
				flag = true;
			}
			else if (skillGenres[i] == ESkillGenre.蓄力1)
			{
				flag2 = true;
			}
		}
		if (flag)
		{
			num = (float)((double)AttrComp.GetCurrentValue((EAttributeType)115) * 0.0001);
		}
		else if (flag2)
		{
			num = (float)((double)AttrComp.GetCurrentValue((EAttributeType)116) * 0.0001);
		}
		if (num <= 0f)
		{
			num = 1f;
		}
		return num;
	}

	public bool PlaySkillMontage(int montageIndex, string startSection, float startTime, Action<bool>? onCompleted = null, Action<bool>? onBlendOut = null)
	{
		Skill currentSkill = CurrentSkill;
		if (currentSkill == null)
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, ((EntityComponent)this).Entity, "播放技能蒙太奇时，当前技能不存在", ("montageIndex", (object)montageIndex));
			return false;
		}
		if (currentSkill.IsSimulated)
		{
			SSkillInfo? skillInfo = currentSkill.SkillInfo;
			if (skillInfo != null && skillInfo.AutonomouslyBySimulate)
			{
				CombatLog instance = CombatLog.Instance;
				Entity entity = ((EntityComponent)this).Entity;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("技能Id", currentSkill.SkillId);
				buffer[1] = ("montageIndex", montageIndex);
				instance.Info(CombatLog.EDebugModule.Skill, entity, "BaseSkillComponent.PlaySkillMontage 播放技能蒙太奇时，当前技能是模拟技能 且技能勾了'模拟端执行' 此处中断播放（将在收到远端通知时播放）", buffer);
			}
			else
			{
				CombatLog instance2 = CombatLog.Instance;
				Entity entity2 = ((EntityComponent)this).Entity;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("技能Id", currentSkill.SkillId);
				buffer2[1] = ("montageIndex", montageIndex);
				instance2.Error(CombatLog.EDebugModule.Skill, entity2, "播放技能蒙太奇时，当前技能是模拟技能", buffer2);
			}
			return false;
		}
		OnBeforePlaySkillMontage();
		float skillRate = GetSkillRate(currentSkill);
		bool flag = currentSkill.PlayMontage(montageIndex, skillRate, startSection, startTime, onCompleted, onBlendOut);
		if (flag)
		{
			SkillMessageController.Instance.MontageRequest(((EntityComponent)this).Entity, 1, currentSkill.SkillId, SkillTarget?.CreatureDataId ?? 0, montageIndex, skillRate, startSection, startTime, currentSkill.CombatMessageId, currentSkill.MontageContextId);
		}
		return flag;
	}

	public bool PlaySkillMontageWithEndAbility(Skill skill, int montageIndex, string startSection, float startTime)
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		SSkillInfo skillInfo = skill.SkillInfo;
		if (skillInfo == null || skillInfo.GroupId != 1)
		{
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("技能Id", skill.SkillId);
			buffer[1] = ("技能名", skill.SkillName);
			buffer[2] = ("MontageIndex", montageIndex);
			instance.Error(CombatLog.EDebugModule.Skill, entity, "非1组技能不能跳转蒙太奇", buffer);
			return false;
		}
		Nullable val = skillInfo?.SkillMode;
		TEnumAsByte<ESkillMode> val2 = TEnumAsByte<ESkillMode>.op_Implicit(ESkillMode.GameplayAbility);
		if (val.HasValue && val.GetValueOrDefault() == val2)
		{
			CombatLog instance2 = CombatLog.Instance;
			Entity entity2 = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("技能Id", skill.SkillId);
			buffer2[1] = ("技能名", skill.SkillName);
			buffer2[2] = ("MontageIndex", montageIndex);
			instance2.Error(CombatLog.EDebugModule.Skill, entity2, "GA技能不能跳转蒙太奇", buffer2);
			return false;
		}
		if (skill.CurrentMontageIndex == montageIndex)
		{
			CombatLog instance3 = CombatLog.Instance;
			Entity entity3 = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("技能Id", skill.SkillId);
			buffer3[1] = ("技能名", skill.SkillName);
			buffer3[2] = ("MontageIndex", montageIndex);
			instance3.Error(CombatLog.EDebugModule.Skill, entity3, "不能跳转同一个蒙太奇", buffer3);
			return false;
		}
		return PlaySkillMontage(montageIndex, startSection, startTime, (bool isInterrupted) =>
		{
			if (skill.CurrentMontageIndex == montageIndex)
			{
				DoSkillEnd(skill);
			}
		});
	}

	public void EndOwnerAndFollowSkills()
	{
		StopGroup1Skill("BaseSkillComponent.EndOwnerAndFollowSkills");
		List<int> list = ((EntityComponent)this).Entity.GetComponent<CharacterFollowComponent>()?.AttributeSharerIds;
		if (list == null)
		{
			return;
		}
		foreach (int item in list)
		{
			Entity val = EntitySystem.Instance.Get(item);
			((val != null) ? val.GetComponent<BaseSkillComponent>() : null)?.StopGroup1Skill("BaseSkillComponent.EndOwnerAndFollowSkills");
		}
	}

	public void StopAllSkills(string reason)
	{
		if (!CheckIsLoaded())
		{
			return;
		}
		SkillWaitingBeginList.Clear();
		foreach (Skill item in GetAllActivatedSkill())
		{
			InterruptSkill(item, reason);
		}
		EventSystem.Instance.Emit(EEventName.CharStopAllSkills, ((ObjectBase)((EntityComponent)this).Entity).Id, reason);
	}

	public void StopSkillsByIds(IReadOnlyList<int> skillIds, string reason)
	{
		if (!CheckIsLoaded() || skillIds.Count <= 0)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>(skillIds);
		for (int num = SkillWaitingBeginList.Count - 1; num >= 0; num--)
		{
			int? nextSkillId = SkillWaitingBeginList[num].NextSkillId;
			if (nextSkillId.HasValue && hashSet.Contains(nextSkillId.Value))
			{
				SkillWaitingBeginList.RemoveAt(num);
			}
		}
		foreach (Skill item in GetAllActivatedSkill())
		{
			if (hashSet.Contains(item.SkillId))
			{
				InterruptSkill(item, reason);
			}
		}
	}

	public void StopGroup1Skill(string reason)
	{
		if (!CheckIsLoaded())
		{
			return;
		}
		for (int num = SkillWaitingBeginList.Count - 1; num >= 0; num--)
		{
			ISkillParam skillParam = SkillWaitingBeginList[num];
			if (GetSkillInfo(skillParam.NextSkillId.Value).GroupId == 1)
			{
				SkillWaitingBeginList.RemoveAt(num);
			}
		}
		Skill currentSkill = CurrentSkill;
		if (currentSkill != null)
		{
			InterruptSkill(currentSkill, reason);
		}
		EventSystem.Instance.Emit(EEventName.CharStopGroup1Skill, ((ObjectBase)((EntityComponent)this).Entity).Id, reason);
	}

	public void EndSkill(int skillId, string reason)
	{
		if (CheckIsLoaded())
		{
			Skill skill = (LoadedSkills.ContainsKey(skillId) ? LoadedSkills[skillId] : null);
			if (skill != null && skill.Active)
			{
				RequestEndSkill(skill, reason);
			}
		}
	}

	public void SetSkillAcceptInput(bool isCanBeInterrupt)
	{
		IsMainSkillEasyInterrupt = isCanBeInterrupt;
		EventSystem.Instance.Emit(EEventName.SkillAcceptChanged, ((ObjectBase)((EntityComponent)this).Entity).Id, CurrentSkill?.SkillId ?? 0, IsMainSkillEasyInterrupt);
	}

	public void SetSkillCanRotate(bool isRotate)
	{
		SkillCanRotateInternal = isRotate;
		if (!isRotate)
		{
			AnimNotifyStateSkillRotateStyle.Reset();
		}
	}

	public void SetSkillRotateSpeed(float speed)
	{
		SkillRotateSpeedInternal = speed;
	}

	public void SetRotateTarget(Vector? target, ESkillRotateType type)
	{
		SkillRotateTarget.TargetVector = target;
		SkillRotateTarget.TargetString = null;
		SkillRotateTarget.Type = type;
	}

	public void SetRotateTarget(string? target, ESkillRotateType type)
	{
		SkillRotateTarget.TargetVector = null;
		SkillRotateTarget.TargetString = target;
		SkillRotateTarget.Type = type;
	}

	public void SetSkillRotateToTarget(bool isRotate, bool useRotateOffset, float rotatorOffset, float pauseThreshold = 0f, float resumeThreshold = 0f)
	{
		SkillRotateToTargetInternal = isRotate;
		AnimNotifyStateSkillRotateStyle.IsUseAnsRotateOffset = useRotateOffset;
		AnimNotifyStateSkillRotateStyle.AnsRotateOffset = 0f - MathUtils.Instance.Clamp(rotatorOffset, -180f, 180f);
		AnimNotifyStateSkillRotateStyle.PauseRotateThreshold = pauseThreshold;
		AnimNotifyStateSkillRotateStyle.ResumeRotateThreshold = resumeThreshold;
	}

	public void SetIgnoreSocketName(FName socketName)
	{
		IgnoreSocketName.Add(((object)socketName/*cast due to constrained. prefix*/).ToString());
	}

	public void DeleteIgnoreSocketName(FName socketName)
	{
		IgnoreSocketName.Remove(((object)socketName/*cast due to constrained. prefix*/).ToString());
	}

	public Vector GetSkillRotateDirect()
	{
		return GetCurrentSkillRotateDirect();
	}

	protected Vector GetCurrentSkillRotateDirect()
	{
		SkillUtils.GetSkillRotateDirect(CharacterModel.Instance.GetHandleByEntity(((EntityComponent)this).Entity), SkillRotateTarget, AnimNotifyStateSkillRotateStyle, Direct);
		return Direct;
	}

	public void SetCurrentPriority(int priority)
	{
		CurrentPriorityInternal = priority;
	}

	public bool HasAbility(int skillId)
	{
		if (!CheckIsLoaded())
		{
			return false;
		}
		return LoadedSkills.ContainsKey(skillId);
	}

	public void SetSkillPriority(int skillId, int priority)
	{
		if (CheckIsLoaded())
		{
			Skill skill = (LoadedSkills.ContainsKey(skillId) ? LoadedSkills[skillId] : null);
			if (skill != null && skill.Active)
			{
				skill.InterruptLevel = priority;
			}
		}
	}

	public void CallAnimBreakPoint()
	{
		if (CheckIsLoaded())
		{
			if (!TagComp.HasTag(interruptTag))
			{
				TagComp.AddTag(interruptTag);
			}
			EventSystem.Instance.Emit(EEventName.CharAnimBreakPoint, ((ObjectBase)((EntityComponent)this).Entity).Id);
		}
	}

	public int GetActivePriority(int skillId)
	{
		if (!CheckIsLoaded())
		{
			return -1;
		}
		Skill skill = (LoadedSkills.ContainsKey(skillId) ? LoadedSkills[skillId] : null);
		if (skill != null && skill.Active)
		{
			return skill.InterruptLevel;
		}
		return -1;
	}

	public UAnimMontage? GetSkillMontageInstance(int skillId, int index)
	{
		if (!CheckIsLoaded())
		{
			return null;
		}
		return (LoadedSkills.ContainsKey(skillId) ? LoadedSkills[skillId] : null)?.GetMontageByIndex(index);
	}

	public int GetPlayingMontageIndex(int skillId)
	{
		if (!CheckIsLoaded())
		{
			return -1;
		}
		return LoadedSkills.GetValueOrDefault(skillId)?.GetPlayingMontageIndex() ?? (-1);
	}

	public int GetSkillNeedPlayMontageIndex(int skillId)
	{
		if (!CheckIsLoaded())
		{
			return -1;
		}
		return (LoadedSkills.ContainsKey(skillId) ? LoadedSkills[skillId] : null)?.NeedPlayMontageIndex ?? (-1);
	}

	public bool IsCanUseSkill(int skillId)
	{
		if (!CheckIsLoaded())
		{
			return false;
		}
		SSkillInfo skillInfo = GetSkillInfo(skillId);
		if ((UnrealScriptStructProxy)(object)skillInfo == (UnrealScriptStructProxy)null)
		{
			return false;
		}
		if (IsSkillInCd(skillId))
		{
			return false;
		}
		if (!DoCheckInterrupt(skillInfo.GroupId, GetPriority(skillId)))
		{
			return false;
		}
		if (IsSkillGenreForbidden(skillInfo))
		{
			return false;
		}
		return true;
	}

	public void ResetRoleGrowComponent(RoleGrowComponent roleGrowComponent)
	{
		if (RoleGrowComp == null)
		{
			RoleGrowComp = roleGrowComponent;
		}
	}

	public int GetSkillLevelBySkillInfoId(long skillInfoId)
	{
		if (RoleGrowComp != null)
		{
			return RoleGrowComp.GetSkillLevelBySkillInfoId(skillInfoId);
		}
		return 1;
	}

	private void RequestEndSkill(Skill skill, string reason)
	{
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		Entity entity = ((EntityComponent)this).Entity;
		_003C_003Ey__InlineArray6<(string, object)> buffer = default;
		buffer[0] = ("结束技能ID", skill.SkillId);
		buffer[1] = ("结束技能名称", skill.SkillName);
		buffer[2] = ("Reason", reason);
		buffer[3] = ("CanInterrupt", IsMainSkillEasyInterrupt);
		buffer[4] = ("ReadyEnd", IsMainSkillReadyEnd);
		buffer[5] = ("InterruptLevel", skill.InterruptLevel);
		SkillUtils.Log(CombatLog.ELogType.Info, ESkillLogType.Skill, entity, "BaseSkillComponent.RequestEndSkill", buffer);
		SkillCdComp?.ResetMultiSkills(skill.SkillId);
		SkillCdComp?.ResetCdDelayTime(skill.SkillId);
		TEnumAsByte<ESkillMode> skillMode = skill.SkillInfo.SkillMode;
		if (skillMode == TEnumAsByte<ESkillMode>.op_Implicit(ESkillMode.GameplayAbility))
		{
			UGameplayAbility? activeAbility = skill.ActiveAbility;
			if (activeAbility != null && ((UnrealObject)activeAbility).IsValid())
			{
				skill.ActiveAbility.K2_EndAbility();
				return;
			}
			CombatLog instance = CombatLog.Instance;
			Entity entity2 = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("技能ID", skill.SkillId);
			buffer2[1] = ("技能名称", skill.SkillName);
			instance.Error(CombatLog.EDebugModule.Skill, entity2, "[BaseSkillComponent.RequestEndSkill]技能结束失败，找不到GA（判断一下是否被动GA，如果是，不能主动执行）", buffer2);
		}
		else if (skillMode == TEnumAsByte<ESkillMode>.op_Implicit(ESkillMode.Simple))
		{
			skill.RequestStopMontage(isInterrupted: true);
		}
		else if (skillMode == TEnumAsByte<ESkillMode>.op_Implicit(ESkillMode.Code))
		{
			SpecialSkillComp?.OnCodeSkillInterrupt(skill);
			DoSkillEnd(skill);
		}
	}

	public bool IsSkillGenreForbidden(SSkillInfo info)
	{
		ESkillGenre[] skillGenres = SkillUtils.GetSkillGenres(info);
		for (int i = 0; i < skillGenres.Length; i++)
		{
			switch (skillGenres[i])
			{
			case ESkillGenre.普攻0:
				if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.技能限制.禁止普攻"]))
				{
					return true;
				}
				break;
			case ESkillGenre.蓄力1:
				if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.技能限制.禁止蓄力攻击"]))
				{
					return true;
				}
				break;
			case ESkillGenre.E技能2:
				if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.技能限制.禁止E技能"]))
				{
					return true;
				}
				break;
			case ESkillGenre.大招3:
				if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.技能限制.禁止大招"]))
				{
					return true;
				}
				break;
			case ESkillGenre.QTE4:
				if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.技能限制.禁止QTE"]))
				{
					return true;
				}
				break;
			case ESkillGenre.地面闪避6:
				if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.技能限制.禁止地面闪避"]))
				{
					return true;
				}
				break;
			case ESkillGenre.极限闪避7:
				if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.技能限制.禁止极限闪避"]))
				{
					return true;
				}
				break;
			case ESkillGenre.战斗幻象技9:
				if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.技能限制.禁止战斗幻象技能"]))
				{
					return true;
				}
				break;
			case ESkillGenre.探索幻象技10:
				if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.技能限制.禁止探索幻象技能"]))
				{
					return true;
				}
				break;
			case ESkillGenre.空中闪避11:
				if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.技能限制.禁止空中闪避"]))
				{
					return true;
				}
				break;
			}
		}
		return false;
	}

	public string CheckSkillCanBegin(Skill skill, List<Skill> skillsToInterrupt)
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Invalid comparison between Unknown and I4
		SSkillInfo skillInfo = skill.SkillInfo;
		if (!ActorComp.IsAutonomousProxy && !skillInfo.AutonomouslyBySimulate)
		{
			return "非主控无权限释放技能";
		}
		if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台不受控制"]) && !skillInfo.SkillCanBeginWithoutControl && skillInfo.GroupId == 1)
		{
			return "角色处于不可控制状态";
		}
		if (!skillInfo.SkillCanBeginWithoutControl && skillInfo.GroupId == 1)
		{
			CharacterActionComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterActionComponent>();
			if (component != null && component.IsSummonSitDownLocked)
			{
				return "椅子召唤坐下落位中,禁止释放技能";
			}
		}
		if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"]))
		{
			return "角色处于死亡状态";
		}
		BaseFrozenComponent? frozenComp = FrozenComp;
		if (frozenComp != null && frozenComp.IsFrozen() && skillInfo.GroupId == 1)
		{
			return "角色处于冰冻状态";
		}
		if (IsSkillGenreForbidden(skillInfo))
		{
			return "该类别技能被临时禁止";
		}
		if (skill.AbilityClass != null && skill.AbilityClass.IsChildOf(Ga_Passive_C.StaticClass()))
		{
			SkillCdModel instance = SkillCdModel.Instance;
			if (instance == null || !instance.SkillDebugMode)
			{
				return "策划可能误把被动GA放在普攻0技能组里";
			}
		}
		if (IsSkillInCd(skill.SkillId))
		{
			return "技能处于CD中";
		}
		if (IsStrengthCostEffective(skillInfo.StrengthCost) && 1f >= FormationAttributeController.Instance.GetValue(EFormationAttributeId.Strength))
		{
			return "体力不足";
		}
		CharacterSkillCdComponent? skillCdComp = SkillCdComp;
		if (skillCdComp != null && skillCdComp.IsMultiSkill(skillInfo) && !SkillCdComp.CanStartMultiSkill(skill))
		{
			return "多段技能启动失败";
		}
		EEntityType entityType = CreatureDataComp.GetEntityType();
		bool? flag = AiComp?.AiController?.IsWaitingSwitchControl();
		if ((int)entityType == 2 && !skillInfo.AutonomouslyBySimulate && flag == true)
		{
			return "在等待切换控制权期间，不允许释放普通技能";
		}
		List<string> list = new List<string>();
		if (!CheckSkillCanInterrupt(skill, skillsToInterrupt, list))
		{
			return "技能打断失败[" + string.Join(",", list) + "]";
		}
		return "";
	}

	private ESkillBeginReplaceResult TryReplaceSkillBegin(ISkillBeginReplaceContext context)
	{
		if (SkillBeginReplacerSet.Count <= 0)
		{
			return ESkillBeginReplaceResult.NotHandled;
		}
		foreach (ISkillBeginReplacer item in SkillBeginReplacerSet)
		{
			ESkillBeginReplaceResult eSkillBeginReplaceResult = item.TryReplaceSkillBegin(context);
			if (eSkillBeginReplaceResult != ESkillBeginReplaceResult.NotHandled)
			{
				return eSkillBeginReplaceResult;
			}
		}
		return ESkillBeginReplaceResult.NotHandled;
	}

	private void InterruptSkillsForBeginSkill(int beginSkillId, IReadOnlyList<Skill> skillsToInterrupt)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		SetInterruptSkillScopeLock(beginSkillId, value: true);
		try
		{
			foreach (Skill item in skillsToInterrupt)
			{
				item.EndSkillInfo.Reason = (EEndSkillReason)1;
				EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharBeforeInterruptWithTarget, beginSkillId, item.SkillId);
				InterruptSkill(item, "开始新技能");
			}
		}
		finally
		{
			SetInterruptSkillScopeLock(beginSkillId, value: false);
		}
	}

	private bool CheckSkillCanInterrupt(Skill skill, List<Skill> skillsToInterrupt, List<string> reasons)
	{
		int groupId = skill.SkillInfo.GroupId;
		int interruptLevel = skill.InterruptLevel;
		return DoCheckInterrupt(groupId, interruptLevel, skillsToInterrupt, reasons, skill);
	}

	protected bool DoCheckInterrupt(int group, int interruptLevel, List<Skill>? skillsToInterrupt = null, List<string>? reasons = null, Skill? skill = null)
	{
		if (skillsToInterrupt == null)
		{
			skillsToInterrupt = new List<Skill>();
		}
		if (reasons == null)
		{
			reasons = new List<string>();
		}
		bool flag = true;
		if (group == 1)
		{
			Skill currentSkill = CurrentSkill;
			if (currentSkill != null)
			{
				bool flag2 = currentSkill.InterruptLevel < interruptLevel;
				bool flag3 = currentSkill.InterruptLevel == interruptLevel && IsMainSkillEasyInterrupt;
				bool isMainSkillReadyEnd = IsMainSkillReadyEnd;
				bool flag4 = SkillCdModel.Instance?.SkillDebugMode ?? false;
				if (flag2 | flag3 | isMainSkillReadyEnd | flag4)
				{
					skillsToInterrupt.Add(currentSkill);
				}
				else
				{
					flag = false;
					reasons.Add(currentSkill.InterruptLevel.ToString());
					reasons.Add(interruptLevel.ToString());
					reasons.Add(IsMainSkillEasyInterrupt.ToString());
					reasons.Add(IsMainSkillReadyEnd.ToString());
				}
			}
		}
		else
		{
			List<Skill> list = (ActivatedSkillGroup.ContainsKey(group) ? ActivatedSkillGroup[group] : null);
			if (list != null)
			{
				foreach (Skill item in list)
				{
					if (IsSkillInCd(item.SkillId))
					{
						flag = false;
						reasons.Add($"技能{item.SkillId}处于CD中");
						break;
					}
					if (item == skill)
					{
						skillsToInterrupt.Add(item);
					}
				}
			}
		}
		if (!flag)
		{
			skillsToInterrupt.Clear();
		}
		return flag;
	}

	private void InterruptSkill(Skill skill, string reason)
	{
		if (skill != null && skill.Active)
		{
			if (skill.IsSimulated)
			{
				SimulateEndSkill(skill.SkillId);
				return;
			}
			EventSystem.Instance.Emit(EEventName.CharInterruptSkill, ((ObjectBase)((EntityComponent)this).Entity).Id, skill.SkillId);
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharInterruptSkill, ((ObjectBase)((EntityComponent)this).Entity).Id, skill.SkillId);
			RequestEndSkill(skill, reason);
		}
	}

	public Skill? TryGetSkill(int skillId)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		if ((!LoadedSkills.ContainsKey(skillId) && PreloadSetting.UseNewPreload) || DtSkillDebugMode)
		{
			PreloadComponent.LoadSkillAsync(skillId);
			PreloadComponent.FlushSkill(skillId);
			SSkillInfo skillInfo = GetSkillInfo(skillId);
			if ((UnrealScriptStructProxy)(object)skillInfo == (UnrealScriptStructProxy)null)
			{
				return null;
			}
			GiveSkillInternal(skillId, skillInfo);
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("技能Id", skillId);
			buffer[1] = ("技能名", ((object)skillInfo.SkillName/*cast due to constrained. prefix*/).ToString());
			SkillUtils.Log(CombatLog.ELogType.Info, ESkillLogType.Skill, entity, "BaseSkillComponent.TryGetSkill", buffer);
		}
		if (!LoadedSkills.ContainsKey(skillId))
		{
			return null;
		}
		return LoadedSkills[skillId];
	}

	[AsyncStateMachine(typeof(_003CTryGetSkillAsync_003Ed__181))]
	private UniTask<Skill?> TryGetSkillAsync(int skillId, ISkillParam? skillParam = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CTryGetSkillAsync_003Ed__181 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<Skill>.Create();
		obj._003C_003E4__this = this;
		obj.skillId = skillId;
		obj.skillParam = skillParam;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryGetSkillAsync_003Ed__181>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void BeginSkillNextFrame(int skillId, ISkillParam? skillParam = null)
	{
		if (skillParam == null)
		{
			skillParam = new SkillParam();
		}
		skillParam.NextSkillId = skillId;
		skillParam.Reason += ".NextFrame";
		SkillWaitingBeginList.Add(skillParam);
	}

	[AsyncStateMachine(typeof(_003CBeginSkillAsync_003Ed__183))]
	public UniTask<bool> BeginSkillAsync(int skillId, ISkillParam? skillParam = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CBeginSkillAsync_003Ed__183 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.skillId = skillId;
		obj.skillParam = skillParam;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBeginSkillAsync_003Ed__183>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public virtual bool BeginSkill(int skillId, ISkillParam? skillParam = null)
	{
		if (TeleportModel.Instance.IsSkillBlocked)
		{
			CombatLog.Instance.Info(CombatLog.EDebugModule.Skill, ((EntityComponent)this).Entity, "BeginSkill.传送过程中不能激活新技能", ("技能Id", (object)skillId));
			return false;
		}
		if (skillParam == null)
		{
			skillParam = new SkillParam();
		}
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.ConditionDrivenSMTickLock, p1: true, EConditionDrivenSmTickReason.BeginSkill);
		if (IsNeedBroadcastSkillBeginEvent)
		{
			if (SkillBeginningMap == null)
			{
				SkillBeginningMap = new Dictionary<int, bool>();
			}
			SkillBeginningMap[skillId] = true;
		}
		bool result = BeginSkillInner(skillId, skillParam);
		if (IsNeedBroadcastSkillBeginEvent)
		{
			SkillBeginningMap?.Remove(skillId);
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharBeginSkillFinishedWithTarget, skillId);
		}
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.ConditionDrivenSMTickLock, p1: false, EConditionDrivenSmTickReason.BeginSkill);
		return result;
	}

	private bool BeginSkillInner(int skillId, ISkillParam skillParam)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_070f: Unknown result type (might be due to invalid IL or missing references)
		//IL_071b: Expected Obj, but got Unknown
		if (!CheckIsLoaded())
		{
			return false;
		}
		bool flag = LoadedSkills.ContainsKey(skillId);
		SSkillInfo skillInfo = GetSkillInfo(skillId);
		if (!flag && AbilityComp.GetAbilityScopeLockCount() > 0 && skillInfo.SkillMode == TEnumAsByte<ESkillMode>.op_Implicit(ESkillMode.GameplayAbility))
		{
			BeginSkillAsync(skillId, skillParam);
			return false;
		}
		Skill skill = TryGetSkill(skillId);
		if (skill == null)
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, ((EntityComponent)this).Entity, "BeginSkill使用了不存在的技能", ("技能Id", (object)skillId));
			return false;
		}
		skill.ExtraTargetLocation = skillParam.ExtraTargetLocation;
		skill.NeedPlayMontageIndex = skillParam.MontageIndex ?? (-1);
		if (GetInterruptSkillScopeLock(skillId))
		{
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("技能Id", skillId);
			buffer[1] = ("技能名", skill.SkillName);
			buffer[2] = ("原因", skillParam.Reason);
			instance.Error(CombatLog.EDebugModule.Skill, entity, "技能打断的过程中不能新开技能", buffer);
			return false;
		}
		Entity entity2 = ((EntityComponent)this).Entity;
		string message = "BaseSkillComponent." + ((skillParam.IsAsync == true) ? "BeginSkillAsync" : "BeginSkill");
		_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
		buffer2[0] = ("技能Id", skillId);
		buffer2[1] = ("技能名", skill.SkillName);
		ref(string, object) reference = ref buffer2[2];
		Entity target = skillParam.Target;
		reference = ("技能目标", (target == null) ? skillParam.TargetActor : target.GetComponent<BaseActorComponent>()?.Owner);
		buffer2[3] = ("原因", skillParam.Reason);
		SkillUtils.Log(CombatLog.ELogType.Info, ESkillLogType.Skill, entity2, message, buffer2);
		List<Skill> skillsToInterrupt = new List<Skill>();
		string text = CheckSkillCanBegin(skill, skillsToInterrupt);
		if (!string.IsNullOrEmpty(text))
		{
			Entity entity3 = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray5<(string, object)> buffer3 = default;
			buffer3[0] = ("技能Id", skillId);
			buffer3[1] = ("技能名", skill.SkillName);
			buffer3[2] = ("当前技能", CurrentSkill?.SkillId);
			buffer3[3] = ("当前技能名", CurrentSkill?.SkillName);
			buffer3[4] = ("原因", text);
			SkillUtils.Log(CombatLog.ELogType.Info, ESkillLogType.Skill, entity3, "BaseSkillComponent.CheckSkillCanBegin条件不满足", buffer3);
			return false;
		}
		if (skillParam.SkipReplaceSkill != true)
		{
			ESkillBeginReplaceResult eSkillBeginReplaceResult = TryReplaceSkillBegin(new SkillBeginReplaceContext
			{
				SourceSkill = skill,
				SourceSkillInfo = skillInfo,
				SkillParam = skillParam,
				SkillsToInterrupt = skillsToInterrupt,
				InterruptSourceSkillTargets = interruptSourceSkillTargets
			});
			if (eSkillBeginReplaceResult != ESkillBeginReplaceResult.NotHandled)
			{
				return eSkillBeginReplaceResult == ESkillBeginReplaceResult.ReplacedSuccess;
			}
		}
		interruptSourceSkillTargets();
		bool flag2 = ActorComp?.IsAutonomousProxy ?? false;
		bool? flag3 = StateMachineComp?.StateMachineGroup?.IsCurrentTaskSkill(skillId);
		if (FightStateComp != null && skillInfo.GroupId == 1 && flag3 != true)
		{
			int num = FightStateComp.TrySwitchSkillState(skill.InterruptLevel, skill.SkillInfo, isLocal: true);
			if (num == 0)
			{
				CombatLog instance2 = CombatLog.Instance;
				Entity entity4 = ((EntityComponent)this).Entity;
				_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
				buffer4[0] = ("技能Id", skillId);
				buffer4[1] = ("技能名", skill.SkillName);
				instance2.Info(CombatLog.EDebugModule.Skill, entity4, "技能释放失败，状态不满足", buffer4);
				return false;
			}
			skill.FightStateHandle = num;
		}
		else
		{
			skill.FightStateHandle = 0;
		}
		SelectTarget(skillParam.Target, skillParam.TargetActor, skillParam.SocketName, skillInfo.SkillTarget, skillInfo.IsLockOn);
		skill.PreContextId = skillParam.ContextId;
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharBeforeSkillWithTarget, skillId, flag2);
		EventSystem.Instance.Emit(EEventName.CharBeforeSkill, ((ObjectBase)((EntityComponent)this).Entity).Id, skillId, flag2);
		switch (TEnumAsByte<ESkillMode>.op_Implicit(skillInfo.SkillMode))
		{
		case ESkillMode.GameplayAbility:
			ContextSkillForAbility = skill;
			if (!AbilityComp.TryActivateAbilityByClass(skill.AbilityClass.ClassStackOnlyPtr))
			{
				Entity entity5 = ((EntityComponent)this).Entity;
				_003C_003Ey__InlineArray3<(string, object)> buffer5 = default;
				buffer5[0] = ("技能Id", skill.SkillId);
				buffer5[1] = ("技能名", skill.SkillName);
				buffer5[2] = ("GaClass", skill.AbilityClass);
				SkillUtils.Log(CombatLog.ELogType.Error, ESkillLogType.Skill, entity5, "BaseSkillComponent.执行GA失败!", buffer5);
				ContextSkillForAbility = null;
				SkillTarget = null;
				SkillTargetSocket = "";
				FightStateComp?.ExitState(skill.FightStateHandle);
				return false;
			}
			break;
		case ESkillMode.Simple:
		{
			DoSkillBegin(skill);
			int montageIndex = skillParam.MontageIndex.GetValueOrDefault();
			if (skill.GetMontageByIndex(montageIndex) != null)
			{
				if (skill.CurrentMontageIndex != -1)
				{
					break;
				}
				if (skill.SkillInfo.MontageDelayOneFrame)
				{
					TimerSystem.Instance.Next((TTimerAction)((float _) =>
					{
						if (skill.Active)
						{
							PlayMontage();
						}
					}), (Stat)null, (string)null);
				}
				else
				{
					PlayMontage();
				}
			}
			else
			{
				DoSkillEnd(skill);
			}
			break;
		}
		case ESkillMode.Code:
		{
			DoSkillBegin(skill);
			CharacterSpecialSkillComponent? specialSkillComp = SpecialSkillComp;
			if (specialSkillComp == null || !specialSkillComp.OnCodeSkillBegin(skill))
			{
				DoSkillEnd(skill);
			}
			break;
		}
		}
		EventSystem.Instance.Emit(EEventName.CharUseSkill, ((ObjectBase)((EntityComponent)this).Entity).Id, skill.SkillId, flag2);
		SceneTeamController.Instance.EmitEvent(((EntityComponent)this).Entity, EEventName.CharUseSkill, ((ObjectBase)((EntityComponent)this).Entity).Id, skill.SkillId, flag2);
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharRecordOperate, SkillTarget, skill.SkillId, skill.SkillGenres);
		BuffComp?.TriggerEvents(EBuffTriggerType.ForSkillStart, BuffComp, new Partial_RequirementPayload
		{
			SkillId = skill.SkillId,
			SkillGenres = skill.SkillGenres
		});
		return true;
		void interruptSourceSkillTargets()
		{
			InterruptSkillsForBeginSkill(skillId, skillsToInterrupt);
		}
	}

	public bool IsSkillInCd(int skillId)
	{
		if (SkillCdComp == null)
		{
			return false;
		}
		return SkillCdComp.IsSkillInCd(skillId);
	}

	public int GetCurrentMontageCorrespondingSkillId()
	{
		UGameplayAbility val = AbilityComp?.GetCurrentWaitAndPlayedMontageCorrespondingGa();
		foreach (var (result, skill2) in LoadedSkills)
		{
			if (skill2.Active && skill2.ActiveAbility == val)
			{
				return result;
			}
		}
		Log.Instance.Warn((ELogModule)29, (ELogAuthor)23, "不存在该GA的技能", new ReadOnlySpan<(string, object)>(("玩家id", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
		return 0;
	}

	public int GetSkillIdWithGroupId(int groupId)
	{
		if (ActivatedSkillGroup.TryGetValue(groupId, out List<Skill> value) && value.Count > 0)
		{
			return value[0]?.SkillId ?? 0;
		}
		return 0;
	}

	public IEnumerable<Skill> GetAllActivatedSkill()
	{
		List<List<Skill>> list = new List<List<Skill>>(ActivatedSkillGroup.Values);
		foreach (List<Skill> item in list)
		{
			Skill[] array = item.ToArray();
			Skill[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				yield return array2[i];
			}
		}
	}

	private void OnHateTargetChanged(int? newEntityId, int? preId)
	{
		Skill currentSkill = CurrentSkill;
		if (currentSkill != null && currentSkill.SkillInfo.SkillTarget.HateOrLockOnChanged)
		{
			SkillTarget = CharacterModel.Instance.GetHandle(newEntityId.GetValueOrDefault());
			SkillTargetSocket = "";
		}
	}

	private void CharOnRoleDead(int id)
	{
		EntityHandle? skillTarget = SkillTarget;
		if (skillTarget != null && skillTarget.Id == id)
		{
			OnTargetDeadOrRemoved();
		}
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		if (SkillTarget == handle)
		{
			OnTargetDeadOrRemoved();
		}
	}

	private void OnTargetDeadOrRemoved()
	{
		Skill currentSkill = CurrentSkill;
		if (currentSkill == null)
		{
			return;
		}
		if (!currentSkill.SkillInfo.SkillTarget.TargetDied)
		{
			SkillTarget = null;
			SkillTargetSocket = "";
		}
		else
		{
			BaseLockOnComponent? lockOnComp = LockOnComp;
			if (lockOnComp != null && ((EntityComponent)lockOnComp).Valid)
			{
				LockOnTargetAndSetShow(currentSkill.SkillInfo.SkillTarget);
			}
			CharacterAiComponent? aiComp = AiComp;
			if (aiComp != null && ((EntityComponent)aiComp).Valid)
			{
				EntityHandle currentTarget = AiComp.AiController.AiHateList.GetCurrentTarget();
				if (currentTarget != null && currentTarget.Id != SkillTarget?.Id)
				{
					SkillTarget = CharacterModel.Instance.GetHandleByEntity((Entity?)(object)currentTarget.Entity);
				}
			}
		}
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharSkillTargetChanged, SkillTarget, SkillTargetSocket);
	}

	private void OnStateInherit(Entity lastEntity, bool _)
	{
		BaseSkillComponent component = lastEntity.GetComponent<BaseSkillComponent>();
		SkillTarget = component.SkillTarget;
		SkillTargetSocket = component.SkillTargetSocket;
	}

	private void OnElevatorMove()
	{
		StopGroup1Skill("电梯开始移动");
	}

	private void SelectTarget(Entity? targetEntity, AActor? targetActor, string? socketName, SSkillTarget skillTargetSetting, bool enableLockOn)
	{
		SkillTarget = null;
		SkillTargetSocket = "";
		if (targetEntity != null || targetActor != null)
		{
			SkillTarget = ((targetEntity != null) ? CharacterModel.Instance.GetHandleByEntity(targetEntity) : ActorUtils.GetEntityByActor(targetActor));
			SkillTargetSocket = socketName ?? "";
			return;
		}
		CharacterAiComponent? aiComp = AiComp;
		if (aiComp != null && ((EntityComponent)aiComp).Valid)
		{
			SkillTarget = AiComp.AiController.AiHateList.GetCurrentTarget();
			SkillTargetSocket = "";
		}
		if (SkillTarget == null)
		{
			BaseLockOnComponent? lockOnComp = LockOnComp;
			if (lockOnComp != null && ((EntityComponent)lockOnComp).Valid)
			{
				LockOnTargetAndSetShow(skillTargetSetting, enableLockOn);
			}
		}
	}

	public void LockOnTargetAndSetShow(SSkillTarget skillTargetSetting, bool enableLockOn = true)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		BaseLockOnComponent? lockOnComp = LockOnComp;
		if (lockOnComp != null && ((EntityComponent)lockOnComp).Valid)
		{
			SkillTargetImpl skillTarget = new SkillTargetImpl
			{
				LockOnConfigId = skillTargetSetting.LockOnConfigId,
				SkillTargetPriority = TEnumAsByte<ESkillTargetPriority>.op_Implicit(skillTargetSetting.SkillTargetPriority),
				ShowTarget = skillTargetSetting.ShowTarget,
				GlobalTarget = skillTargetSetting.GlobalTarget,
				BlackboardKey = skillTargetSetting.BlackboardKey
			};
			LockOnComp.DetectSoftLockTarget(skillTarget, enableLockOn);
			SkillTarget = LockOnComp.GetCurrentTarget();
			SkillTargetSocket = LockOnComp.GetCurrentTargetSocketName();
		}
	}

	private Stat GetBeginSkillStat(int skillId)
	{
		if (!StatBeginSkillMap.ContainsKey(skillId))
		{
			Stat value = null;
			StatBeginSkillMap[skillId] = value;
		}
		return StatBeginSkillMap[skillId];
	}

	public bool SimulatedBeginSkill(int skillId, long targetId, bool isSpecialSkill = false, float moveControlDuration = 0f, long messageId = 0L)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp.IsAutonomousProxy)
		{
			CreatureDataComponent? creatureDataComp = CreatureDataComp;
			if (creatureDataComp != null && creatureDataComp.IsRole())
			{
				CombatLog.Instance.Warn(CombatLog.EDebugModule.Skill, ((EntityComponent)this).Entity, "主控角色不能模拟开始技能", ("技能Id", (object)skillId));
				return false;
			}
		}
		Skill skill = TryGetSkill(skillId);
		if (skill == null)
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, ((EntityComponent)this).Entity, "远端释放不存在的技能", ("技能Id", (object)skillId));
			return false;
		}
		if (skill.AbilityClass != null && skill.AbilityClass.IsChildOf(Ga_Passive_C.StaticClass()))
		{
			CombatLog.Instance.Warn(CombatLog.EDebugModule.Skill, ((EntityComponent)this).Entity, "被动技能不模拟", ("技能Id", (object)skillId));
			return false;
		}
		if (skill.Active && skill.IsSimulated)
		{
			CombatLog.Instance.Warn(CombatLog.EDebugModule.Skill, ((EntityComponent)this).Entity, "重复释放远端技能", ("技能Id", (object)skillId));
		}
		SSkillInfo skillInfo = skill.SkillInfo;
		bool? flag = StateMachineComp?.StateMachineGroup?.IsCurrentTaskSkill(skillId);
		if (FightStateComp != null && skill.SkillInfo.GroupId == 1 && flag != true)
		{
			int num = FightStateComp.TrySwitchSkillState(skill.InterruptLevel, skill.SkillInfo);
			if (num == 0)
			{
				return false;
			}
			skill.FightStateHandle = num;
		}
		else
		{
			skill.FightStateHandle = 0;
		}
		CombatLog instance = CombatLog.Instance;
		Entity entity = ((EntityComponent)this).Entity;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("技能Id", skillId);
		buffer[1] = ("技能名", skill.SkillName);
		buffer[2] = ("特殊技能", isSpecialSkill);
		buffer[3] = ("打断等级", skill.InterruptLevel);
		instance.Info(CombatLog.EDebugModule.Skill, entity, "执行远端技能", buffer);
		if (isSpecialSkill)
		{
			if (skillInfo.GroupId == 1 && CurrentSkill != null)
			{
				InterruptSkill(CurrentSkill, "远端特殊技能");
			}
			ActorComp.SetMoveControlled(controlled: false, moveControlDuration, "远端特殊技能");
		}
		((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>()?.ExitHitState("远端释放技能");
		SceneTeamController.Instance.EmitEvent(((EntityComponent)this).Entity, EEventName.CharUseSkillRemote, ((ObjectBase)((EntityComponent)this).Entity).Id, skill.SkillId);
		ActivateSkill(skillInfo.GroupId, skill);
		skill.SimulatedBeginSkill(messageId);
		if (skillInfo.GroupId == 1)
		{
			IsMainSkillReadyEnd = false;
		}
		SkillTarget = CreatureModel.Instance.GetEntity(targetId);
		return true;
	}

	public void SimulateEndSkill(int skillId)
	{
		if (ActorComp.IsAutonomousProxy)
		{
			CreatureDataComponent? creatureDataComp = CreatureDataComp;
			if (creatureDataComp != null && creatureDataComp.IsRole())
			{
				CombatLog.Instance.Warn(CombatLog.EDebugModule.Skill, ((EntityComponent)this).Entity, "主控角色不能模拟结束技能", ("技能Id", (object)skillId));
				return;
			}
		}
		Skill valueOrDefault = LoadedSkills.GetValueOrDefault(skillId);
		if (valueOrDefault == null)
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, ((EntityComponent)this).Entity, "远端结束不存在的技能", ("技能Id", (object)skillId));
			return;
		}
		if (!valueOrDefault.Active || !valueOrDefault.IsSimulated)
		{
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("技能Id", skillId);
			buffer[1] = ("技能名", valueOrDefault.SkillName);
			instance.Warn(CombatLog.EDebugModule.Skill, entity, "结束远端技能失败，技能未激活或非模拟执行", buffer);
			return;
		}
		CombatLog instance2 = CombatLog.Instance;
		Entity entity2 = ((EntityComponent)this).Entity;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("技能Id", skillId);
		buffer2[1] = ("技能名", valueOrDefault.SkillName);
		instance2.Info(CombatLog.EDebugModule.Skill, entity2, "结束远端技能", buffer2);
		DeactivateSkill(valueOrDefault.SkillInfo.GroupId, valueOrDefault);
		valueOrDefault.EndSkill();
		if (valueOrDefault.SkillInfo.GroupId == 1)
		{
			IsMainSkillReadyEnd = false;
		}
		if (valueOrDefault.SkillInfo.AutonomouslyBySimulate)
		{
			ActorComp.ResetMoveControlled("模拟端结束特殊技能");
		}
		SceneTeamController.Instance.EmitEvent(((EntityComponent)this).Entity, EEventName.OnSkillEnd, ((ObjectBase)((EntityComponent)this).Entity).Id, valueOrDefault.SkillId);
		EventSystem.Instance.Emit(EEventName.OnSkillEnd, ((ObjectBase)((EntityComponent)this).Entity).Id, skillId);
	}

	public long OnActivateAbility(UGameplayAbility ga, bool isCommitSuccess)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (ga is Ga_Passive_C ga_Passive_C)
		{
			if (GaPassiveClassToSkillMap.TryGetValue(ClassExtension.ToClass(((UnrealUObject)ga).GetClass()), out var value))
			{
				ga_Passive_C.当前技能数据名 = value.ToString();
				ga_Passive_C.SkillId = value;
				Skill skill = GetSkill(value);
				if (skill == null)
				{
					Log.Instance.Warn((ELogModule)35, (ELogAuthor)36, "被动GA没找到skill", new ReadOnlySpan<(string, object)>(("skillId", (object)value)));
				}
				else
				{
					SkillMessageController.Instance.UseSkillRequest(((EntityComponent)this).Entity, skill, 0);
				}
			}
			else
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("skillId", value);
				buffer[1] = ("ga", ga);
				instance.Error((ELogModule)35, (ELogAuthor)36, "被动GA没找到skillId", (ReadOnlySpan<(string, object)>)buffer);
			}
			return -1L;
		}
		if (ContextSkillForAbility == null)
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, ((EntityComponent)this).Entity, "GA已启动，但没有找到对应技能", ("GA", (object)ga));
			return -1L;
		}
		ContextSkillForAbility.ActiveAbility = ga;
		int skillId = ContextSkillForAbility.SkillId;
		if (ga is GA_Base_C gA_Base_C)
		{
			gA_Base_C.当前技能数据 = ContextSkillForAbility.SkillInfo;
			gA_Base_C.当前技能数据名 = ContextSkillForAbility.SkillId.ToString();
			gA_Base_C.SkillId = skillId;
		}
		DoSkillBegin(ContextSkillForAbility);
		ContextSkillForAbility = null;
		return skillId;
	}

	public void OnEndAbility(UGameplayAbility ga, bool wasCancelled)
	{
		foreach (Skill item in GetAllActivatedSkill())
		{
			if (item.ActiveAbility == ga)
			{
				DoSkillEnd(item);
				return;
			}
		}
		CombatLog.Instance.Warn(CombatLog.EDebugModule.Skill, ((EntityComponent)this).Entity, "[BaseSkillComponent.OnEndAbility]GA已结束，但没有找到对应技能", ("GA", (object)ga));
	}

	private void DoSkillBegin(Skill skill)
	{
		if (SkillLock.Add(skill.SkillId))
		{
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("技能Id", skill.SkillId);
			buffer[1] = ("技能名", skill.SkillName);
			SkillUtils.Log(CombatLog.ELogType.Debug, ESkillLogType.Skill, entity, "BaseSkillComponent.DoSkillBegin", buffer);
			SSkillInfo skillInfo = GetSkillInfo(skill.SkillId);
			skill.BeginSkill();
			CombatMessageModel.Instance.AddSkillRefCount(skill.CombatMessageId);
			ActivateSkill(skillInfo.GroupId, skill);
			SkillMessageController.Instance.UseSkillRequest(((EntityComponent)this).Entity, skill, SkillTarget?.Id ?? 0);
			BeginSkillBehavior(skill);
			CharacterSkillCdComponent? skillCdComp = SkillCdComp;
			if (skillCdComp != null && skillCdComp.IsMultiSkill(skillInfo))
			{
				SkillCdComp.StartMultiSkill(skill, bCheck: false);
			}
			SkillCdComp?.StartCd(skill.SkillId, skill.SkillGenres);
			if (IsStrengthCostEffective(skillInfo.StrengthCost))
			{
				FormationAttributeController.Instance.AddValue(EFormationAttributeId.Strength, skillInfo.StrengthCost);
			}
			int skillLevelBySkillInfoId = GetSkillLevelBySkillInfoId(skill.SkillId);
			skill.BeginSkillBuffAndTag(skillLevelBySkillInfoId);
			if (skillInfo.GroupId == 1)
			{
				IsMainSkillReadyEnd = false;
				DoSkillBeginMoveAction(skill, skillInfo);
			}
			if (skillInfo.AutonomouslyBySimulate)
			{
				ActorComp.SetMoveControlled(controlled: true, skillInfo.MoveControllerTime, "特殊技能");
			}
			SkillLock.Remove(skill.SkillId);
		}
	}

	public void DoSkillEnd(Skill skill)
	{
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		if (SkillLock.Contains(skill.SkillId))
		{
			return;
		}
		SkillLock.Add(skill.SkillId);
		Entity entity = ((EntityComponent)this).Entity;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("技能Id", skill.SkillId);
		buffer[1] = ("技能名", skill.SkillName);
		SkillUtils.Log(CombatLog.ELogType.Info, ESkillLogType.Skill, entity, "BaseSkillComponent.DoSkillEnd", buffer);
		CombatMessageModel.Instance?.RemoveSkillRefCount(skill.CombatMessageId);
		SSkillInfo skillInfo = skill.SkillInfo;
		EndSkillBehavior(skill);
		if (skillInfo.GroupId == 1)
		{
			IsMainSkillEasyInterrupt = false;
			IsMainSkillReadyEnd = true;
			CurrentPriorityInternal = 0;
			DoSkillEndMoveAction(skillInfo);
		}
		DeactivateSkill(skillInfo.GroupId, skill);
		skill.EndSkill();
		if (skillInfo.GroupId == 1)
		{
			CharacterBuffComponent? buffComp = BuffComp;
			if (buffComp != null && buffComp.HasBuffAuthority())
			{
				BuffComp.RemoveBuff(1101006002L, -1, "技能结束");
			}
			if (TagComp.HasTag(interruptTag))
			{
				TagComp.RemoveTag(interruptTag);
			}
		}
		SkillMessageController.Instance.EndSkillRequest(((EntityComponent)this).Entity, skill.SkillId, skill.EndSkillInfo);
		SceneTeamController.Instance.EmitEvent(((EntityComponent)this).Entity, EEventName.OnSkillEnd, ((ObjectBase)((EntityComponent)this).Entity).Id, skill.SkillId);
		EventSystem.Instance.Emit(EEventName.OnSkillEnd, ((ObjectBase)((EntityComponent)this).Entity).Id, skill.SkillId);
		BuffComp?.TriggerEvents(EBuffTriggerType.ForSkillEnd, BuffComp, new Partial_RequirementPayload
		{
			SkillId = skill.SkillId,
			SkillGenres = skill.SkillGenres
		});
		SkillLock.Remove(skill.SkillId);
		if (skillInfo.SkillMode == TEnumAsByte<ESkillMode>.op_Implicit(ESkillMode.Code))
		{
			SpecialSkillComp?.OnCodeSkillEnd(skill);
		}
		if (PendingReloadSkillIds.Contains(skill.SkillId))
		{
			PendingReloadSkillIds.Remove(skill.SkillId);
			RefreshLoadedSkillById(skill.SkillId);
		}
	}

	private void BeginSkillBehavior(Skill skill)
	{
		BeginSkillBehaviorConditionParam param = new BeginSkillBehaviorConditionParam
		{
			Entity = ((EntityComponent)this).Entity,
			SkillComponent = this,
			Skill = skill
		};
		BeginSkillBehaviorActionParam param2 = new BeginSkillBehaviorActionParam
		{
			Entity = ((EntityComponent)this).Entity,
			SkillComponent = this,
			Skill = skill
		};
		SSkillInfo skillInfo = GetSkillInfo(skill.SkillId);
		for (int i = 0; i < skillInfo.SkillBehaviorGroup.Num(); i++)
		{
			SSkillBehavior sSkillBehavior = skillInfo.SkillBehaviorGroup.Get(i);
			if (SkillBehaviorCondition.SatisfyGroup(sSkillBehavior.SkillBehaviorConditionGroup, sSkillBehavior.SkillBehaviorConditionFormula, param))
			{
				SkillBehaviorAction.BeginGroup(sSkillBehavior.SkillBehaviorActionGroup, param2);
				if (!sSkillBehavior.SkillBehaviorContinue)
				{
					break;
				}
			}
		}
	}

	private void EndSkillBehavior(Skill skill)
	{
		SkillBehaviorAction.End(skill);
	}

	private void ActivateSkill(int groupId, Skill skill)
	{
		if (!ActivatedSkillGroup.ContainsKey(groupId))
		{
			ActivatedSkillGroup[groupId] = new List<Skill>();
		}
		List<Skill> list = ActivatedSkillGroup[groupId];
		if (!list.Contains(skill))
		{
			list.Add(skill);
		}
	}

	private void DeactivateSkill(int groupId, Skill skill)
	{
		if (ActivatedSkillGroup.ContainsKey(groupId))
		{
			ActivatedSkillGroup[groupId].Remove(skill);
		}
	}

	public void SetGaPassiveClassToSkillMap(UClass gaClass, int skillId)
	{
		if (GaPassiveClassToSkillMap.TryGetValue(gaClass, out var value))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("existedSkillId", value);
			buffer[1] = ("curSkillId", skillId);
			instance.Error((ELogModule)29, (ELogAuthor)36, "GaPassiveClass重复,多个Skill用了一个GA", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			GaPassiveClassToSkillMap[gaClass] = skillId;
		}
	}

	public void GiveSkillDebug(int skillId)
	{
		TryGetSkill(skillId);
	}

	public void LogEndSkillReason(BulletEntity bulletEntity, bool hasTough, bool hasCounterAttack)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckIsLoaded())
		{
			return;
		}
		Skill currentSkill = CurrentSkill;
		if (currentSkill != null)
		{
			if (!hasTough)
			{
				currentSkill.EndSkillInfo.Reason = (EEndSkillReason)2;
			}
			if (hasCounterAttack)
			{
				currentSkill.EndSkillInfo.Reason = (EEndSkillReason)3;
			}
			currentSkill.EndSkillInfo.EntityId = bulletEntity.BulletOwner.GetComponent<CreatureDataComponent>().GetCreatureDataId();
			currentSkill.EndSkillInfo.SkillId = bulletEntity.GetBulletInfo().BulletInitParams.SkillId;
			currentSkill.EndSkillInfo.BulletId = bulletEntity.GetBulletInfo().BulletEntityId;
		}
	}

	protected virtual void DoSkillBeginMoveAction(Skill skill, SSkillInfo info)
	{
	}

	protected virtual void DoSkillEndMoveAction(SSkillInfo info)
	{
	}

	protected virtual void OnBeforePlaySkillMontage()
	{
	}

	public virtual UAnimInstance? GetMainAnimInstance()
	{
		return null;
	}

	public void PlaySkillMontage2Server(int skillId, int indexMontage, float rate, string startSection, float startTimeSeconds)
	{
		Skill skill = (LoadedSkills.ContainsKey(skillId) ? LoadedSkills[skillId] : null);
		if (skill != null)
		{
			skill.MontageContextId = CombatMessageModel.Instance.GenMessageId();
			SkillMessageController.Instance.MontageRequest(((EntityComponent)this).Entity, 1, skill.SkillId, SkillTarget?.CreatureDataId ?? 0, indexMontage, rate, startSection, startTimeSeconds, skill.CombatMessageId, skill.MontageContextId);
			UAnimMontage montageByIndex = skill.GetMontageByIndex(indexMontage);
			MontageInfo montageInfo = new MontageInfo
			{
				MontageNames = new List<string>(),
				SkillId = skillId,
				MontageIndex = indexMontage,
				MontageTaskMessageId = skill.MontageContextId
			};
			MontageComp?.PushMontageInfo(montageInfo, montageByIndex);
		}
	}

	public void EndSkillMontage(int skillId, int indexMontage)
	{
	}

	public void SimulatePlayMontage(int skillId, int montageIndex = 0, float speedRatio = 1f, string startSection = "", float startTimeSeconds = 0f, long messageId = 0L)
	{
		if (ActorComp.IsAutonomousProxy)
		{
			CreatureDataComponent? creatureDataComp = CreatureDataComp;
			if (creatureDataComp != null && creatureDataComp.IsRole())
			{
				CombatLog.Instance.Warn(CombatLog.EDebugModule.Skill, ((EntityComponent)this).Entity, "主控角色不能模拟播放蒙太奇", ("技能Id", (object)skillId));
				return;
			}
		}
		Skill skill = (LoadedSkills.TryGetValue(skillId, out Skill value) ? value : null);
		if (skill != null && skill.Active)
		{
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnBeforeSkillSimulateMontage, ((ObjectBase)((EntityComponent)this).Entity).Id, skillId, montageIndex, startTimeSeconds);
			skill.PlayMontage(montageIndex, speedRatio, startSection, startTimeSeconds, null, null, messageId);
		}
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnSkillSimulateMontage, ((ObjectBase)((EntityComponent)this).Entity).Id, skillId, montageIndex, startTimeSeconds);
	}

	public EntityHandle? GetSkillTargetForAns()
	{
		if (!CreatureDataComp.IsRole())
		{
			return SkillTarget;
		}
		Skill currentSkill = CurrentSkill;
		if (currentSkill != null && currentSkill.SkillInfo.IsLockOn)
		{
			return SkillTarget;
		}
		return null;
	}

	public Vector GetCurrentSkillRotateTargetDirect(BaseActorComponent? target, Vector actorLocation)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		Skill? currentSkill = CurrentSkill;
		Nullable val = null;
		if (currentSkill != null)
		{
			val = GetTargetTransform();
		}
		if (val.HasValue)
		{
			Vector direct = Direct;
			FTransformDouble value = val.Value;
			FVectorDouble location = value.GetLocation();
			direct.FromUeVector(ref location);
		}
		else
		{
			Direct.DeepCopy(target.ActorLocationProxy);
		}
		Direct.SubtractionEqual(actorLocation);
		Direct.Normalize(9.99999993922529E-09);
		return Direct;
	}

	public FTransformDouble GetTargetTransform()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (SkillUtils.IsTsActor(SkillTarget))
		{
			string text = SkillTargetSocket;
			if (string.IsNullOrEmpty(text))
			{
				text = "HitCase";
			}
			Nullable targetSocketTransform = SkillUtils.GetTargetSocketTransform((Entity)(object)SkillTarget.Entity, text, (ERelativeTransformSpace)0, "技能", ESocketTransformDefault.CharacterActor);
			if (targetSocketTransform.HasValue)
			{
				return targetSocketTransform.Value;
			}
		}
		return ((Entity)SkillTarget.Entity).GetComponent<BaseActorComponent>().ActorTransform;
	}

	public double GetTargetDistance()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (SkillTarget == null)
		{
			return -1.0;
		}
		FTransformDouble targetTransform = GetTargetTransform();
		Vector tmpVector = TmpVector;
		FVectorDouble location = targetTransform.GetLocation();
		tmpVector.FromUeVector(ref location);
		return Vector.Dist(ActorComp.ActorLocationProxy, TmpVector);
	}

	public IEnumerable<int> GetAllSkillId(EFightDataTableSourceType tableSourceType = EFightDataTableSourceType.All)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		return FightTables.EnumerateSkillIds(tableSourceType, CreatureDataComp.GetEntityType());
	}

	public IEnumerable<int> GetAllSkillId(ESkillDataTableType skillDataTableType)
	{
		return GetAllSkillId((EFightDataTableSourceType)skillDataTableType);
	}

	public IEnumerable<long> GetAllBulletId(EFightDataTableSourceType tableSourceType = EFightDataTableSourceType.All)
	{
		return FightTables.EnumerateBulletIds(tableSourceType);
	}

	public IEnumerable<long> GetAllBulletId(ESkillDataTableType bulletDataTableType)
	{
		return GetAllBulletId((EFightDataTableSourceType)bulletDataTableType);
	}

	public Nullable GetExtraTargetLocation(int skillId)
	{
		return GetSkill(skillId)?.ExtraTargetLocation;
	}

	public bool IsBeforeMainSkillReadyEnd()
	{
		if (CurrentSkill != null && !IsMainSkillEasyInterrupt)
		{
			return !IsMainSkillReadyEnd;
		}
		return false;
	}

	public bool IsCurrentSkillBeginning()
	{
		Skill currentSkill = CurrentSkill;
		if (currentSkill == null)
		{
			return false;
		}
		return IsSkillBeginning(currentSkill.SkillId);
	}

	public bool IsSkillBeginning(int skillId)
	{
		bool value = default;
		return (SkillBeginningMap != null && SkillBeginningMap.TryGetValue(skillId, out value)) & value;
	}

	public void NeedBroadcastSkillBeginEvent(bool need)
	{
		IsNeedBroadcastSkillBeginEvent = need;
		if (!need)
		{
			SkillBeginningMap?.Clear();
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		BaseSkillComponent baseSkillComponent = (BaseSkillComponent)(object)componentTemplate;
		if (baseSkillComponent.StatBeginSkillMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StatBeginSkillMap), "StatBeginSkillMap"))
		{
			return false;
		}
		IsLoaded = baseSkillComponent.IsLoaded;
		IsAutonomousProxy = baseSkillComponent.IsAutonomousProxy;
		if (baseSkillComponent.LoadedSkills != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LoadedSkills), "LoadedSkills"))
		{
			return false;
		}
		if (baseSkillComponent.LoadedSkillSources != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LoadedSkillSources), "LoadedSkillSources"))
		{
			return false;
		}
		if (baseSkillComponent.PendingReloadSkillIds != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<int>(PendingReloadSkillIds), "PendingReloadSkillIds"))
		{
			return false;
		}
		if (baseSkillComponent.ExternalSkillTableListeners != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ExternalSkillTableListeners), "ExternalSkillTableListeners"))
		{
			return false;
		}
		if (baseSkillComponent.ActivatedSkillGroup != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActivatedSkillGroup), "ActivatedSkillGroup"))
		{
			return false;
		}
		if (baseSkillComponent.SkillLock != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<int>(SkillLock), "SkillLock"))
		{
			return false;
		}
		InterruptSkillScopeLock = baseSkillComponent.InterruptSkillScopeLock;
		if (baseSkillComponent.StartOnGivenList != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StartOnGivenList), "StartOnGivenList"))
		{
			return false;
		}
		if (baseSkillComponent.SkillWaitingBeginList != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillWaitingBeginList), "SkillWaitingBeginList"))
		{
			return false;
		}
		if (baseSkillComponent.SkillBeginReplacerSet != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<ISkillBeginReplacer>(SkillBeginReplacerSet), "SkillBeginReplacerSet"))
		{
			return false;
		}
		if (baseSkillComponent.ContextSkillForAbility == null)
		{
			ContextSkillForAbility = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ContextSkillForAbility), "ContextSkillForAbility"))
		{
			return false;
		}
		if (baseSkillComponent.FightTables == null)
		{
			FightTables = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FightTables), "FightTables"))
		{
			return false;
		}
		if (baseSkillComponent.SkillNameToIdMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillNameToIdMap), "SkillNameToIdMap"))
		{
			return false;
		}
		DtSkillDebugMode = baseSkillComponent.DtSkillDebugMode;
		if (baseSkillComponent.DtKuroBulletInfo == null)
		{
			DtKuroBulletInfo = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DtKuroBulletInfo), "DtKuroBulletInfo"))
		{
			return false;
		}
		if (baseSkillComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		if (baseSkillComponent.AttrComp == null)
		{
			AttrComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AttrComp), "AttrComp"))
		{
			return false;
		}
		if (baseSkillComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (baseSkillComponent.BuffComp == null)
		{
			BuffComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BuffComp), "BuffComp"))
		{
			return false;
		}
		if (baseSkillComponent.AbilityComp == null)
		{
			AbilityComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AbilityComp), "AbilityComp"))
		{
			return false;
		}
		if (baseSkillComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (baseSkillComponent.FrozenComp == null)
		{
			FrozenComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FrozenComp), "FrozenComp"))
		{
			return false;
		}
		if (baseSkillComponent.LockOnComp == null)
		{
			LockOnComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LockOnComp), "LockOnComp"))
		{
			return false;
		}
		if (baseSkillComponent.RoleGrowComp == null)
		{
			RoleGrowComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RoleGrowComp), "RoleGrowComp"))
		{
			return false;
		}
		if (baseSkillComponent.AiComp == null)
		{
			AiComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AiComp), "AiComp"))
		{
			return false;
		}
		if (baseSkillComponent.TimeScaleComp == null)
		{
			TimeScaleComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TimeScaleComp), "TimeScaleComp"))
		{
			return false;
		}
		if (baseSkillComponent.SkillCdComp == null)
		{
			SkillCdComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillCdComp), "SkillCdComp"))
		{
			return false;
		}
		if (baseSkillComponent.FightStateComp == null)
		{
			FightStateComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FightStateComp), "FightStateComp"))
		{
			return false;
		}
		if (baseSkillComponent.StateMachineComp == null)
		{
			StateMachineComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StateMachineComp), "StateMachineComp"))
		{
			return false;
		}
		if (baseSkillComponent.MontageComp == null)
		{
			MontageComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MontageComp), "MontageComp"))
		{
			return false;
		}
		if (baseSkillComponent.PreloadComponent == null)
		{
			PreloadComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PreloadComponent), "PreloadComponent"))
		{
			return false;
		}
		if (baseSkillComponent.AnimationComponent == null)
		{
			AnimationComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimationComponent), "AnimationComponent"))
		{
			return false;
		}
		if (baseSkillComponent.SpecialSkillComp == null)
		{
			SpecialSkillComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SpecialSkillComp), "SpecialSkillComp"))
		{
			return false;
		}
		if (baseSkillComponent.Direct != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Direct), "Direct"))
		{
			return false;
		}
		if (baseSkillComponent.TmpVector != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector), "TmpVector"))
		{
			return false;
		}
		if (baseSkillComponent.TmpRotator != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpRotator), "TmpRotator"))
		{
			return false;
		}
		if (baseSkillComponent.TmpTransform != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpTransform), "TmpTransform"))
		{
			return false;
		}
		if (baseSkillComponent.AnimNotifyStateSkillRotateStyle == null)
		{
			AnimNotifyStateSkillRotateStyle = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimNotifyStateSkillRotateStyle), "AnimNotifyStateSkillRotateStyle"))
		{
			return false;
		}
		if (baseSkillComponent.SkillRotateTarget == null)
		{
			SkillRotateTarget = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillRotateTarget), "SkillRotateTarget"))
		{
			return false;
		}
		if (baseSkillComponent.SkillBeginningMap == null)
		{
			SkillBeginningMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillBeginningMap), "SkillBeginningMap"))
		{
			return false;
		}
		IsNeedBroadcastSkillBeginEvent = baseSkillComponent.IsNeedBroadcastSkillBeginEvent;
		if (baseSkillComponent.SkillTarget == null)
		{
			SkillTarget = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillTarget), "SkillTarget"))
		{
			return false;
		}
		SkillTargetSocket = baseSkillComponent.SkillTargetSocket;
		IsMainSkillEasyInterrupt = baseSkillComponent.IsMainSkillEasyInterrupt;
		IsMainSkillReadyEnd = baseSkillComponent.IsMainSkillReadyEnd;
		SkillCanRotateInternal = baseSkillComponent.SkillCanRotateInternal;
		SkillRotateSpeedInternal = baseSkillComponent.SkillRotateSpeedInternal;
		SkillRotateToTargetInternal = baseSkillComponent.SkillRotateToTargetInternal;
		if (baseSkillComponent.IgnoreSocketName == null)
		{
			IgnoreSocketName = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<string>(IgnoreSocketName), "IgnoreSocketName"))
		{
			return false;
		}
		CurrentPriorityInternal = baseSkillComponent.CurrentPriorityInternal;
		if (baseSkillComponent.GaPassiveClassToSkillMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GaPassiveClassToSkillMap), "GaPassiveClassToSkillMap"))
		{
			return false;
		}
		return true;
	}
}
