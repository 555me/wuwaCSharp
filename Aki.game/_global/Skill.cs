using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Abilities.GA;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.CombatMessage;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class Skill
{
	public enum ESkillEffectType
	{
		None,
		UnDetach,
		Detach,
		DetachEnd,
		DetachDestroy,
		UnDetachEnd,
		UnDetachDestroy
	}

	private interface ISkillEffect
	{
		int EffectHandle { get; set; }

		FName BoneName { get; set; }

		float WhenSkillEndEnableTime { get; set; }
	}

	private class SkillEffect : ISkillEffect
	{
		public int EffectHandle { get; set; }

		public FName BoneName
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		public float WhenSkillEndEnableTime { get; set; }
	}

	private readonly Stat StatAddSpecTag = Stat.Create("Add Spec Tag", "", "");

	private readonly Stat StatAddInSkillTag = Stat.Create("Add InSkill Tag", "", "");

	private readonly Stat StatAddSpecBuff = Stat.Create("Add Spec Buff", "", "");

	private readonly Stat StatRemoveSpecBuff = Stat.Create("Remove Spec Buff", "", "");

	private readonly Stat StatRemoveSpecBuffTag = Stat.Create("Remove Spec Buff&Tag", "", "");

	private readonly Stat StatRemoveInSkillTag = Stat.Create("Remove InSkill Tag", "", "");

	private readonly Stat StatAddSpecEndBuff = Stat.Create("Add Spec EndBuff", "", "");

	private readonly Stat StatRemoveSpecEndBuff = Stat.Create("Remove Spec EndBuff", "", "");

	public UGameplayAbility? ActiveAbility;

	private UAsyncTaskPlayMontageAndWait? ActiveMontageTask;

	private Action<bool>? MontageCallback;

	public long? MontageContextId;

	public long? PreContextId;

	private long? CombatMessageIdInternal;

	public ISkillBattleContext? BattleContext;

	public long? SkillBehaviorAnimNotifyMessageId;

	public int FightStateHandle;

	private int SkillIdInternal;

	private bool ActiveInternal;

	private bool IsSimulatedInternal;

	private SSkillInfo? SkillInfoInternal;

	public GroupSkillCdInfo? GroupSkillCdInfo;

	private readonly List<int> SkillTagIdsInternal = new List<int>();

	private readonly List<ESkillGenre> SkillGenresInternal = new List<ESkillGenre>();

	private int VisionTagId;

	private UClass? AbilityClassInternal;

	private FGameplayAbilitySpecHandle? AbilityHandle;

	private UAnimMontage[]? LoadedMontagesInternal;

	public const int MONTAGE_INVALID_INDEX = -1;

	public const int MONTAGE_DEFAULT_INDEX = 0;

	private const float SPECIAL_SKILL_MIN_IMMUNE_FALL_DAMAGE_TIME = 10f;

	private const float MONTAGE_BLEND_TIME = 0.2f;

	private const string BURST_LOCK_KEY = "Skill.BurstLock";

	public int CurrentMontageIndex = -1;

	public int NeedPlayMontageIndex = -1;

	private readonly List<int> ActiveBuffHandles = new List<int>();

	private readonly Dictionary<ESkillEffectType, List<ISkillEffect>> EffectsAttached = new Dictionary<ESkillEffectType, List<ISkillEffect>>();

	private readonly HashSet<EEffectHiddenReason> EffectHiddenReasons = new HashSet<EEffectHiddenReason>();

	private TimerHandle? BurstLockTimer;

	private int InterruptLevelInternal;

	public Nullable ExtraTargetLocation;

	private int SkillLevel;

	public EndSkillInfo? EndSkillInfo;

	private BaseSkillComponent? SkillComp;

	private CharacterBuffComponent? BuffComp;

	private BaseTagComponent? TagComp;

	private CharacterActorComponent? ActorComp;

	private CharacterMontageComponent? MontageComp;

	private PawnTimeScaleComponent? TimeScaleComp;

	private bool IsInCommonSkillDt;

	public long? CombatMessageId
	{
		get
		{
			return CombatMessageIdInternal;
		}
		private set
		{
			CombatMessageIdInternal = value;
			AddBattleFlag.ApplyEffects(((EntityComponent)SkillComp).Entity, this);
			if (BattleContext != null)
			{
				BattleContext.VisionId = GetVisionId();
			}
		}
	}

	public int SkillId => SkillIdInternal;

	public bool Active => ActiveInternal;

	public bool IsSimulated => IsSimulatedInternal;

	public SSkillInfo? SkillInfo => SkillInfoInternal;

	public string SkillName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			SSkillInfo? skillInfoInternal = SkillInfoInternal;
			return ((skillInfoInternal != null) ? ((object)skillInfoInternal.SkillName/*cast due to constrained. prefix*/).ToString() : null) ?? "";
		}
	}

	public IReadOnlyList<int> SkillTagIds => SkillTagIdsInternal;

	public IReadOnlyList<ESkillGenre> SkillGenres => SkillGenresInternal;

	public UClass? AbilityClass => AbilityClassInternal;

	public int InterruptLevel
	{
		get
		{
			return InterruptLevelInternal;
		}
		set
		{
			InterruptLevelInternal = value;
		}
	}

	public UAnimMontage? GetMontageByIndex(int index)
	{
		if (LoadedMontagesInternal == null)
		{
			return null;
		}
		if (index < 0 || index >= LoadedMontagesInternal.Length)
		{
			return null;
		}
		return LoadedMontagesInternal[index];
	}

	public void SetMontageByIndex(int index, UAnimMontage montage)
	{
		if (LoadedMontagesInternal == null)
		{
			LoadedMontagesInternal = new UAnimMontage[SkillInfo.MontagePaths.Num()];
		}
		if (index < LoadedMontagesInternal.Length)
		{
			LoadedMontagesInternal[index] = montage;
		}
	}

	public UAnimMontage[]? GetLoadedMontages()
	{
		return LoadedMontagesInternal;
	}

	public int GetPlayingMontageIndex()
	{
		BaseSkillComponent? skillComp = SkillComp;
		object obj;
		if (skillComp == null)
		{
			obj = null;
		}
		else
		{
			UAnimInstance? mainAnimInstance = skillComp.GetMainAnimInstance();
			obj = ((mainAnimInstance != null) ? mainAnimInstance.GetCurrentActiveMontage() : null);
		}
		UAnimMontage val = (UAnimMontage)obj;
		if (val != null && LoadedMontagesInternal != null)
		{
			for (int i = 0; i < LoadedMontagesInternal.Length; i++)
			{
				if (LoadedMontagesInternal[i] == val)
				{
					return i;
				}
			}
		}
		return CurrentMontageIndex;
	}

	public void Initialize(int skillId, SSkillInfo skillInfo, BaseSkillComponent skillComponent)
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		SkillComp = skillComponent;
		BuffComp = ((EntityComponent)skillComponent).Entity.GetComponent<CharacterBuffComponent>();
		TagComp = ((EntityComponent)skillComponent).Entity.GetComponent<BaseTagComponent>();
		ActorComp = ((EntityComponent)skillComponent).Entity.GetComponent<CharacterActorComponent>();
		MontageComp = ((EntityComponent)skillComponent).Entity.GetComponent<CharacterMontageComponent>();
		TimeScaleComp = ((EntityComponent)skillComponent).Entity.GetComponent<PawnTimeScaleComponent>();
		SkillIdInternal = skillId;
		SkillInfoInternal = skillInfo;
		ActiveInternal = false;
		EndSkillInfo = new EndSkillInfo();
		InterruptLevelInternal = skillInfo.InterruptLevel;
		VisionTagId = 0;
		UDataTable fightDataTable = skillComponent.GetFightDataTable(EFightDataTableKind.Skill, EFightDataTableSourceType.Common);
		if (fightDataTable != null)
		{
			IsInCommonSkillDt = (UnrealScriptStructProxy)(object)DataTableUtil.GetDataTableRow<SSkillInfo>(fightDataTable, skillId.ToString()) != (UnrealScriptStructProxy)null;
		}
		SkillGenresInternal.Clear();
		SkillGenresInternal.AddRange(SkillUtils.GetSkillGenres(skillInfo));
		for (int num = skillInfo.SkillTag.Num() - 1; num >= 0; num--)
		{
			int num2 = GameplayTagExtensions.TagId(skillInfo.SkillTag.Get(num));
			if (GameplayTagUtils.IsChildTag(num2, VisionTriggerTag.Value))
			{
				VisionTagId = num2;
			}
			SkillTagIdsInternal.Add(num2);
		}
		if (skillInfo.SkillMode == TEnumAsByte<ESkillMode>.op_Implicit(ESkillMode.GameplayAbility))
		{
			LoadAbility();
		}
		LoadMontage();
	}

	public bool Clear()
	{
		if (Active)
		{
			EndSkill();
		}
		ClearBurstLockTimer();
		if ((UnrealScriptStructProxy)(object)AbilityHandle != (UnrealScriptStructProxy)null)
		{
			((EntityComponent)SkillComp).Entity.GetComponent<BaseAbilityComponent>().ClearAbility(AbilityHandle);
			AbilityHandle = null;
		}
		SkillComp = null;
		BuffComp = null;
		TagComp = null;
		SkillInfoInternal = null;
		SkillGenresInternal.Clear();
		ActiveAbility = null;
		ActiveMontageTask = null;
		ActiveInternal = false;
		GroupSkillCdInfo = null;
		LoadedMontagesInternal = null;
		AbilityClassInternal = null;
		NeedPlayMontageIndex = -1;
		return true;
	}

	private void LoadAbility()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		string text = ((object)((FSoftObjectPath)SkillInfo.SkillGA).AssetPathName/*cast due to constrained. prefix*/).ToString();
		if (!string.IsNullOrEmpty(text) && text != "None")
		{
			text = ActorComp?.GetReplaceEffect(text) ?? text;
			AbilityClassInternal = (UClass?)(object)ResourceSystem.Instance.GetLoadedAsset<UBlueprintGeneratedClass>(text);
			if (AbilityClassInternal != null)
			{
				GA_Base_C gA_Base_C = UKuroStaticLibrary.GetDefaultObject(AbilityClassInternal.ClassStackOnlyPtr) as GA_Base_C;
				if (AbilityClassInternal.IsChildOf(Ga_Passive_C.StaticClass()))
				{
					SkillComp.SetGaPassiveClassToSkillMap(AbilityClassInternal, SkillId);
					CombatMessageId = GetGaPassiveSkillMessage();
				}
				else if (((UGameplayAbility)gA_Base_C).AbilityTriggers != null && ((UGameplayAbility)gA_Base_C).AbilityTriggers.Num() > 0)
				{
					CombatLog instance = CombatLog.Instance;
					Entity entity = ((EntityComponent)SkillComp).Entity;
					_003C_003Ey__InlineArray4<(string, object)> buffer = default;
					buffer[0] = ("技能Id", SkillId);
					buffer[1] = ("技能名", SkillName);
					buffer[2] = ("GA", SkillInfo.SkillGA);
					buffer[3] = ("GA Path", text);
					instance.Error(CombatLog.EDebugModule.Skill, entity, "被动技能未继承自Ga_Passive", buffer);
				}
				GiveAbility();
				if (((UBaseGameplayAbility)gA_Base_C).StartOnGiven)
				{
					SkillComp.StartOnGivenList.Add(SkillId);
				}
			}
			else
			{
				CombatLog instance2 = CombatLog.Instance;
				Entity entity2 = ((EntityComponent)SkillComp).Entity;
				_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
				buffer2[0] = ("技能Id", SkillId);
				buffer2[1] = ("技能名", SkillName);
				buffer2[2] = ("GA", SkillInfo.SkillGA);
				buffer2[3] = ("GA Path", text);
				instance2.Error(CombatLog.EDebugModule.Skill, entity2, "加载技能GA失败，GA未加载", buffer2);
			}
		}
		else
		{
			CombatLog instance3 = CombatLog.Instance;
			Entity entity3 = ((EntityComponent)SkillComp).Entity;
			_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
			buffer3[0] = ("技能Id", SkillId);
			buffer3[1] = ("技能名", SkillName);
			buffer3[2] = ("GA", SkillInfo.SkillGA);
			buffer3[3] = ("GA Path", text);
			instance3.Error(CombatLog.EDebugModule.Skill, entity3, "加载技能GA失败，GA路径为空", buffer3);
		}
	}

	private void GiveAbility()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (AbilityClassInternal != null)
		{
			BaseAbilityComponent component = ((EntityComponent)SkillComp).Entity.GetComponent<BaseAbilityComponent>();
			AbilityHandle = component.GetAbility(AbilityClassInternal.ClassStackOnlyPtr);
		}
	}

	private void LoadMontage()
	{
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		if (SkillInfo.Animations.Num() > 0)
		{
			LoadedMontagesInternal = new UAnimMontage[SkillInfo.Animations.Num()];
			BaseSkillComponent? skillComp = SkillComp;
			CharacterActorComponent characterActorComponent = ((skillComp != null) ? ((EntityComponent)skillComp).Entity.GetComponent<CharacterActorComponent>() : null);
			for (int i = 0; i < SkillInfo.Animations.Num(); i++)
			{
				FSoftObjectPath montageSoftObjectPath = SkillInfo.Animations.Get(i);
				if (!ObjectUtils.SoftObjectPathIsValid(montageSoftObjectPath))
				{
					CombatLog instance = CombatLog.Instance;
					Entity entity = ((EntityComponent)SkillComp).Entity;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("技能Id", SkillId);
					buffer[1] = ("技能名", SkillName);
					buffer[2] = ("索引", i);
					instance.Warn(CombatLog.EDebugModule.Skill, entity, "蒙太奇软路径对象无效，请设置Animations蒙太奇软路径对象", buffer);
					continue;
				}
				int index = i;
				string text = ((object)montageSoftObjectPath.AssetPathName/*cast due to constrained. prefix*/).ToString();
				if (characterActorComponent != null)
				{
					text = characterActorComponent.GetReplaceMontage(text) ?? text;
				}
				UAnimMontage loadedAsset = ResourceSystem.Instance.GetLoadedAsset<UAnimMontage>(text);
				if (loadedAsset == null || !((UnrealObject)loadedAsset).IsValid())
				{
					ResourceSystem.Instance.LoadAsync<UAnimMontage>(text, (Action<UAnimMontage, string>)((UAnimMontage? montage, string _) =>
					{
						//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
						if (montage == null || !((UnrealObject)montage).IsValid())
						{
							CombatLog instance4 = CombatLog.Instance;
							Entity entity4 = ((EntityComponent)SkillComp).Entity;
							_003C_003Ey__InlineArray4<(string, object)> buffer4 = default;
							buffer4[0] = ("技能Id", SkillId);
							buffer4[1] = ("技能名", SkillName);
							buffer4[2] = ("索引", index);
							buffer4[3] = ("AssetNamePath", montageSoftObjectPath.AssetPathName);
							instance4.Warn(CombatLog.EDebugModule.Skill, entity4, "蒙太奇加载失败，请检查Animations蒙太奇软路径对象", buffer4);
						}
						else if (LoadedMontagesInternal != null)
						{
							LoadedMontagesInternal[index] = montage;
						}
					}), 100, "js_undefined");
				}
				else
				{
					LoadedMontagesInternal[index] = loadedAsset;
				}
			}
			return;
		}
		TArray<string> montagePaths = SkillInfo.MontagePaths;
		if (montagePaths.Num() <= 0)
		{
			return;
		}
		bool flag = false;
		LoadedMontagesInternal = new UAnimMontage[montagePaths.Num()];
		for (int num = 0; num < montagePaths.Num(); num++)
		{
			string text2 = montagePaths.Get(num);
			if (string.IsNullOrEmpty(text2))
			{
				flag = true;
				CombatLog instance2 = CombatLog.Instance;
				Entity entity2 = ((EntityComponent)SkillComp).Entity;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("技能Id", SkillId);
				buffer2[1] = ("技能名", SkillName);
				buffer2[2] = ("索引", num);
				instance2.Error(CombatLog.EDebugModule.Skill, entity2, "蒙太奇路径为空，请设置MontagePaths蒙太奇路径", buffer2);
			}
			if (flag)
			{
				break;
			}
			UAnimMontage val = MontageComp?.GetMontageByName(text2, includeMorphMontage: true, replaceMorphMontage: true);
			if (val != null)
			{
				LoadedMontagesInternal[num] = val;
				continue;
			}
			CombatLog instance3 = CombatLog.Instance;
			Entity entity3 = ((EntityComponent)SkillComp).Entity;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("技能Id", SkillId);
			buffer3[1] = ("技能名", SkillName);
			buffer3[2] = ("索引", num);
			instance3.Warn(CombatLog.EDebugModule.Skill, entity3, "蒙太奇未加载", buffer3);
		}
	}

	public void AttachEffect(int effect, ESkillEffectType type, FName boneName, float whenSkillEndEnableTime)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (!EffectsAttached.TryGetValue(type, out List<ISkillEffect> value))
		{
			value = new List<ISkillEffect>();
			EffectsAttached[type] = value;
		}
		SkillEffect item = new SkillEffect
		{
			BoneName = boneName,
			EffectHandle = effect,
			WhenSkillEndEnableTime = whenSkillEndEnableTime
		};
		value.Add(item);
		if (EffectHiddenReasons.Count > 0 && EffectSystem.Instance.IsValid(effect))
		{
			EffectSystem.Instance.SetEffectHidden(effect, bHidden: true, "Skill");
		}
	}

	private void CloseEffect(ESkillEffectType type, int handleId, float whenSkillEndEnableTime)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		if (!EffectSystem.Instance.IsValid(handleId))
		{
			return;
		}
		EffectSystem.Instance.SetTimeScale(handleId, 1f);
		if (whenSkillEndEnableTime > 0f && EffectSystem.Instance.GetTotalPassTime(handleId) > whenSkillEndEnableTime)
		{
			return;
		}
		AActor sureEffectActor = EffectSystem.Instance.GetSureEffectActor(handleId);
		EDetachmentRule val = (EDetachmentRule)1;
		switch (type)
		{
		case ESkillEffectType.Detach:
			if (sureEffectActor != null)
			{
				sureEffectActor.K2_DetachFromActor(val, val, val);
			}
			EffectUtil.ListenForeverTimeScale(handleId, TimeScaleComp);
			EffectSystem.Instance.StopEffectById(handleId, "[Skill.EffectsProcess] Detach", immediately: false);
			break;
		case ESkillEffectType.DetachDestroy:
			if (sureEffectActor != null)
			{
				sureEffectActor.K2_DetachFromActor(val, val, val);
				EffectSystem.Instance.StopEffectById(handleId, "[Skill.EffectsProcess] DetachDestroy", immediately: true);
			}
			break;
		case ESkillEffectType.DetachEnd:
			if (sureEffectActor != null)
			{
				sureEffectActor.K2_DetachFromActor(val, val, val);
				EffectUtil.ListenForeverTimeScale(handleId, TimeScaleComp);
				EffectSystem.Instance.StopEffectById(handleId, "[Skill.EffectsProcess] DetachEnd", immediately: false);
			}
			break;
		case ESkillEffectType.UnDetachDestroy:
			EffectSystem.Instance.StopEffectById(handleId, "[Skill.EffectsProcess] UnDetachDestroy", immediately: true);
			break;
		case ESkillEffectType.UnDetachEnd:
			EffectUtil.ListenForeverTimeScale(handleId, TimeScaleComp);
			EffectSystem.Instance.StopEffectById(handleId, "[Skill.EffectsProcess] UnDetachEnd", immediately: false);
			break;
		}
	}

	private void ClearEffects()
	{
		if (EffectsAttached == null)
		{
			return;
		}
		foreach (KeyValuePair<ESkillEffectType, List<ISkillEffect>> item in EffectsAttached)
		{
			List<ISkillEffect> value = item.Value;
			for (int num = value.Count - 1; num >= 0; num--)
			{
				ISkillEffect skillEffect = value[num];
				value.RemoveAt(num);
				int effectHandle = skillEffect.EffectHandle;
				CloseEffect(item.Key, effectHandle, skillEffect.WhenSkillEndEnableTime);
			}
		}
		EffectsAttached.Clear();
	}

	public bool BeginSkill()
	{
		if (Active)
		{
			return false;
		}
		CurrentMontageIndex = -1;
		ActiveInternal = true;
		IsSimulatedInternal = false;
		CombatMessageId = CombatMessageModel.Instance.GenMessageId();
		MontageContextId = null;
		EndSkillInfo?.Reset();
		return true;
	}

	public void BeginSkillBuffAndTag(int skillLevel)
	{
		SkillLevel = skillLevel;
		if (!IsSimulated)
		{
			StartBurstLockTimer();
		}
		if (BuffComp != null)
		{
			int item = BuffComp.AddTagWithReturnHandle(SkillTagIds);
			ActiveBuffHandles.Add(item);
		}
		if (TagComp != null && SkillInfo.GroupId == 1)
		{
			if (SkillInfo.IsFullBodySkill)
			{
				TagComp.AddTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中.全身动作"]);
			}
			else
			{
				TagComp.AddTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中.部分动作"]);
			}
		}
		if (BuffComp == null || IsSimulated)
		{
			return;
		}
		if (SkillComp.IsStrengthCostEffective(SkillInfo.StrengthCost))
		{
			int item2 = BuffComp.AddBuffLocal(3015L, new AddBuffParam
			{
				InstigatorId = BuffComp.CreatureDataId,
				Reason = $"技能{SkillId}存在体力消耗",
				PreMessageId = CombatMessageId
			});
			ActiveBuffHandles.Add(item2);
		}
		int item3 = BuffComp.AddAttributeRateModifierLocal((EAttributeType)107, SkillInfo.ToughRatio - 1f, $"技能{SkillId}技能状态韧性系数");
		ActiveBuffHandles.Add(item3);
		float num = SkillInfo.ImmuneFallDamageTime;
		bool flag = SkillInfo.GroupId == 1;
		if (flag)
		{
			BaseSkillComponent? skillComp = SkillComp;
			if (((skillComp != null) ? ((EntityComponent)skillComp).Entity : null) != null && ((((EntityComponent)SkillComp).Entity.GetComponent<CreatureDataComponent>()?.IsRole() ?? false) & flag) && !IsInCommonSkillDt)
			{
				num = ((num < 10f) ? 10f : num);
			}
		}
		if (flag && num > 0f)
		{
			int item4 = BuffComp.AddBuffLocal(3098L, new AddBuffParam
			{
				InstigatorId = BuffComp.CreatureDataId,
				Duration = num,
				Reason = $"技能{SkillId}跌落伤害保护",
				PreMessageId = CombatMessageId
			});
			ActiveBuffHandles.Add(item4);
		}
		for (int i = 0; i < SkillInfo.SkillBuff.Num(); i++)
		{
			int item5 = BuffComp.AddBuffLocal(SkillInfo.SkillBuff.Get(i), new AddBuffParam
			{
				InstigatorId = BuffComp.CreatureDataId,
				Level = skillLevel,
				Reason = $"技能{SkillId}通过技能期间生效的GE添加",
				PreMessageId = CombatMessageId
			});
			ActiveBuffHandles.Add(item5);
		}
		for (int j = 0; j < SkillInfo.SkillStartBuff.Num(); j++)
		{
			BuffComp.AddBuff(SkillInfo.SkillStartBuff.Get(j), new AddBuffParam
			{
				InstigatorId = BuffComp.CreatureDataId,
				Level = skillLevel,
				Reason = $"技能{SkillId}开始时添加",
				PreMessageId = CombatMessageId
			});
		}
		for (int k = 0; k < SkillInfo.StartRemoveBuffIds.Num(); k++)
		{
			BuffComp.RemoveBuff(SkillInfo.StartRemoveBuffIds.Get(k), -1, $"技能{SkillId}开始时移除", CombatMessageId);
		}
	}

	public bool EndSkill()
	{
		if (!Active)
		{
			return false;
		}
		ClearBurstLockTimer();
		InterruptLevel = SkillInfo.InterruptLevel;
		ActiveInternal = false;
		ActiveAbility = null;
		SkillComp.FightStateComp?.ExitState(FightStateHandle);
		ClearMontage();
		ClearEffects();
		EffectHiddenReasons.Clear();
		foreach (int activeBuffHandle in ActiveBuffHandles)
		{
			BuffComp?.RemoveBuffByHandle(activeBuffHandle, -1, "技能结束移除");
		}
		ActiveBuffHandles.Clear();
		if (TagComp != null && SkillInfo.GroupId == 1)
		{
			if (SkillInfo.IsFullBodySkill)
			{
				TagComp.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中.全身动作"]);
			}
			else
			{
				TagComp.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中.部分动作"]);
			}
		}
		SkillBehaviorAnimNotifyMessageId = null;
		if (BuffComp != null && !IsSimulated)
		{
			for (int i = 0; i < SkillInfo.SkillEndBuff.Num(); i++)
			{
				BuffComp.AddBuff(SkillInfo.SkillEndBuff.Get(i), new AddBuffParam
				{
					InstigatorId = BuffComp.CreatureDataId,
					Level = SkillLevel,
					Reason = $"技能{SkillId}结束时添加",
					PreMessageId = CombatMessageId
				});
			}
			for (int j = 0; j < SkillInfo.EndRemoveBuffIds.Num(); j++)
			{
				BuffComp.RemoveBuff(SkillInfo.EndRemoveBuffIds.Get(j), -1, $"技能{SkillId}结束时移除", CombatMessageId);
			}
		}
		NeedPlayMontageIndex = -1;
		return true;
	}

	public bool SimulatedBeginSkill(long messageId)
	{
		if (Active)
		{
			return false;
		}
		ActiveInternal = true;
		IsSimulatedInternal = true;
		CombatMessageId = messageId;
		NeedPlayMontageIndex = -1;
		BeginSkillBuffAndTag(0);
		return true;
	}

	public void SetTimeDilation(PawnTimeScaleComponent timeScaleComp, float timeDilation)
	{
		foreach (List<ISkillEffect> value in EffectsAttached.Values)
		{
			if (value == null)
			{
				continue;
			}
			foreach (ISkillEffect item in value)
			{
				if (EffectSystem.Instance.IsValid(item.EffectHandle))
				{
					EffectUtil.SetEffectTimeScale(item.EffectHandle, timeScaleComp, timeDilation);
				}
			}
		}
	}

	public bool PlayMontage(int index, float rate, string startSection, float startTime, Action<bool>? onCompleted = null, Action<bool>? onBlendOut = null, long? messageId = null)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		UAnimMontage montageByIndex = GetMontageByIndex(index);
		if (montageByIndex == null || !((UnrealObject)montageByIndex).IsValid())
		{
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)SkillComp).Entity;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("技能id:", SkillId);
			buffer[1] = ("技能名:", SkillName);
			buffer[2] = ("MontageIndex", index);
			instance.Error(CombatLog.EDebugModule.Skill, entity, "PlaySkillMontage 播放的蒙太奇索引不存在", buffer);
			return false;
		}
		CurrentMontageIndex = index;
		TArray<FCompositeSection> compositeSections = montageByIndex.CompositeSections;
		bool flag = false;
		for (int i = 0; i < compositeSections.Num(); i++)
		{
			FName sectionName = compositeSections.Get(i).SectionName;
			if (sectionName.Equals(CharacterNameDefines.Instance.LOOP_SECTION))
			{
				flag = true;
				break;
			}
		}
		float num = startTime;
		float sequenceLength = ((UAnimSequenceBase)montageByIndex).SequenceLength;
		if ((sequenceLength > 0f && num > sequenceLength) & flag)
		{
			num = 0f;
		}
		FName val = FNameUtil.GetDynamicFName(startSection) ?? FNameUtil.EMPTY;
		ActiveMontageTask = UAsyncTaskPlayMontageAndWait.ListenForPlayMontage(SkillComp.GetMainAnimInstance(), montageByIndex, rate, num, val);
		if (ActiveMontageTask.MontageLength <= 0f)
		{
			onCompleted?.Invoke(obj: true);
			return false;
		}
		if (onCompleted != null)
		{
			ActiveMontageTask.EndCallback.Add((Action<bool>)((bool isInterrupted) =>
			{
				onCompleted(isInterrupted);
			}));
		}
		if (onBlendOut != null)
		{
			ActiveMontageTask.BlendOutCallback.Add((Action<bool>)((bool isInterrupted) =>
			{
				onBlendOut(isInterrupted);
			}));
		}
		MontageCallback = onCompleted;
		MontageContextId = messageId ?? CombatMessageModel.Instance.GenMessageId();
		SkillComp.MontageComp?.PushMontageInfo(new MontageInfo
		{
			MontageNames = new List<string>(),
			SkillId = SkillId,
			MontageIndex = index,
			MontageTaskMessageId = MontageContextId
		}, montageByIndex);
		return true;
	}

	private void ClearMontage()
	{
		if (ActiveMontageTask != null)
		{
			UAnimMontage montageToPlay = ActiveMontageTask.MontageToPlay;
			ActiveMontageTask.EndTask();
			ActiveMontageTask = null;
			SkillComp.GetMainAnimInstance().Montage_Stop(0.2f, montageToPlay);
		}
		MontageCallback = null;
	}

	public void RequestStopMontage(bool isInterrupted)
	{
		if (MontageCallback != null)
		{
			Action<bool>? montageCallback = MontageCallback;
			MontageCallback = null;
			montageCallback?.Invoke(isInterrupted);
		}
	}

	public void SetEffectHidden(bool hidden, EEffectHiddenReason reason)
	{
		bool flag = EffectHiddenReasons.Count > 0;
		if (hidden)
		{
			EffectHiddenReasons.Add(reason);
		}
		else
		{
			EffectHiddenReasons.Remove(reason);
		}
		bool flag2 = EffectHiddenReasons.Count > 0;
		if (flag == flag2)
		{
			return;
		}
		foreach (List<ISkillEffect> value in EffectsAttached.Values)
		{
			foreach (ISkillEffect item in value)
			{
				if (EffectSystem.Instance.IsValid(item.EffectHandle))
				{
					EffectSystem.Instance.SetEffectHidden(item.EffectHandle, flag2, "Skill");
				}
			}
		}
	}

	private void StartBurstLockTimer()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		ClearBurstLockTimer();
		float burstLockTime = SkillInfo.BurstLockTime;
		PawnTimeScaleComponent timeScaleComp = TimeScaleComp;
		if (!(burstLockTime <= 0f) && timeScaleComp != null)
		{
			TimerHandle val = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				BurstLockTimer = null;
				timeScaleComp.RemoveNormalizeTimeScaleLock("Skill.BurstLock");
			}), burstLockTime * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null, (string)null, true, 1f);
			if (val != null)
			{
				BurstLockTimer = val;
				timeScaleComp.AddNormalizeTimeScaleLock("Skill.BurstLock", refreshImmediately: true);
			}
		}
	}

	private void ClearBurstLockTimer()
	{
		if (BurstLockTimer != null)
		{
			TimerSystem.Instance.Remove(BurstLockTimer);
			BurstLockTimer = null;
		}
		TimeScaleComp?.RemoveNormalizeTimeScaleLock("Skill.BurstLock");
	}

	private long? GetGaPassiveSkillMessage()
	{
		SkillComponentPb val = (((EntityComponent)SkillComp).Entity.GetComponent<CreatureDataComponent>().ComponentDataMap.TryGetValue("SkillComponentPb", out EntityComponentPb value) ? value.SkillComponentPb : null);
		if (val != null && val.GaPassiveSkills != null)
		{
			foreach (GaPassiveSkill gaPassiveSkill in val.GaPassiveSkills)
			{
				if (SkillId == (int)gaPassiveSkill.SkillId)
				{
					return gaPassiveSkill.ContextId;
				}
			}
		}
		CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, ((EntityComponent)SkillComp).Entity, "未找到服务器对应被动ga技能的上下文，检查该技能是否有导出给服务器", ("技能Id", (object)SkillId));
		return null;
	}

	private int GetVisionId()
	{
		if (VisionTagId != 0)
		{
			return VisionTagId;
		}
		CreatureDataComponent component = ((EntityComponent)SkillComp).Entity.GetComponent<CreatureDataComponent>();
		long? num = component?.GetSummonerId();
		if (num.HasValue && num != 0)
		{
			WorldEntity worldEntity = CreatureModel.Instance.GetEntity(num.Value)?.Entity;
			CreatureDataComponent creatureDataComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CreatureDataComponent>() : null);
			if (creatureDataComponent?.VisionServerEntityIds != null && creatureDataComponent.VisionServerEntityIds.Contains(component.GetCreatureDataId()))
			{
				return ((worldEntity == null) ? ((int?)null) : ((Entity)worldEntity).GetComponent<CharacterVisionComponent>()?.GetVisionId(0)).GetValueOrDefault();
			}
		}
		return 0;
	}
}
