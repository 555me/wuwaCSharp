using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.Protocol.Summon;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.Vision;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class CharacterFollowComponent : EntityComponent
{
	private CreatureDataComponent? CreatureDataComponent;

	private CharacterAnimationComponent? AnimComp;

	protected CharacterActorComponent? ActorComp;

	private BaseSkillComponent? SkillComp;

	private List<int> AttributeSharerIdsInternal = new List<int>();

	private int AttributeHolderId;

	private bool IsVisionSummon;

	public IConcomitantInheritContext? CurrentConcomitantInherit;

	public Dictionary<int, IConcomitantInheritContext> ConcomitantInheritMap = new Dictionary<int, IConcomitantInheritContext>();

	public List<int> AttributeSharerIds => AttributeSharerIdsInternal;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnStart()
	{
		CreatureDataComponent = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		AnimComp = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		SkillComp = ((EntityComponent)this).Entity.GetComponent<BaseSkillComponent>();
		return true;
	}

	protected override void OnActivate()
	{
		InitFollowData();
	}

	protected override bool OnEnd()
	{
		RemoveFromAttributeHolder();
		return true;
	}

	private void SetAttributeHolderId(int id)
	{
		AttributeHolderId = id;
		if (AttributeHolderId != 0)
		{
			Entity val = EntitySystem.Instance.Get(AttributeHolderId);
			RoleGrowComponent roleGrowComponent = ((val != null) ? val.GetComponent<RoleGrowComponent>() : null);
			if (roleGrowComponent != null)
			{
				((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>()?.ResetRoleGrowComponent(roleGrowComponent);
			}
		}
	}

	public AActor? GetRoleActor()
	{
		Entity val = EntitySystem.Instance.Get(AttributeHolderId);
		if (val == null || !((ObjectBase)val).Valid)
		{
			return null;
		}
		return val.GetComponent<BaseActorComponent>().Owner;
	}

	public TArray<AActor> GetAttributeSharerActors()
	{
		List<int> attributeSharerIdsInternal = AttributeSharerIdsInternal;
		TArray<AActor> val = new TArray<AActor>();
		foreach (int item in attributeSharerIdsInternal)
		{
			Entity val2 = EntitySystem.Instance.Get(item);
			if (val2 != null && ((ObjectBase)val2).Valid)
			{
				AActor owner = val2.GetComponent<BaseActorComponent>().Owner;
				if (owner != null)
				{
					val.Add(owner);
				}
			}
		}
		return val;
	}

	public TArray<AActor> GetFollowActor()
	{
		return GetAttributeSharerActors();
	}

	public void SetAttributeSharerId(int id)
	{
		if (AttributeSharerIdsInternal.IndexOf(id) == -1)
		{
			AttributeSharerIdsInternal.Add(id);
		}
	}

	public void SetFollowId(int id)
	{
		SetAttributeSharerId(id);
	}

	public void RemoveFromAttributeHolder()
	{
		EntityHandle entity = CreatureModel.Instance.GetEntity(CreatureDataComponent.GetSummonerId());
		if (entity != null && entity.Valid)
		{
			((Entity)entity.Entity).GetComponent<CharacterFollowComponent>()?.DeleteAttributeSharerId(((ObjectBase)((EntityComponent)this).Entity).Id);
		}
	}

	public Entity? GetAttributeHolder()
	{
		if (AttributeHolderId != 0)
		{
			Entity val = EntitySystem.Instance.Get(AttributeHolderId);
			if (val != null && ((ObjectBase)val).Valid)
			{
				return val;
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Id", AttributeHolderId);
			buffer[1] = ("SelfId", CreatureDataComponent?.GetPbDataId());
			instance.Error((ELogModule)29, (ELogAuthor)21, "FollowComp role is inValid", (ReadOnlySpan<(string, object)>)buffer);
		}
		return null;
	}

	public Entity? GetAttributeHolderExceptVisionSummon()
	{
		if (IsVisionSummon)
		{
			return null;
		}
		return GetAttributeHolder();
	}

	public void Reset(int entityId = 0)
	{
		DeleteAttributeSharerId(entityId);
		AttributeHolderId = 0;
	}

	public double GetToRoleDistance()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (AttributeHolderId == 0)
		{
			return -1.0;
		}
		Entity val = EntitySystem.Instance.Get(AttributeHolderId);
		if (val != null && ((EntityComponent)this).Entity != null)
		{
			if (((EntityComponent)this).Entity.GetComponent<BaseActorComponent>() != null && val.GetComponent<BaseActorComponent>() != null)
			{
				FVectorDouble actorLocation = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>().ActorLocation;
				FVectorDouble actorLocation2 = val.GetComponent<BaseActorComponent>().ActorLocation;
				return FVectorDouble.Dist(ref actorLocation, ref actorLocation2);
			}
			return -1.0;
		}
		return -1.0;
	}

	private void InitFollowData()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Invalid comparison between Unknown and I4
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected I4, but got Unknown
		EntityHandle entity = CreatureModel.Instance.GetEntity(CreatureDataComponent.GetSummonerId());
		if (entity == null || !entity.Valid)
		{
			return;
		}
		if ((int)CreatureDataComponent.SummonType == 1)
		{
			VisionComponent visionComponent = CreatureDataComponent.GetVisionComponent();
			if (visionComponent != null)
			{
				SVisionData visionData = PhantomUtil.GetVisionData(visionComponent.VisionId);
				if ((UnrealScriptStructProxy)(object)visionData != (UnrealScriptStructProxy)null)
				{
					IsVisionSummon = visionData.类型 == TEnumAsByte<EVisionType>.op_Implicit(EVisionType.召唤);
				}
			}
			SetRelationship(entity);
		}
		else if ((int)CreatureDataComponent.SummonType == 2 && CreatureDataComponent.SummonCfgId != 0)
		{
			Nullable config = ConfigSummonCfgById.GetConfig(CreatureDataComponent.SummonCfgId, true);
			if (config.HasValue)
			{
				SummonCfg valueOrDefault = config.GetValueOrDefault();
				if (valueOrDefault.ShareDamage)
				{
					SetRelationship(entity);
				}
			}
		}
		BaseTagComponent component = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		if (component != null)
		{
			component.RemoveTag(GameplayTagDefine.EGameplayTagId["怪物.common.怪物类型.召唤物"]);
			switch (CreatureDataComponent?.SummonType)
			{
			case (ESummonType)1L:
				component.AddTag(GameplayTagDefine.EGameplayTagId["怪物.common.怪物类型.召唤物.幻象"]);
				break;
			case (ESummonType)2L:
				component.AddTag(GameplayTagDefine.EGameplayTagId["怪物.common.怪物类型.召唤物.角色召唤物"]);
				break;
			case (ESummonType)3L:
				component.AddTag(GameplayTagDefine.EGameplayTagId["怪物.common.怪物类型.召唤物.操控幻象"]);
				break;
			default:
				component.AddTag(GameplayTagDefine.EGameplayTagId["怪物.common.怪物类型.召唤物.默认"]);
				break;
			}
		}
	}

	private void DeleteAttributeSharerId(int entityId)
	{
		if (entityId != 0)
		{
			int num = AttributeSharerIdsInternal.IndexOf(entityId);
			if (num != -1)
			{
				AttributeSharerIdsInternal.RemoveAt(num);
			}
		}
		else
		{
			AttributeSharerIdsInternal = new List<int>();
		}
	}

	private void DeleteFollowId(int entityId)
	{
		DeleteAttributeSharerId(entityId);
	}

	public void SetRelationship(EntityHandle summoner)
	{
		SetAttributeHolderId(summoner.Id);
		((Entity)summoner.Entity).GetComponent<CharacterFollowComponent>().SetAttributeSharerId(((ObjectBase)((EntityComponent)this).Entity).Id);
		EventSystem.Instance.EmitWithTarget(this, EEventName.OnCharacterSetMaster, summoner.Id);
	}

	public void ListenConcomitantInherit(IConcomitantInheritContext context)
	{
		CurrentConcomitantInherit = context;
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharInterruptSkill, (Delegate)new Action<int, int>(OnCharBeforeInterrupt));
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharBeforeInterruptWithTarget, (Delegate)new Action<int, int>(OnCharBeforeInterruptWithTarget));
	}

	public void RemoveListenConcomitantInherit()
	{
		CurrentConcomitantInherit = null;
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharInterruptSkill, (Delegate)new Action<int, int>(OnCharBeforeInterrupt));
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharBeforeInterruptWithTarget, (Delegate)new Action<int, int>(OnCharBeforeInterruptWithTarget));
	}

	private void OnCharBeforeInterrupt(int entityId, int interruptedSkillId)
	{
		CheckStartConcomitantInherit(interruptedSkillId);
	}

	private void OnCharBeforeInterruptWithTarget(int newSkillId, int interruptedSkillId)
	{
		CheckStartConcomitantInherit(interruptedSkillId, newSkillId);
	}

	private void CheckStartConcomitantInherit(int interruptedSkillId, int? newSkillId = null)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Invalid comparison between Unknown and I4
		if (CurrentConcomitantInherit == null)
		{
			return;
		}
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp == null || !actorComp.IsAutonomousProxy)
		{
			return;
		}
		Entity entity = ((EntityComponent)this).Entity;
		BaseSkillComponent baseSkillComponent = ((entity != null) ? entity.GetComponent<BaseSkillComponent>() : null);
		if (baseSkillComponent == null)
		{
			return;
		}
		Skill? currentSkill = baseSkillComponent.CurrentSkill;
		if (currentSkill == null || currentSkill.SkillId != interruptedSkillId)
		{
			return;
		}
		EEndSkillReason reason = baseSkillComponent.GetSkill(interruptedSkillId).EndSkillInfo.Reason;
		if ((int)reason != 1)
		{
			if ((int)reason == 2)
			{
				if (!CurrentConcomitantInherit.HitInterrupt)
				{
					return;
				}
			}
			else if (!CurrentConcomitantInherit.OtherInterrupt)
			{
				return;
			}
		}
		else if (!newSkillId.HasValue || !CurrentConcomitantInherit.SkillInterrupt || (CurrentConcomitantInherit.NewSkillIds.Count > 0 && !CurrentConcomitantInherit.NewSkillIds.Contains(newSkillId.Value)))
		{
			return;
		}
		CurrentConcomitantInherit.SkillId = interruptedSkillId;
		StartConcomitantInherit(CurrentConcomitantInherit);
	}

	public void StartConcomitantInherit(IConcomitantInheritContext context)
	{
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		float currentMontagePosition = AnimComp.MontageGetPosition();
		int num = SkillComp?.GetPlayingMontageIndex(context.SkillId.Value) ?? (-1);
		CombatLog.Instance.Info(CombatLog.EDebugModule.Skill, ((EntityComponent)this).Entity, "[伴生物继承本体技能表现]开始", default(ReadOnlySpan<(string, object)>));
		EntityHandle summonEntity = PhantomUtil.GetSummonedEntity(((EntityComponent)this).Entity, (ESummonType)2, context.SummonIndex);
		EntityHandle entityHandle = summonEntity;
		if (entityHandle == null || !entityHandle.Valid)
		{
			CombatLog.Instance.Warn(CombatLog.EDebugModule.Skill, ((EntityComponent)this).Entity, "[伴生物继承本体技能表现]伴生物不存在", ("SummonIndex", (object)context.SummonIndex));
			return;
		}
		CreatureController.Instance.SetEntityEnable((Entity?)(object)summonEntity.Entity, enable: true, "ConcomitantInherit", sync: true);
		((Entity)summonEntity.Entity).GetComponent<CharacterActorComponent>()?.SetActorLocationAndRotation(ActorComp.ActorLocation, ActorComp.ActorRotation, "ConcomitantInherit");
		if (context.StartCue > 0)
		{
			((Entity)summonEntity.Entity).GetComponent<BaseGameplayCueComponent>()?.AddCue(context.StartCue, new GameplayCueParam
			{
				Instant = true,
				Sync = true
			});
		}
		if (context.BuffId > 0)
		{
			((Entity)summonEntity.Entity).GetComponent<CharacterBuffComponent>()?.AddBuff(context.BuffId, new AddBuffParam
			{
				InstigatorId = CreatureDataComponent.GetCreatureDataId(),
				PreMessageId = context.PreMessage,
				Reason = "伴生物继承本体技能表现添加"
			});
		}
		BaseSkillComponent component = ((Entity)summonEntity.Entity).GetComponent<BaseSkillComponent>();
		ConcomitantInheritMap[context.SummonIndex] = context;
		if (component == null)
		{
			return;
		}
		TTimerAction val2 = default;
		UniTaskExtensions.ContinueWith<bool>(component.BeginSkillAsync(context.SkillId.Value, new SkillParam
		{
			MontageIndex = ((num > -1) ? new int?(num) : ((int?)null)),
			Target = (Entity?)(object)SkillComp?.SkillTarget?.Entity,
			Reason = "ConcomitantInherit"
		}), (Action<bool>)((bool result) =>
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Expected Obj, but got Unknown
			//IL_0080: Expected Obj, but got Unknown
			if (result)
			{
				CharacterAnimationComponent component2 = ((Entity)summonEntity.Entity).GetComponent<CharacterAnimationComponent>();
				if (component2 != null)
				{
					UAnimInstance? mainAnimInstance = component2.MainAnimInstance;
					if (mainAnimInstance != null)
					{
						mainAnimInstance.ForceSetCurrentMontageBlendTime(0f, (UAnimMontage)null);
					}
				}
				component2?.MontageSetPosition(currentMontagePosition);
				switch (context.ConcomitantDurationType)
				{
				case EConcomitantDurationType.固定时间:
				{
					IConcomitantInheritContext concomitantInheritContext2 = context;
					TimerSystemInstance instance = TimerSystem.Instance;
					TTimerAction val = val2;
					if (val == null)
					{
						val2 = (float _) =>
						{
							EndConcomitantInherit(context.SummonIndex);
						};
						TTimerAction val3 = val2;
						val2 = val2;
						val = val3;
					}
					concomitantInheritContext2.TimerHandle = instance.Delay(val, context.Duration, (Stat)null, (string)null, true, 1f);
					break;
				}
				case EConcomitantDurationType.蒙太奇结束消失:
				{
					IConcomitantInheritContext concomitantInheritContext = context;
					object currentMontage;
					if (component2 == null)
					{
						currentMontage = null;
					}
					else
					{
						UAnimInstance? mainAnimInstance2 = component2.MainAnimInstance;
						currentMontage = ((mainAnimInstance2 != null) ? mainAnimInstance2.GetCurrentActiveMontage() : null);
					}
					concomitantInheritContext.CurrentMontage = (UAnimMontage?)currentMontage;
					context.OnMontageEnded = (UAnimMontage? montage, bool bInterrupted) =>
					{
						if (montage == context.CurrentMontage)
						{
							EndConcomitantInherit(context.SummonIndex);
						}
					};
					context.SummonAnimComp = component2;
					if (component2 != null)
					{
						UAnimInstance? mainAnimInstance3 = component2.MainAnimInstance;
						if (mainAnimInstance3 != null)
						{
							mainAnimInstance3.OnMontageEnded.Add(context.OnMontageEnded);
						}
					}
					break;
				}
				}
			}
		}));
	}

	public void EndConcomitantInherit(int summonIndex)
	{
		CombatLog.Instance.Info(CombatLog.EDebugModule.Skill, ((EntityComponent)this).Entity, "[伴生物继承本体技能表现]结束", default(ReadOnlySpan<(string, object)>));
		if (!ConcomitantInheritMap.TryGetValue(summonIndex, out IConcomitantInheritContext value))
		{
			return;
		}
		ConcomitantInheritMap.Remove(summonIndex);
		TimerHandle? timerHandle = value.TimerHandle;
		if (timerHandle != null)
		{
			timerHandle.Remove();
		}
		if (value.OnMontageEnded != null && value.SummonAnimComp != null)
		{
			UAnimInstance? mainAnimInstance = value.SummonAnimComp.MainAnimInstance;
			if (mainAnimInstance != null)
			{
				mainAnimInstance.OnMontageEnded.Remove(value.OnMontageEnded);
			}
			value.OnMontageEnded = null;
		}
		EntityHandle summonedEntity = PhantomUtil.GetSummonedEntity(((EntityComponent)this).Entity, (ESummonType)2, summonIndex);
		if (summonedEntity == null || !summonedEntity.Valid)
		{
			CombatLog.Instance.Warn(CombatLog.EDebugModule.Skill, ((EntityComponent)this).Entity, "[伴生物继承本体技能表现]伴生物不存在", ("SummonIndex", (object)summonIndex));
			return;
		}
		if (value.EndCue > 0)
		{
			((Entity)summonedEntity.Entity).GetComponent<BaseGameplayCueComponent>()?.AddCue(value.EndCue, new GameplayCueParam
			{
				Instant = true,
				Sync = true
			});
		}
		if (value.BuffId > 0)
		{
			((Entity)summonedEntity.Entity).GetComponent<CharacterBuffComponent>()?.RemoveBuff(value.BuffId, -1, "伴生物继承本体技能表现");
		}
		CreatureController.Instance.SetEntityEnable((Entity?)(object)summonedEntity.Entity, enable: false, "ConcomitantInherit", sync: true);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterFollowComponent characterFollowComponent = (CharacterFollowComponent)(object)componentTemplate;
		if (characterFollowComponent.CreatureDataComponent == null)
		{
			CreatureDataComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComponent), "CreatureDataComponent"))
		{
			return false;
		}
		if (characterFollowComponent.AnimComp == null)
		{
			AnimComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimComp), "AnimComp"))
		{
			return false;
		}
		if (characterFollowComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterFollowComponent.SkillComp == null)
		{
			SkillComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillComp), "SkillComp"))
		{
			return false;
		}
		if (characterFollowComponent.AttributeSharerIdsInternal == null)
		{
			AttributeSharerIdsInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AttributeSharerIdsInternal), "AttributeSharerIdsInternal"))
		{
			return false;
		}
		AttributeHolderId = characterFollowComponent.AttributeHolderId;
		IsVisionSummon = characterFollowComponent.IsVisionSummon;
		if (characterFollowComponent.CurrentConcomitantInherit == null)
		{
			CurrentConcomitantInherit = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentConcomitantInherit), "CurrentConcomitantInherit"))
		{
			return false;
		}
		if (characterFollowComponent.ConcomitantInheritMap == null)
		{
			ConcomitantInheritMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ConcomitantInheritMap), "ConcomitantInheritMap"))
		{
			return false;
		}
		return true;
	}
}
