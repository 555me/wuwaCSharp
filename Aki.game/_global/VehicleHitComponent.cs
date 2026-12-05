using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;

public class VehicleHitComponent : BaseHitComponent
{
	private VehicleActorComponent? ActorComp;

	private BaseDamageComponent? DamageComp;

	private VehiclePerformComponent? PerformComp;

	private PawnTimeScaleComponent? TimeScaleComp;

	private OnHitMaterialAction? OnHitMaterialAction;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<VehicleActorComponent>();
		DamageComp = ((EntityComponent)this).Entity.GetComponent<BaseDamageComponent>();
		PerformComp = ((EntityComponent)this).Entity.GetComponent<VehiclePerformComponent>();
		TimeScaleComp = ((EntityComponent)this).Entity.GetComponent<PawnTimeScaleComponent>();
		CharRenderingComponent charRenderingComponent = ActorComp?.Actor.CharRenderingComponent;
		if (charRenderingComponent != null)
		{
			OnHitMaterialAction = new OnHitMaterialAction(charRenderingComponent, TimeScaleComp);
		}
		return true;
	}

	protected override bool OnEnd()
	{
		if (OnHitMaterialAction != null)
		{
			OnHitMaterialAction.Dispose();
			OnHitMaterialAction = null;
		}
		return true;
	}

	public void OnHit(HitInformation hitData, BulletInfo bulletInfo)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		long damageId = hitData.DamageId;
		if (damageId >= 1)
		{
			long? contextId = bulletInfo.ContextId;
			DamageComp?.ExecuteBulletDamage(hitData.BulletEntityId, new BulletDamageParams
			{
				DamageDataId = damageId,
				SkillLevel = hitData.SkillLevel,
				Attacker = hitData.Attacker,
				DirectTarget = (hitData.DirectTarget ?? ((EntityComponent)this).Entity),
				HitPosition = hitData.HitPosition.ToUeVector(false),
				IsAddEnergy = false,
				IsCounterAttack = false,
				ForceCritical = false,
				IsBlocked = false,
				PartId = -1,
				ExtraRate = 1f,
				BulletId = hitData.BulletId
			}, contextId.Value);
		}
		VehiclePerformComponent? performComp = PerformComp;
		if (performComp == null || performComp.CheckCanPerformHit())
		{
			PerformComp?.OnBulletHit(hitData, bulletInfo);
			ProcessOnHitMaterial(hitData);
		}
		long attackerCreatureDataId = bulletInfo.AttackerCreatureDataComp?.GetCreatureDataId() ?? 0;
		HitRequest(bulletInfo.Entity, attackerCreatureDataId, hitData);
	}

	public void ProcessOnHitMaterial(HitInformation hitData)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (!BulletModel.Instance.OpenHitMaterial || OnHitMaterialAction == null)
		{
			return;
		}
		FName onHitMaterialEffect = hitData.ReBulletData.Render.OnHitMaterialEffect;
		if (FNameUtil.IsNothing(onHitMaterialEffect))
		{
			return;
		}
		Entity attacker = hitData.Attacker;
		int bulletEntityId = hitData.BulletEntityId;
		int id = ((ObjectBase)attacker).Id;
		if (OnHitMaterialAction.ComparePriority(bulletEntityId, id))
		{
			OnHitMaterialAction.Stop(force: true);
			string text = null;
			BaseActorComponent baseActorComponent = ((attacker != null) ? attacker.GetComponent<BaseActorComponent>() : null);
			if (baseActorComponent != null)
			{
				text = baseActorComponent?.GetReplaceEffect(((object)onHitMaterialEffect/*cast due to constrained. prefix*/).ToString());
			}
			OnHitMaterialAction.Start(text ?? ((object)onHitMaterialEffect/*cast due to constrained. prefix*/).ToString(), BulletModel.Instance.OnHitMaterialMsDelay, bulletEntityId, id);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		VehicleHitComponent vehicleHitComponent = (VehicleHitComponent)(object)componentTemplate;
		if (vehicleHitComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (vehicleHitComponent.DamageComp == null)
		{
			DamageComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DamageComp), "DamageComp"))
		{
			return false;
		}
		if (vehicleHitComponent.PerformComp == null)
		{
			PerformComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PerformComp), "PerformComp"))
		{
			return false;
		}
		if (vehicleHitComponent.TimeScaleComp == null)
		{
			TimeScaleComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TimeScaleComp), "TimeScaleComp"))
		{
			return false;
		}
		if (vehicleHitComponent.OnHitMaterialAction == null)
		{
			OnHitMaterialAction = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnHitMaterialAction), "OnHitMaterialAction"))
		{
			return false;
		}
		return true;
	}
}
