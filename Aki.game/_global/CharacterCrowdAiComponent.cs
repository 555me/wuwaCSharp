using System;
using CSharpScript.Game.Common.Event;

public class CharacterCrowdAiComponent : BaseCrowdAiComponent
{
	private const int STOP_MOVE_MAX_SPEED_SQUARED = 400;

	protected float CurRadius = 20f;

	protected float MinRadius = 20f;

	protected float MaxRadius = 80f;

	protected float MaxRadiusChangeTime = 1f;

	protected new CharacterActorComponent? ActorComp => base.ActorComp as CharacterActorComponent;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		base.OnStart();
		base.ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
		return true;
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
		return base.OnEnd();
	}

	protected override void OnTick(float delta)
	{
		UpdateRadius(delta * 0.001f);
	}

	protected override void OnBoidComponentCreated()
	{
		base.OnBoidComponentCreated();
		InitFromRoleBoidParams(CrowdAiController.Instance.RoleParams);
	}

	protected void InitFromRoleBoidParams(RoleBoidParams? @params)
	{
		if (@params != null)
		{
			MaxRadius = @params.MaxRadius;
			MinRadius = @params.MinRadius;
			MaxRadiusChangeTime = @params.MaxRadiusChangeTime;
		}
	}

	protected void UpdateRadius(float delta)
	{
		if (BoidComponent != null)
		{
			MathUtils.Instance.CommonTempVector.DeepCopy(ActorComp.ActorLocationProxy);
			MathUtils.Instance.CommonTempVector.SubtractionEqual(ActorComp.LastActorLocation);
			GravityUtils.Instance.ConvertToPlanarVectorForActor(ActorComp, MathUtils.Instance.CommonTempVector);
			if (MathUtils.Instance.CommonTempVector.SizeSquared() > (double)(delta * delta * 400f))
			{
				CurRadius = MinRadius;
			}
			else
			{
				float num = (MaxRadius - MinRadius) / MaxRadiusChangeTime;
				CurRadius = Math.Min(CurRadius + delta * num, MaxRadius);
			}
			BoidComponent.Radius = CurRadius;
		}
	}

	protected void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		WorldEntity? entity = newEntity.Entity;
		CharacterCrowdAiComponent characterCrowdAiComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterCrowdAiComponent>() : null);
		object obj;
		if (oldEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity2 = oldEntity.Entity;
			obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterCrowdAiComponent>() : null);
		}
		CharacterCrowdAiComponent characterCrowdAiComponent2 = (CharacterCrowdAiComponent)obj;
		if (characterCrowdAiComponent2 != null && characterCrowdAiComponent != null)
		{
			characterCrowdAiComponent.CurRadius = characterCrowdAiComponent2.CurRadius;
			characterCrowdAiComponent.MinRadius = characterCrowdAiComponent2.MinRadius;
			characterCrowdAiComponent.MaxRadius = characterCrowdAiComponent2.MaxRadius;
			characterCrowdAiComponent.MaxRadiusChangeTime = characterCrowdAiComponent2.MaxRadiusChangeTime;
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterCrowdAiComponent characterCrowdAiComponent = (CharacterCrowdAiComponent)(object)componentTemplate;
		CurRadius = characterCrowdAiComponent.CurRadius;
		MinRadius = characterCrowdAiComponent.MinRadius;
		MaxRadius = characterCrowdAiComponent.MaxRadius;
		MaxRadiusChangeTime = characterCrowdAiComponent.MaxRadiusChangeTime;
		return true;
	}
}
