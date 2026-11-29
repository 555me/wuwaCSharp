using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.CombatMessage;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities;
using CSharpScript.Game.World.Model;
using CSharpScript.Utils;
using Google.Protobuf;
using UnrealEngine;

public class BaseDamageComponent : EntityComponent
{
	protected BaseAttributeComponent? AttributeComponent;

	protected BaseTagComponent? TagComponent;

	protected CharacterBuffComponent? BuffComponent;

	private CharacterFollowComponent? FollowComponent;

	private RoleGrowComponent? RoleGrowComponent;

	private BaseSkillComponent? SkillComponent;

	public BaseActorComponent? ActorComponent;

	protected CreatureDataComponent? CreatureDataComponent;

	private ITagTask? HitInAirFinishTask;

	private TimerHandle? WeakTimer;

	[StaticVariableRuleIgnore]
	private static readonly Stat ExecuteBulletDamageStat1 = Stat.Create("ExecuteBulletDamage1", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat ExecuteBulletDamageStat2 = Stat.Create("ExecuteBulletDamage2", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat ExecuteBulletDamageStat3 = Stat.Create("ExecuteBulletDamage3", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat ProcessDamageStat = Stat.Create("ProcessDamage", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat EventCharDamageStat = Stat.Create("EventCharDamage", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat PostExecDamageResultStat1 = Stat.Create("PostExecDamageResult1", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat PostExecDamageResultStat2 = Stat.Create("PostExecDamageResult2", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat PostExecDamageResultStat3 = Stat.Create("PostExecDamageResult3", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat ExecToughReduceStat1 = Stat.Create("ExecToughReduce1", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat ExecToughReduceStat2 = Stat.Create("ExecToughReduce2", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat ExecToughReduceStat3 = Stat.Create("ExecToughReduce3", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat ExecToughReduceStat4 = Stat.Create("ExecToughReduce4", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat DamageDamageOptimizeStat = Stat.Create("DamageDamageOptimize", "", "");

	private const float PER_TEN_THOUSAND = 10000f;

	private const long NULL_INSTIGATOR_ID = -1L;

	private const int DEFAULT_WEAPON_TYPE_NOT_PASS = -1;

	private Dictionary<string, Dictionary<float, int>> ToughModifiers = new Dictionary<string, Dictionary<float, int>>();

	public CharacterBuffComponent? OwnerBuffComponent => BuffComponent;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	protected override bool OnStart()
	{
		AttributeComponent = ((EntityComponent)this).Entity.CheckGetComponent<BaseAttributeComponent>();
		TagComponent = ((EntityComponent)this).Entity.CheckGetComponent<BaseTagComponent>();
		BuffComponent = ((EntityComponent)this).Entity.CheckGetComponent<CharacterBuffComponent>();
		FollowComponent = ((EntityComponent)this).Entity.GetComponent<CharacterFollowComponent>();
		RoleGrowComponent = ((EntityComponent)this).Entity.GetComponent<RoleGrowComponent>();
		SkillComponent = ((EntityComponent)this).Entity.GetComponent<BaseSkillComponent>();
		ActorComponent = ((EntityComponent)this).Entity.CheckGetComponent<BaseActorComponent>();
		CreatureDataComponent = ((EntityComponent)this).Entity.CheckGetComponent<CreatureDataComponent>();
		return true;
	}

	protected override bool OnClear()
	{
		RemoveListeningRageTask();
		return true;
	}

	private void RemoveListeningRageTask()
	{
		if (HitInAirFinishTask != null)
		{
			HitInAirFinishTask.EndTask();
			HitInAirFinishTask = null;
		}
	}

	public BulletDamageResult ExecuteBulletDamage(int bulletEntityId, IBulletDamageParam damageParam, long contextId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		DamageSnapshot damageSnapshot = DamageModel.Instance?.GetDamageSnapshotById(damageParam.DamageDataId);
		BulletDamageResult bulletDamageResult = new BulletDamageResult();
		if (damageSnapshot == null)
		{
			return bulletDamageResult;
		}
		Damage config = damageSnapshot.Config;
		if (!string.IsNullOrEmpty(damageSnapshot.Condition))
		{
			BulletDamageContext bulletDamageContext = new BulletDamageContext
			{
				ContextType = EContextType.BulletDamage,
				DamageParam = damageParam,
				BulletEntityId = bulletEntityId,
				ContextId = contextId,
				Result = bulletDamageResult,
				Victim = this
			};
			ExpressionTreeController.Instance.DoDamageExpression(bulletDamageContext, config, damageParam.Attacker);
			return bulletDamageContext.Result;
		}
		BulletEntity bulletEntity = EntitySystem.Instance.Get<BulletEntity>(bulletEntityId);
		BulletInfo bulletInfo = bulletEntity.GetBulletInfo();
		if (damageSnapshot.CalculateType == 0 && TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.不受子弹伤害"]))
		{
			return bulletDamageResult;
		}
		RequirementPayload requirementPayload = new RequirementPayload();
		requirementPayload.BulletId = long.Parse(bulletInfo.BulletRowName);
		requirementPayload.BulletMessageId = contextId;
		requirementPayload.SkillId = bulletInfo.BulletInitParams.SkillId;
		requirementPayload.SkillMessageId = bulletInfo.BulletInitParams.SkillContextId;
		requirementPayload.SkillDamageCount = CombatMessageModel.Instance.AddSkillDamageCount(bulletInfo.BulletInitParams.SkillContextId);
		requirementPayload.SkillDamageCountByVictim = CombatMessageModel.Instance.AddSkillDamageCountByVictim(bulletInfo.BulletInitParams.SkillContextId, ((ObjectBase)((EntityComponent)this).Entity).Id);
		requirementPayload.BulletDamageCount = CombatMessageModel.Instance.AddBulletDamageCount(bulletInfo.ContextId);
		requirementPayload.BulletTags = bulletInfo.Tags;
		requirementPayload.BattleFlags = bulletInfo.BulletInitParams.BattleContext?.BattleFlags ?? new List<string>();
		requirementPayload.PartId = damageParam.PartId;
		if (requirementPayload.PartId >= 0)
		{
			ref Nullable partTag = ref ((EntityComponent)this).Entity.GetComponent<CharacterPartComponent>().GetPartByIndex(requirementPayload.PartId.Value).PartTag;
			requirementPayload.PartTag = (partTag.HasValue ? new int?(GameplayTagExtensions.TagId(partTag.GetValueOrDefault())) : ((int?)null));
		}
		requirementPayload.CounterType = damageParam.CounterType;
		BaseDamageComponent baseDamageComponent = damageParam.Attacker.CheckGetComponent<BaseDamageComponent>();
		BaseBuffComponent attacker = damageParam.Attacker.CheckGetComponent<BaseBuffComponent>();
		if (baseDamageComponent == null)
		{
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("damageId", config.Id);
			buffer[1] = ("attacker id", ((ObjectBase)damageParam.Attacker).Id);
			instance.Error(CombatLog.EDebugModule.Damage, entity, "伤害结算无合法施加者", buffer);
			return bulletDamageResult;
		}
		TDamageParam inputParam = new TDamageParam
		{
			DamageData = config,
			Attacker = baseDamageComponent,
			DirectTarget = damageParam.DirectTarget,
			SkillLevel = damageParam.SkillLevel,
			HitPosition = damageParam.HitPosition,
			IsAddEnergy = damageParam.IsAddEnergy,
			IsCounterAttack = damageParam.IsCounterAttack,
			ForceCritical = damageParam.ForceCritical,
			IsBlocked = damageParam.IsBlocked,
			ExtraRate = damageParam.ExtraRate,
			SourceType = (DamageSourceType)0,
			Accumulation = ExtraEffectDamageAccumulation.GetAccumulation(((ObjectBase)bulletEntity).Id),
			Element = (EElementType)(((int?)ModifyDamageElement.ApplyEffects(attacker, damageSnapshot.Id)) ?? damageSnapshot.Element),
			PartId = damageParam.PartId,
			RandomSeed = PlayerInfoModel.Instance.GetRandomSeed(),
			ContextId = contextId,
			SkillContextId = bulletInfo.BulletInitParams.SkillContextId,
			CounterSkillMessageId = damageParam.CounterSkillMessageId
		};
		ReviseInputSkillLevel(inputParam);
		float toughResult = ProcessDamage(requirementPayload, inputParam, bulletDamageResult);
		bulletDamageResult.ToughResult = toughResult;
		return bulletDamageResult;
	}

	public float ExecuteKuroBulletDamage(IBulletDamageParam damageParam, FWorldEntityBulletParam extraParam)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		DamageSnapshot damageSnapshot = DamageModel.Instance?.GetDamageSnapshotById(damageParam.DamageDataId);
		if (damageSnapshot == null)
		{
			return 0f;
		}
		Damage config = damageSnapshot.Config;
		BulletDamageResult bulletDamageResult = new BulletDamageResult
		{
			ToughResult = 0f,
			IsAddEnergy = false
		};
		long messageId = extraParam.MessageId;
		if (!string.IsNullOrEmpty(damageSnapshot.Condition))
		{
			BulletDamageContext context = new BulletDamageContext
			{
				ContextType = EContextType.BulletDamage,
				DamageParam = damageParam,
				ContextId = messageId,
				Result = bulletDamageResult,
				Victim = this
			};
			ExpressionTreeController.Instance.DoDamageExpression(context, config, damageParam.Attacker);
			return bulletDamageResult.ToughResult;
		}
		if (damageSnapshot.CalculateType == 0 && TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.不受子弹伤害"]))
		{
			return 0f;
		}
		RequirementPayload requirementPayload = new RequirementPayload();
		requirementPayload.BulletMessageId = messageId;
		requirementPayload.SkillId = extraParam.SkillId;
		requirementPayload.SkillMessageId = extraParam.SkillMessageId;
		requirementPayload.SkillDamageCount = CombatMessageModel.Instance?.AddSkillDamageCount(requirementPayload.SkillMessageId);
		requirementPayload.SkillDamageCountByVictim = CombatMessageModel.Instance?.AddSkillDamageCountByVictim(requirementPayload.SkillMessageId, ((ObjectBase)((EntityComponent)this).Entity).Id);
		requirementPayload.BulletDamageCount = CombatMessageModel.Instance?.AddBulletDamageCount(messageId);
		requirementPayload.PartId = damageParam.PartId;
		if (requirementPayload.PartId >= 0)
		{
			ref Nullable partTag = ref ((EntityComponent)this).Entity.GetComponent<CharacterPartComponent>().GetPartByIndex(requirementPayload.PartId.Value).PartTag;
			requirementPayload.PartTag = (partTag.HasValue ? new int?(GameplayTagExtensions.TagId(partTag.GetValueOrDefault())) : ((int?)null));
		}
		requirementPayload.CounterType = damageParam.CounterType;
		BaseDamageComponent baseDamageComponent = damageParam.Attacker.CheckGetComponent<BaseDamageComponent>();
		BaseBuffComponent attacker = damageParam.Attacker.CheckGetComponent<BaseBuffComponent>();
		if (baseDamageComponent == null)
		{
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("damageId", config.Id);
			buffer[1] = ("attacker id", ((ObjectBase)damageParam.Attacker).Id);
			instance.Error(CombatLog.EDebugModule.Damage, entity, "伤害结算无合法施加者", buffer);
			return 0f;
		}
		TDamageParam inputParam = new TDamageParam
		{
			DamageData = config,
			Attacker = baseDamageComponent,
			DirectTarget = damageParam.DirectTarget,
			SkillLevel = damageParam.SkillLevel,
			HitPosition = damageParam.HitPosition,
			IsAddEnergy = damageParam.IsAddEnergy,
			IsCounterAttack = damageParam.IsCounterAttack,
			ForceCritical = damageParam.ForceCritical,
			IsBlocked = damageParam.IsBlocked,
			ExtraRate = damageParam.ExtraRate,
			SourceType = (DamageSourceType)0,
			Accumulation = 0f,
			Element = (EElementType)(((int?)ModifyDamageElement.ApplyEffects(attacker, damageSnapshot.Id)) ?? damageSnapshot.Element),
			PartId = damageParam.PartId,
			RandomSeed = PlayerInfoModel.Instance.GetRandomSeed(),
			ContextId = messageId,
			SkillContextId = requirementPayload.SkillMessageId,
			CounterSkillMessageId = damageParam.CounterSkillMessageId
		};
		ReviseInputSkillLevel(inputParam);
		return ProcessDamage(requirementPayload, inputParam, null);
	}

	public void ExecuteBuffDamage(IBuffDamageParam damageParam, Partial_RequirementPayload payload, long contextId)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		DamageSnapshot damageSnapshotById = DamageModel.Instance.GetDamageSnapshotById(damageParam.DamageDataId);
		if (damageSnapshotById == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(damageSnapshotById.Condition))
		{
			BuffDamageContext context = new BuffDamageContext
			{
				ContextType = EContextType.BuffDamage,
				DamageParam = damageParam,
				Payload = payload,
				ContextId = contextId,
				Victim = this
			};
			ExpressionTreeController.Instance.DoDamageExpression(context, damageSnapshotById.Config, damageParam.Attacker);
			return;
		}
		damageParam.Attacker = damageParam.Attacker.GetComponent<CharacterFollowComponent>()?.GetAttributeHolder() ?? damageParam.Attacker;
		RequirementPayload requirementPayload = new RequirementPayload();
		requirementPayload.PartialAssign(payload);
		BaseDamageComponent baseDamageComponent = damageParam.Attacker.CheckGetComponent<BaseDamageComponent>();
		BaseBuffComponent attacker = damageParam.Attacker.CheckGetComponent<BaseBuffComponent>();
		if (baseDamageComponent == null)
		{
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("damageId", damageSnapshotById.Id);
			buffer[1] = ("attacker id", ((ObjectBase)(damageParam.Attacker?)).Id);
			instance.Error(CombatLog.EDebugModule.Damage, entity, "伤害结算无合法施加者", buffer);
			return;
		}
		TDamageParam inputParam = new TDamageParam
		{
			DamageData = damageSnapshotById.Config,
			Attacker = baseDamageComponent,
			DirectTarget = ((EntityComponent)this).Entity,
			SkillLevel = damageParam.SkillLevel,
			HitPosition = damageParam.HitPosition,
			SourceType = (DamageSourceType)1,
			IsAddEnergy = false,
			IsCounterAttack = false,
			ForceCritical = false,
			IsBlocked = false,
			PartId = -1,
			ExtraRate = 1f,
			Accumulation = 0f,
			Element = (EElementType)(((int?)ModifyDamageElement.ApplyEffects(attacker, damageSnapshotById.Id)) ?? damageSnapshotById.Element),
			RandomSeed = PlayerInfoModel.Instance.GetRandomSeed(),
			ContextId = contextId,
			SkillContextId = null
		};
		ReviseInputSkillLevel(inputParam);
		ProcessDamage(requirementPayload, inputParam, null);
	}

	public void ExecuteBuffShareDamage(IBuffDamageParam damageParam, Partial_RequirementPayload payload, float extraRate, long contextId)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		DamageSnapshot damageSnapshot = DamageModel.Instance?.GetDamageSnapshotById((int)damageParam.DamageDataId);
		if (damageSnapshot == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(damageSnapshot.Condition))
		{
			BuffShareDamageContext context = new BuffShareDamageContext
			{
				ContextType = EContextType.BuffShareDamage,
				DamageParam = damageParam,
				Payload = payload,
				ExtraRate = extraRate,
				ContextId = contextId,
				Victim = this
			};
			ExpressionTreeController.Instance.DoDamageExpression(context, damageSnapshot.Config, damageParam.Attacker);
			return;
		}
		RequirementPayload requirementPayload = new RequirementPayload();
		requirementPayload.PartialAssign(payload);
		BaseDamageComponent baseDamageComponent = damageParam.Attacker.CheckGetComponent<BaseDamageComponent>();
		BaseBuffComponent attacker = damageParam.Attacker.CheckGetComponent<BaseBuffComponent>();
		if (baseDamageComponent == null)
		{
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("damageId", damageSnapshot.Id);
			buffer[1] = ("attacker id", ((ObjectBase)damageParam.Attacker).Id);
			instance.Error(CombatLog.EDebugModule.Damage, entity, "伤害结算无合法施加者", buffer);
			return;
		}
		TDamageParam inputParam = new TDamageParam
		{
			DamageData = damageSnapshot.Config,
			Attacker = baseDamageComponent,
			DirectTarget = ((EntityComponent)this).Entity,
			SkillLevel = damageParam.SkillLevel,
			HitPosition = damageParam.HitPosition,
			SourceType = (DamageSourceType)1,
			IsAddEnergy = false,
			IsCounterAttack = false,
			ForceCritical = false,
			IsBlocked = false,
			PartId = -1,
			ExtraRate = extraRate,
			Accumulation = 0f,
			Element = (EElementType)(((int?)ModifyDamageElement.ApplyEffects(attacker, damageSnapshot.Id)) ?? damageSnapshot.Element),
			RandomSeed = PlayerInfoModel.Instance.GetRandomSeed(),
			ContextId = contextId,
			SkillContextId = null
		};
		ReviseInputSkillLevel(inputParam);
		ProcessDamage(requirementPayload, inputParam, null);
	}

	public float ProcessDamage(RequirementPayload partialRequirements, TDamageParam inputParam, BulletDamageResult? result)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		Damage damageData;
		if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.无敌"]))
		{
			damageData = inputParam.DamageData;
			if (damageData.ImmuneType == 0)
			{
				return 0f;
			}
		}
		if (result != null)
		{
			result.IsAddEnergy = true;
		}
		BaseDamageComponent attacker = inputParam.Attacker;
		if (partialRequirements.SkillId > 0)
		{
			partialRequirements.SkillGenres = attacker.SkillComponent?.GetSkillGenres(partialRequirements.SkillId.Value) ?? Array.Empty<ESkillGenre>();
		}
		damageData = inputParam.DamageData;
		partialRequirements.DamageId = damageData.Id;
		damageData = inputParam.DamageData;
		partialRequirements.DamageType = damageData.Type;
		damageData = inputParam.DamageData;
		partialRequirements.DamageSubTypes = damageData.GetSubTypeArray();
		damageData = inputParam.DamageData;
		partialRequirements.CalculateType = damageData.CalculateType;
		damageData = inputParam.DamageData;
		partialRequirements.SmashType = damageData.SmashType;
		partialRequirements.ElementType = inputParam.Element;
		SnapshotPayload snapshotPayload = AllocateSnapshot(attacker, inputParam);
		partialRequirements.WeaponType = snapshotPayload.Attacker.RoleGrowComponent?.GetWeaponType() ?? (-1);
		partialRequirements.SourceType = inputParam.SourceType;
		ProcessDamageOptimize(partialRequirements, inputParam, snapshotPayload);
		CharacterPart part = null;
		if (inputParam.PartId >= 0)
		{
			part = ((EntityComponent)this).Entity.GetComponent<CharacterPartComponent>()?.GetPartByIndex(inputParam.PartId);
		}
		bool flag = false;
		IReadOnlyList<ESkillGenre> skillGenres = partialRequirements.SkillGenres;
		if (skillGenres != null)
		{
			for (int i = 0; i < skillGenres.Count; i++)
			{
				if (skillGenres[i] == ESkillGenre.极限闪避反击5)
				{
					flag = true;
					break;
				}
			}
		}
		float extraToughRate = (flag ? GetExtraToughRate("ToughRateOnCounter") : GetExtraToughRate("ToughRate")) / 10000f;
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.MonsterDebug, ((ObjectBase)((EntityComponent)attacker).Entity).Id);
		GetServerDamage(inputParam, partialRequirements, inputParam.ContextId, part);
		float toughResult = CalculateToughReduce(inputParam, snapshotPayload, extraToughRate);
		toughResult = DamageModifier.ApplyEffects(partialRequirements, snapshotPayload, toughResult);
		ExecToughReduceRedirection(inputParam, snapshotPayload, toughResult);
		return toughResult;
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void OnDamageExecuteNotify(Entity? entity, DamageExecuteNotify data, CombatCommon? combatCommon = null)
	{
		EntityHandle? entity2 = CreatureModel.Instance.GetEntity(data.TargetEntityId);
		object obj;
		if (entity2 == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity3 = entity2.Entity;
			obj = ((entity3 != null) ? ((Entity)entity3).GetComponent<BaseDamageComponent>() : null);
		}
		((BaseDamageComponent)obj)?.ProcessRemoteDamage(data);
	}

	public void ProcessRemoteDamage(DamageExecuteNotify data)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Invalid comparison between Unknown and I4
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		DamageContext val = data.DamageContext ?? new DamageContext();
		EntityHandle entity = CreatureModel.Instance.GetEntity(MathUtils.Instance.LongToNumber(data.AttackerEntityId));
		long num = MathUtils.Instance.LongToNumber(data.DamageId);
		DamageSnapshot damageSnapshotById = DamageModel.Instance.GetDamageSnapshotById(num);
		object obj;
		if (entity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity2 = entity.Entity;
			obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseDamageComponent>() : null);
		}
		BaseDamageComponent baseDamageComponent = (BaseDamageComponent)obj;
		if (damageSnapshotById == null || entity == null || baseDamageComponent == null)
		{
			CombatLog instance = CombatLog.Instance;
			Entity entity3 = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("攻击方", data.AttackerEntityId);
			buffer[1] = ("受击方", data.TargetEntityId);
			buffer[2] = ("结算id", num);
			instance.Error(CombatLog.EDebugModule.Damage, entity3, "收到服务端伤害广播时找不到合法的攻击者或有效伤害配置", buffer);
			return;
		}
		Damage config = damageSnapshotById.Config;
		DamageResult damageResult = new DamageResult
		{
			ShieldCoverDamage = data.ShieldCoverDamage,
			DamageData = config,
			Damage = -data.Damage,
			ElementDamage = -data.ElementDamage,
			ChangeLife = data.ChangeLife,
			IsCounterAttack = false,
			IsCritical = data.IsCrit,
			IsTargetKilled = data.KilledTarget,
			KillerEntityId = data.KillerEntityId,
			IsBlocked = false,
			SourceType = (DamageSourceType)((!val.HasSourceType) ? 1 : ((int)val.SourceType)),
			IsImmune = ((int)data.ImmuneType == 2),
			Element = (EElementType)data.ElementType,
			DamageAtkId = data.DamageAtkId,
			ElementDamageAtkId = data.ElementDamageAtkId
		};
		RequirementPayload requirementPayload = new RequirementPayload();
		requirementPayload.BulletId = (val.HasBulletId ? val.BulletId : (-1));
		requirementPayload.SkillId = (int)(val.HasSkillId ? val.SkillId : 0);
		requirementPayload.BulletTags = (IReadOnlyList<int>?)val.BulletTags;
		requirementPayload.PartId = data.PartId;
		requirementPayload.DamageId = damageSnapshotById.Id;
		requirementPayload.DamageType = damageSnapshotById.Type;
		requirementPayload.DamageSubTypes = damageSnapshotById.SubTypes;
		requirementPayload.CalculateType = damageSnapshotById.CalculateType;
		requirementPayload.IsTargetKilled = damageResult.IsTargetKilled;
		if (requirementPayload.SkillId > 0)
		{
			requirementPayload.SkillGenres = baseDamageComponent.SkillComponent?.GetSkillGenres(requirementPayload.SkillId.Value) ?? Array.Empty<ESkillGenre>();
		}
		if (requirementPayload.PartId >= 0)
		{
			CharacterPartComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterPartComponent>();
			int? partTag;
			if (component == null)
			{
				partTag = null;
			}
			else
			{
				ref Nullable partTag2 = ref component.GetPartByIndex(requirementPayload.PartId.Value).PartTag;
				partTag = (partTag2.HasValue ? new int?(GameplayTagExtensions.TagId(partTag2.GetValueOrDefault())) : ((int?)null));
			}
			requirementPayload.PartTag = partTag;
		}
		requirementPayload.IsCritical = damageResult.IsCritical;
		requirementPayload.IsImmune = damageResult.IsImmune;
		requirementPayload.SourceType = damageResult.SourceType;
		requirementPayload.ChangeWeaknessType = (EChangeWeaknessType)data.ChangeWeakness;
		FVectorDouble actorLocation = ActorComponent.ActorLocation;
		ExecDamageEvent(damageResult, new DamageEventInfo
		{
			Attacker = baseDamageComponent,
			HitPosition = actorLocation
		}, requirementPayload);
		ExecPostDamageExtraEffect(damageResult, baseDamageComponent, requirementPayload);
	}

	private SnapshotPayload AllocateSnapshot(BaseDamageComponent attacker, TDamageParam inputParam)
	{
		AttributeSnapshot attackerSnapshot = (attacker.FollowComponent?.GetAttributeHolder() ?? ((EntityComponent)attacker).Entity).GetComponent<BaseAttributeComponent>().TakeSnapshot();
		AttributeSnapshot targetSnapshot = (FollowComponent?.GetAttributeHolderExceptVisionSummon() ?? ((EntityComponent)this).Entity).GetComponent<BaseAttributeComponent>().TakeSnapshot() ?? AttributeComponent.TakeSnapshot();
		HashSet<Entity> hashSet = DamageTransferRecipients.ApplyEffects(inputParam.DirectTarget);
		List<DamageTransfer> list = new List<DamageTransfer>();
		foreach (Entity item in hashSet)
		{
			if (!((ObjectBase)item).Valid)
			{
				continue;
			}
			BaseDeathComponent component = item.GetComponent<BaseDeathComponent>();
			if (component == null || !component.IsDead())
			{
				BaseDamageComponent component2 = item.GetComponent<BaseDamageComponent>();
				BaseAttributeComponent component3 = item.GetComponent<BaseAttributeComponent>();
				if (component2 != null && component3 != null)
				{
					list.Add(new DamageTransfer
					{
						TransferTarget = component2,
						ToughRecoverDelayTime = component3.GetCurrentValue((EAttributeType)133),
						WeakTime = component3.GetCurrentValue((EAttributeType)98)
					});
				}
			}
		}
		return new SnapshotPayload
		{
			Attacker = ReplaceAttacker(attacker),
			AttackerSnapshot = attackerSnapshot,
			Target = this,
			TargetSnapshot = targetSnapshot,
			DamageTransfers = list,
			HasDamageTransfer = (hashSet.Count > 0)
		};
	}

	private BaseDamageComponent? ReplaceAttacker(BaseDamageComponent attacker)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		if (GameplayAbilityVisionControl.VisionControlHandle != null && (int)attacker.CreatureDataComponent.SummonType == 3)
		{
			WorldEntity? entity = CreatureModel.Instance.GetEntity(attacker.CreatureDataComponent.GetSummonerId()).Entity;
			if (entity == null)
			{
				return null;
			}
			return ((Entity)entity).GetComponent<BaseDamageComponent>();
		}
		return attacker;
	}

	private void ProcessWhenCounter(RequirementPayload partialRequirements, TDamageParam inputParam, SnapshotPayload payload)
	{
		if (inputParam.IsCounterAttack)
		{
			payload.Attacker.BuffComponent.TriggerEvents(EBuffTriggerType.ForWhenCounter, payload.Target.BuffComponent, partialRequirements);
			BuffComponent.TriggerEvents(EBuffTriggerType.ForWhenBeCountered, payload.Attacker.BuffComponent, partialRequirements);
		}
	}

	private void GetServerDamage(TDamageParam inputParam, RequirementPayload partialRequirements, long preContextId, CharacterPart? part)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected Obj, but got Unknown
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected Obj, but got Unknown
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		BaseDamageComponent attacker = inputParam.Attacker;
		Damage damageData = inputParam.DamageData;
		bool flag = false;
		IReadOnlyList<ESkillGenre> skillGenres = partialRequirements.SkillGenres;
		if (skillGenres != null)
		{
			for (int i = 0; i < skillGenres.Count; i++)
			{
				if (skillGenres[i] == ESkillGenre.破弱技能13)
				{
					flag = true;
					break;
				}
			}
		}
		bool isBreakWeakness = flag && TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.弱点机制.弱点状态"]);
		DamageExecuteRequest request = new DamageExecuteRequest();
		request.DamageId = MathUtils.Instance.NumberToLong(damageData.Id);
		request.SkillLevel = inputParam.SkillLevel;
		request.AttackerEntityId = MathUtils.Instance.NumberToLong(((EntityComponent)attacker).Entity.GetComponent<CreatureDataComponent>().GetCreatureDataId());
		request.TargetEntityId = MathUtils.Instance.NumberToLong(inputParam.DirectTarget.GetComponent<CreatureDataComponent>().GetCreatureDataId());
		request.IsAddEnergy = inputParam.IsAddEnergy;
		request.IsCounterAttack = inputParam.IsCounterAttack;
		request.ForceCritical = inputParam.ForceCritical;
		request.IsBlocked = inputParam.IsBlocked;
		request.PartId = inputParam.PartId;
		request.CounterSkillMessageId = (inputParam.CounterSkillMessageId.HasValue ? MathUtils.Instance.BigIntToLong(inputParam.CounterSkillMessageId.Value) : 0);
		DamageContext val = new DamageContext();
		request.DamageContext = val;
		val.SourceType = inputParam.SourceType;
		val.BulletId = partialRequirements.BulletId ?? (-1);
		val.BulletTags.AddRange((IEnumerable<int>)partialRequirements.BulletTags);
		val.SkillId = partialRequirements.SkillId.GetValueOrDefault();
		if (inputParam.SkillContextId.HasValue)
		{
			val.SkillMessageId = inputParam.SkillContextId.Value;
		}
		request.RandomSeed = PlayerInfoModel.Instance.AdvanceRandomSeed((ERandomReason)0);
		request.IsBreakWeakness = isBreakWeakness;
		bool shouldLogOnline = GameModeModel.Instance.IsMulti && damageData.Id == 1505600001;
		if (shouldLogOnline)
		{
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("攻击方", MathUtils.Instance.BigIntToLong(request.AttackerEntityId));
			buffer[1] = ("受击方", MathUtils.Instance.BigIntToLong(request.TargetEntityId));
			buffer[2] = ("结算id", damageData.Id);
			buffer[3] = ("BulletId", partialRequirements.BulletId.GetValueOrDefault());
			instance.Info(CombatLog.EDebugModule.Damage, entity, "发起结算请求", buffer);
		}
		CombatNet.Instance.Call((ERequestMessageId)27391, ((EntityComponent)this).Entity, (IMessage)(object)request, (IMessage? msg) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Invalid comparison between Unknown and I4
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Invalid comparison between Unknown and I4
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
			DamageExecuteResponse val2 = (DamageExecuteResponse)msg;
			if ((int)val2.ImmuneType == 1)
			{
				if (shouldLogOnline)
				{
					CombatLog instance2 = CombatLog.Instance;
					Entity entity2 = ((EntityComponent)this).Entity;
					_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
					buffer2[0] = ("攻击方", request.AttackerEntityId);
					buffer2[1] = ("受击方", request.TargetEntityId);
					buffer2[2] = ("结算id", damageData.Id);
					instance2.Info(CombatLog.EDebugModule.Damage, entity2, "EDamageImmune_Invincible", buffer2);
				}
			}
			else
			{
				DamageResult damageResult = new DamageResult
				{
					Damage = -val2.Damage,
					ElementDamage = -val2.ElementDamage,
					ChangeLife = val2.ChangeLife,
					ShieldCoverDamage = val2.ShieldCoverDamage,
					IsCritical = val2.IsCrit,
					IsTargetKilled = val2.KilledTarget,
					KillerEntityId = 0L,
					IsImmune = ((int)val2.ImmuneType == 2),
					Element = (EElementType)val2.ElementType,
					DamageAtkId = val2.DamageAtkId,
					ElementDamageAtkId = val2.ElementDamageAtkId,
					DamageData = inputParam.DamageData,
					IsCounterAttack = inputParam.IsCounterAttack,
					IsBlocked = inputParam.IsBlocked,
					SourceType = inputParam.SourceType
				};
				partialRequirements.IsCritical = damageResult.IsCritical;
				partialRequirements.IsImmune = damageResult.IsImmune;
				partialRequirements.IsTargetKilled = damageResult.IsTargetKilled;
				partialRequirements.ChangeWeaknessType = (EChangeWeaknessType)val2.ChangeWeakness;
				if (shouldLogOnline)
				{
					CombatLog instance3 = CombatLog.Instance;
					Entity entity3 = ((EntityComponent)this).Entity;
					_003C_003Ey__InlineArray5<(string, object)> buffer3 = default;
					buffer3[0] = ("攻击方", request.AttackerEntityId);
					buffer3[1] = ("受击方", request.TargetEntityId);
					buffer3[2] = ("结算id", damageData.Id);
					buffer3[3] = ("伤害值", damageResult.Damage);
					buffer3[4] = ("errorCode", val2.ErrorCode);
					instance3.Info(CombatLog.EDebugModule.Damage, entity3, "收到结算回包", buffer3);
				}
				if ((int)val2.ErrorCode == 0)
				{
					GetServerDamageCallBack(partialRequirements, inputParam, damageResult, part);
				}
			}
		}, preContextId);
	}

	private void GetServerDamageCallBack(RequirementPayload requirements, TDamageParam inputParam, DamageResult serverResult, CharacterPart? part)
	{
		Entity entity = ((EntityComponent)this).Entity;
		if (entity == null || !((ObjectBase)entity).Valid)
		{
			return;
		}
		BaseDamageComponent? attacker = inputParam.Attacker;
		if (attacker != null)
		{
			Entity entity2 = ((EntityComponent)attacker).Entity;
			if (((entity2 != null) ? new bool?(((ObjectBase)entity2).Valid) : ((bool?)null)) == true)
			{
				ExecDamageEvent(serverResult, inputParam, requirements);
				ExecDamageEffect(serverResult, inputParam, requirements);
				part?.OnDamage(serverResult.Damage, inputParam.ForceCritical, ((EntityComponent)inputParam.Attacker).Entity, deductLife: false);
			}
		}
	}

	private void ExecDamageEffect(DamageResult result, TDamageParam inputParam, RequirementPayload requirements)
	{
		ExecEnergyCharge(inputParam, requirements);
		ExecPostDamageExtraEffect(result, inputParam.Attacker, requirements);
	}

	private void ExecDamageEvent(DamageResult damageResult, DamageEventInfo inputParam, RequirementPayload requirements)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		Entity entity = ((EntityComponent)inputParam.Attacker).Entity;
		Entity entity2 = ((EntityComponent)this).Entity;
		if (damageResult.DamageData.CalculateType == 1)
		{
			EventSystem.Instance.Emit<Entity>(EEventName.FormationPanelUIShowRoleHeal, entity2);
		}
		SceneTeamController.Instance.EmitEvent<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(entity2, EEventName.CharBeDamage, entity, entity2, requirements, damageResult, inputParam.HitPosition);
		SceneTeamController.Instance.EmitEvent<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(entity, EEventName.CharDamage, entity, entity2, requirements, damageResult, inputParam.HitPosition);
		if (damageResult.IsTargetKilled)
		{
			Entity val = (Entity)(((object)((damageResult.KillerEntityId == 0L) ? null : CreatureModel.Instance.GetEntity(damageResult.KillerEntityId)?.Entity)) ?? ((object)entity));
			SceneTeamController.Instance.EmitEvent<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(val, EEventName.CharKillTarget, val, entity2, requirements, damageResult, inputParam.HitPosition);
			SceneTeamController.Instance.EmitEvent<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(entity2, EEventName.CharBeKilled, val, entity2, requirements, damageResult, inputParam.HitPosition);
		}
		EventSystem.Instance.Emit<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(EEventName.GlobalCharDamage, entity, entity2, requirements, damageResult, inputParam.HitPosition);
	}

	private void ExecPostDamageExtraEffect(DamageResult damageResult, BaseDamageComponent attackerDamageComp, RequirementPayload requirements)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		if (BuffComponent == null)
		{
			return;
		}
		CharacterBuffComponent buffComponent = attackerDamageComp.BuffComponent;
		if (buffComponent != null && (int)damageResult.SourceType != 1)
		{
			buffComponent.TriggerEvents(EBuffTriggerType.ForAfterDamageAsAttacker, BuffComponent, requirements);
			BuffComponent.TriggerEvents(EBuffTriggerType.ForAfterDamageAsVictim, buffComponent, requirements);
		}
		if (damageResult.IsTargetKilled)
		{
			CharacterBuffComponent characterBuffComponent = buffComponent;
			if (damageResult.KillerEntityId != 0L)
			{
				WorldEntity? worldEntity = CreatureModel.Instance.GetEntity(damageResult.KillerEntityId)?.Entity;
				CharacterBuffComponent characterBuffComponent2 = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CharacterBuffComponent>() : null);
				if (characterBuffComponent2 != null)
				{
					characterBuffComponent = characterBuffComponent2;
				}
			}
			characterBuffComponent?.TriggerEvents(EBuffTriggerType.ForKillingEnemy, BuffComponent, requirements);
		}
		if (buffComponent != null)
		{
			ExtraEffectDamageAccumulation.ApplyEffects(damageResult, requirements, attackerDamageComp, this);
		}
	}

	private void ExecEnergyCharge(TDamageParam inputParam, RequirementPayload requirements)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		BaseAttributeComponent baseAttributeComponent = inputParam.Attacker?.AttributeComponent;
		if (baseAttributeComponent == null || !inputParam.IsAddEnergy)
		{
			return;
		}
		int skillLevel = inputParam.SkillLevel;
		Damage damageData = inputParam.DamageData;
		int[][] array = new int[5][]
		{
			damageData.SpecialEnergy1(),
			damageData.SpecialEnergy2(),
			damageData.SpecialEnergy3(),
			damageData.SpecialEnergy4(),
			damageData.SpecialEnergy5()
		};
		for (int i = 0; i < array.Length; i++)
		{
			int[] array2 = array[i];
			EAttributeType attrId = CharacterAttributeTypes.specialEnergyIds[i];
			int levelValue = AbilityUtils.GetLevelValue(array2, skillLevel, 0);
			if (levelValue != 0)
			{
				BaseDamageComponent? attacker = inputParam.Attacker;
				float num = SpecialEnergyModifier.ApplyEffects((attacker != null) ? ((EntityComponent)attacker).Entity : null, BuffComponent, attrId, requirements);
				baseAttributeComponent.AddBaseValue(attrId, (float)levelValue * (1f + num * 0.0001f));
			}
		}
	}

	private float CalculateToughReduce(TDamageParam inputParam, SnapshotPayload snapshots, float extraToughRate = 1f)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		AttributeSnapshot? attackerSnapshot = snapshots.AttackerSnapshot;
		AttributeSnapshot targetSnapshot = snapshots.TargetSnapshot;
		Damage damageData = inputParam.DamageData;
		int levelValue = AbilityUtils.GetLevelValue(damageData.ToughLv(), inputParam.SkillLevel, 0);
		return Calculation.ToughCalculation(attackerSnapshot, targetSnapshot, (float)levelValue * extraToughRate);
	}

	private void ExecToughReduceRedirection(TDamageParam inputParam, SnapshotPayload snapshots, double toughResult)
	{
		if (!snapshots.HasDamageTransfer)
		{
			ExecToughReduce(inputParam, snapshots.TargetSnapshot.GetCurrentValue((EAttributeType)133), snapshots.TargetSnapshot.GetCurrentValue((EAttributeType)98), (float)toughResult);
			return;
		}
		foreach (DamageTransfer damageTransfer in snapshots.DamageTransfers)
		{
			damageTransfer.TransferTarget?.ExecToughReduce(inputParam, damageTransfer.ToughRecoverDelayTime, damageTransfer.WeakTime, (float)toughResult);
		}
	}

	private void ExecToughReduce(TDamageParam inputParam, float toughRecoverDelayTime, float weakTime, float toughResult)
	{
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected Obj, but got Unknown
		BaseDamageComponent attacker = inputParam.Attacker;
		if (toughResult != 0f)
		{
			float num = 1f;
			CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
			if (GameModeModel.Instance.IsMulti && component.IsMonster())
			{
				int currentTeamSize = OnlineModel.Instance.GetCurrentTeamSize();
				if (currentTeamSize > 1)
				{
					num = ((currentTeamSize > 2) ? ConfigCommonParamById.GetFloatConfig("MutiWorldToughRatio3").Value : ConfigCommonParamById.GetFloatConfig("MutiWorldToughRatio2").Value);
				}
			}
			AttributeComponent.AddBaseValue((EAttributeType)85, (0f - toughResult) * num);
		}
		if (AttributeComponent.GetCurrentValue((EAttributeType)85) > 0f)
		{
			if (toughRecoverDelayTime > 0f && toughResult != 0f)
			{
				BuffComponent.AddBuff(3024L, new AddBuffParam
				{
					InstigatorId = (attacker.CreatureDataComponent?.GetCreatureDataId() ?? (-1)),
					ApplyType = (ApplyGEType)1,
					Reason = "韧性扣减后触发"
				});
			}
		}
		else
		{
			if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["Damage.Vulnerable"]) || !(weakTime > 0f))
			{
				return;
			}
			RequestWeakTime(isStart: true);
			float currentValue = AttributeComponent.GetCurrentValue((EAttributeType)98);
			WeakTimer = TimerSystem.Instance.Delay((TTimerAction)((float id) =>
			{
				if (TagComponent != null)
				{
					if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击.击飞"]))
					{
						ListenForHitInAirFinishTask();
					}
					else
					{
						RequestWeakTime(isStart: false);
					}
				}
				WeakTimer = null;
			}), currentValue, (Stat)null, (string)null, true, 1f);
			AttributeComponent.SetBaseValue((EAttributeType)86, 0f);
		}
	}

	private void RequestWeakTime(bool isStart)
	{
		if (isStart)
		{
			TagComponent.AddTag(GameplayTagDefine.EGameplayTagId["Damage.Vulnerable"]);
		}
		else
		{
			TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["Damage.Vulnerable"]);
			HitInAirFinishTask?.EndTask();
		}
		FragileChangeRequest val = FragileChangeRequest.Create();
		val.EntityId = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().GetCreatureDataId();
		val.Flag = isStart;
		CombatNet.Instance.Call((ERequestMessageId)15973, ((EntityComponent)this).Entity, (IMessage)(object)val, Response);
		void Response(IMessage? msg)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			FragileChangeResponse val2 = (FragileChangeResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				if (WeakTimer != null)
				{
					TimerSystem.Instance.Remove(WeakTimer);
					WeakTimer = null;
				}
				TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["Damage.Vulnerable"]);
			}
		}
	}

	private void ListenForHitInAirFinishTask()
	{
		HitInAirFinishTask = TagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击.击飞"], (int tagId, bool tagExists) =>
		{
			if (!tagExists)
			{
				RequestWeakTime(isStart: false);
			}
		});
	}

	public void TryExitWeakTime()
	{
		if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["Damage.Vulnerable"]))
		{
			if (WeakTimer != null)
			{
				TimerSystem.Instance.Remove(WeakTimer);
				WeakTimer = null;
			}
			RequestWeakTime(isStart: false);
		}
	}

	private void ReviseInputSkillLevel(TDamageParam inputParam)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Damage damageData = inputParam.DamageData;
		long id = damageData.Id;
		CreatureDataComponent? creatureDataComponent = inputParam.Attacker.CreatureDataComponent;
		if (creatureDataComponent != null && creatureDataComponent.IsVehicle())
		{
			int? skillLevelByDamageId = MotorcycleDevelopModel.Instance.GetSkillLevelByDamageId(id);
			if (skillLevelByDamageId.HasValue)
			{
				inputParam.SkillLevel = skillLevelByDamageId.Value;
			}
			return;
		}
		int? num = null;
		if (inputParam.Attacker.RoleGrowComponent != null)
		{
			num = inputParam.Attacker.RoleGrowComponent.GetSkillLevelByDamageId(id);
		}
		int? num2 = ((EntityComponent)inputParam.Attacker).Entity.GetComponent<CharacterVisionComponent>()?.GetVisionLevelByDamageId(id);
		if (num > 0)
		{
			inputParam.SkillLevel = num.Value;
		}
		else if (num2 > 0)
		{
			inputParam.SkillLevel = num2.Value;
		}
	}

	public void AddToughModifier(string key, float value)
	{
		if (!ToughModifiers.ContainsKey(key))
		{
			ToughModifiers[key] = new Dictionary<float, int>();
		}
		Dictionary<float, int> dictionary = ToughModifiers[key];
		dictionary[value] = 1 + (dictionary.ContainsKey(value) ? dictionary[value] : 0);
	}

	public void RemoveToughModifier(string key, float value)
	{
		if (!ToughModifiers.ContainsKey(key))
		{
			return;
		}
		Dictionary<float, int> dictionary = ToughModifiers[key];
		if (dictionary.ContainsKey(value))
		{
			int num = dictionary[value];
			if (num >= 1)
			{
				dictionary[value] = num - 1;
			}
			else
			{
				dictionary.Remove(value);
			}
		}
	}

	protected float GetExtraToughRate(string key)
	{
		if (!ToughModifiers.ContainsKey(key))
		{
			return 10000f;
		}
		Dictionary<float, int> dictionary = ToughModifiers[key];
		float num = 10000f;
		foreach (KeyValuePair<float, int> item in dictionary)
		{
			if (item.Value > 0)
			{
				num *= (float)Math.Pow(item.Key / 10000f, item.Value);
			}
		}
		return num;
	}

	private void ProcessDamageOptimize(RequirementPayload partialRequirements, TDamageParam inputParam, SnapshotPayload snapshots)
	{
		ProcessWhenCounter(partialRequirements, inputParam, snapshots);
		SnapModifier.PreCriticalModify(partialRequirements, snapshots);
		SnapModifier.PostCriticalModify(partialRequirements, snapshots);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		BaseDamageComponent baseDamageComponent = (BaseDamageComponent)(object)componentTemplate;
		if (baseDamageComponent.AttributeComponent == null)
		{
			AttributeComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AttributeComponent), "AttributeComponent"))
		{
			return false;
		}
		if (baseDamageComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		if (baseDamageComponent.BuffComponent == null)
		{
			BuffComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BuffComponent), "BuffComponent"))
		{
			return false;
		}
		if (baseDamageComponent.FollowComponent == null)
		{
			FollowComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FollowComponent), "FollowComponent"))
		{
			return false;
		}
		if (baseDamageComponent.RoleGrowComponent == null)
		{
			RoleGrowComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RoleGrowComponent), "RoleGrowComponent"))
		{
			return false;
		}
		if (baseDamageComponent.SkillComponent == null)
		{
			SkillComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillComponent), "SkillComponent"))
		{
			return false;
		}
		if (baseDamageComponent.ActorComponent == null)
		{
			ActorComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComponent), "ActorComponent"))
		{
			return false;
		}
		if (baseDamageComponent.CreatureDataComponent == null)
		{
			CreatureDataComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComponent), "CreatureDataComponent"))
		{
			return false;
		}
		if (baseDamageComponent.HitInAirFinishTask == null)
		{
			HitInAirFinishTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HitInAirFinishTask), "HitInAirFinishTask"))
		{
			return false;
		}
		if (baseDamageComponent.WeakTimer == null)
		{
			WeakTimer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)WeakTimer), "WeakTimer"))
		{
			return false;
		}
		if (baseDamageComponent.ToughModifiers == null)
		{
			ToughModifiers = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ToughModifiers), "ToughModifiers"))
		{
			return false;
		}
		return true;
	}
}
