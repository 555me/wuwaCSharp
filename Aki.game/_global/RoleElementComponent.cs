using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.Protocol.Summon;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities;

public class RoleElementComponent : EntityComponent
{
	private CharacterActorComponent? ActorComponent;

	private BaseAttributeComponent? AttributeComponent;

	private CharacterBuffComponent? BuffComponent;

	private EntityHandle? SummonedEntity;

	private BaseTagComponent? TagComponent;

	private bool NeedCheckEnergy;

	public float TriggerEnergy;

	private long QteBuffId;

	private bool ElementActivated
	{
		get
		{
			return TagComponent?.HasExactTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.QTE.激活QTE"]) ?? false;
		}
		set
		{
			if (ElementActivated == value)
			{
				return;
			}
			CharacterActorComponent? actorComponent = ActorComponent;
			if (actorComponent == null || !actorComponent.IsAutonomousProxy)
			{
				return;
			}
			if (value)
			{
				bool flag = FormationDataController.Instance.IsBattleMulti();
				QteBuffId = (flag ? 3028 : 3029);
				BuffComponent?.AddBuff(QteBuffId, new AddBuffParam
				{
					InstigatorId = BuffComponent.CreatureDataId,
					Reason = "RoleElementComponent获取激活QTE的Tag"
				});
				if (flag)
				{
					MultiQteGuide();
				}
			}
			else
			{
				BuffComponent?.RemoveBuff(QteBuffId, -1, "RoleElementComponent移除激活QTE的Tag");
			}
		}
	}

	public EElementType RoleElementType => (EElementType)(AttributeComponent?.GetCurrentValue((EAttributeType)97) ?? 0f);

	public float RoleElementEnergy => AttributeComponent?.GetCurrentValue((EAttributeType)77) ?? 0f;

	public float RoleElementEnergyMax => AttributeComponent?.GetCurrentValue((EAttributeType)76) ?? 0f;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnStart()
	{
		ActorComponent = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		AttributeComponent = ((EntityComponent)this).Entity.GetComponent<BaseAttributeComponent>();
		BuffComponent = ((EntityComponent)this).Entity.GetComponent<CharacterBuffComponent>();
		TagComponent = ((EntityComponent)this).Entity.CheckGetComponent<BaseTagComponent>();
		AttributeComponent?.AddListener((EAttributeType)77, OnElementEnergyChanged, "RoleElementComponent");
		EventSystem.Instance.AddWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, OnStateInherit);
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.CharOnRevive, OnRoleRevive);
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.CharOnRoleDeadTargetSelf, OnRoleDead);
		EventSystem.Instance.Add(EEventName.OnBattleStateChanged, (Delegate)new Action<bool>(OnBattleStateChanged));
		EventSystem.Instance.AddWithTarget<HitInformation, HitContext>(((EntityComponent)this).Entity, EEventName.CharHitLocal, CheckEnergyOnce);
		EventSystem.Instance.AddWithTarget<HitInformation, HitContext>(((EntityComponent)this).Entity, EEventName.CharBeHitLocal, CheckEnergyOnce);
		SummonedEntity = PhantomUtil.GetSummonedEntity(((EntityComponent)this).Entity, (ESummonType)2);
		WorldEntity worldEntity = SummonedEntity?.Entity;
		if (worldEntity != null && !EventSystem.Instance.HasWithTarget((object)worldEntity, EEventName.CharHitLocal, (Delegate)new Action<HitInformation, HitContext>(CheckEnergyOnce)))
		{
			EventSystem.Instance.AddWithTarget<HitInformation, HitContext>(worldEntity, EEventName.CharHitLocal, CheckEnergyOnce);
		}
		NeedCheckEnergy = true;
		return true;
	}

	protected override bool OnEnd()
	{
		AttributeComponent?.RemoveListener((EAttributeType)77, OnElementEnergyChanged);
		EventSystem.Instance.RemoveWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, OnStateInherit);
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.CharOnRevive, OnRoleRevive);
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.CharOnRoleDeadTargetSelf, OnRoleDead);
		EventSystem.Instance.Remove(EEventName.OnBattleStateChanged, (Delegate)new Action<bool>(OnBattleStateChanged));
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharHitLocal, (Delegate)new Action<HitInformation, HitContext>(CheckEnergyOnce));
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharBeHitLocal, (Delegate)new Action<HitInformation, HitContext>(CheckEnergyOnce));
		EntityHandle? summonedEntity = SummonedEntity;
		if (summonedEntity != null && summonedEntity.Valid)
		{
			EventSystem.Instance.RemoveWithTarget((object)SummonedEntity.Entity, EEventName.CharHitLocal, (Delegate)new Action<HitInformation, HitContext>(CheckEnergyOnce));
		}
		SummonedEntity = null;
		NeedCheckEnergy = false;
		return true;
	}

	private void OnElementEnergyChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		CheckEnergyFull(newValue);
		EElementType roleElementType = RoleElementType;
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharOnElementEnergyChanged, roleElementType, newValue, oldValue);
		EventSystem.Instance.Emit(EEventName.CharOnElementEnergyChanged, roleElementType, newValue, oldValue);
	}

	private void CheckEnergyFull(float energy)
	{
		if (energy >= TriggerEnergy - float.Epsilon)
		{
			SceneTeamModel instance = SceneTeamModel.Instance;
			bool flag = instance != null && instance.GetTeamItem(((ObjectBase)((EntityComponent)this).Entity).Id, new GetTeamItemOptions
			{
				ParamType = ETeamParamType.EntityId
			})?.IsControl() == true;
			if ((!ElementActivated & flag) && FormationDataController.Instance.GlobalIsInFight)
			{
				ElementActivated = true;
				BuffComponent?.TriggerEvents(EBuffTriggerType.ForWhenOneElementActivated, BuffComponent, new Partial_RequirementPayload
				{
					ElementType = RoleElementType
				});
			}
		}
		else
		{
			ElementActivated = false;
		}
	}

	private void OnStateInherit(Entity oldEntity, bool _)
	{
		if (FormationDataController.Instance.GlobalIsInFight)
		{
			NeedCheckEnergy = true;
		}
	}

	private void OnBattleStateChanged(bool inFight)
	{
		NeedCheckEnergy = inFight;
		if (!inFight)
		{
			ElementActivated = false;
		}
	}

	private void CheckEnergyOnce(HitInformation hitInformation, HitContext hitContext)
	{
		if (NeedCheckEnergy)
		{
			CheckEnergyFull(RoleElementEnergy);
			NeedCheckEnergy = false;
		}
	}

	public void TriggerEvents(Entity newRole)
	{
		RoleElementComponent component = newRole.GetComponent<RoleElementComponent>();
		Partial_RequirementPayload payload = new Partial_RequirementPayload
		{
			ElementType = RoleElementType
		};
		BuffComponent?.TriggerEvents(EBuffTriggerType.ForWhenElementFusionGoDown, component?.BuffComponent, payload);
		component?.BuffComponent?.TriggerEvents(EBuffTriggerType.ForWhenElementFusionGoBattle, BuffComponent, payload);
	}

	private void OnRoleRevive()
	{
		CharacterActorComponent? actorComponent = ActorComponent;
		if (actorComponent != null && actorComponent.IsAutonomousProxy)
		{
			ClearElementEnergy(((EntityComponent)this).Entity, 0L);
		}
	}

	private void OnRoleDead()
	{
		CharacterActorComponent? actorComponent = ActorComponent;
		if (actorComponent != null && actorComponent.IsAutonomousProxy)
		{
			ClearElementEnergy(((EntityComponent)this).Entity, 0L);
		}
	}

	public void ClearElementEnergy(Entity instigator, long consumeBuffId = 0L)
	{
		if (consumeBuffId == 0L)
		{
			consumeBuffId = 3027L;
		}
		BuffComponent?.AddBuff(consumeBuffId, new AddBuffParam
		{
			InstigatorId = (instigator.GetComponent<CreatureDataComponent>()?.GetCreatureDataId() ?? 0),
			Reason = "ClearElementEnergy消耗元素能量"
		});
	}

	private void MultiQteGuide()
	{
		List<SceneTeamItem> list = SceneTeamModel.Instance?.GetTeamItemsInRange(ActorComponent.ActorLocationProxy, 5000f);
		if (list == null)
		{
			return;
		}
		foreach (SceneTeamItem item in list)
		{
			if (item.IsMyRole())
			{
				continue;
			}
			EntityHandle? entityHandle = item.EntityHandle;
			if (entityHandle != null)
			{
				WorldEntity? entity = entityHandle.Entity;
				if (entity != null)
				{
					((Entity)entity).GetComponent<CharacterBuffComponent>()?.AddBuff(3025L, new AddBuffParam
					{
						InstigatorId = BuffComponent.CreatureDataId,
						Reason = "用于联机QTE引导提示"
					});
				}
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		RoleElementComponent roleElementComponent = (RoleElementComponent)(object)componentTemplate;
		if (roleElementComponent.ActorComponent == null)
		{
			ActorComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComponent), "ActorComponent"))
		{
			return false;
		}
		if (roleElementComponent.AttributeComponent == null)
		{
			AttributeComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AttributeComponent), "AttributeComponent"))
		{
			return false;
		}
		if (roleElementComponent.BuffComponent == null)
		{
			BuffComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BuffComponent), "BuffComponent"))
		{
			return false;
		}
		if (roleElementComponent.SummonedEntity == null)
		{
			SummonedEntity = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SummonedEntity), "SummonedEntity"))
		{
			return false;
		}
		if (roleElementComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		NeedCheckEnergy = roleElementComponent.NeedCheckEnergy;
		TriggerEnergy = roleElementComponent.TriggerEnergy;
		QteBuffId = roleElementComponent.QteBuffId;
		return true;
	}
}
