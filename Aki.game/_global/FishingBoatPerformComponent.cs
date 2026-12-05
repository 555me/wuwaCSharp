using System;
using Aki.Protocol;
using AkiClient.Game.Aki.Data.Level.Vehicle;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using UnrealEngine;

public class FishingBoatPerformComponent : GongduolaPerformComponent
{
	private BaseAttributeComponent? AttributeComp;

	private readonly Vector HitDirect = Vector.Create();

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedPostActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedTickInternal => true;

	public override bool NeedAfterTickInternal => true;

	protected override bool OnInit()
	{
		if (!((EntityComponent)this).OnInit())
		{
			return false;
		}
		IsHidePassenger = true;
		return true;
	}

	protected override bool OnStart()
	{
		if (!base.OnStart())
		{
			return false;
		}
		AttributeComp = ((EntityComponent)this).Entity.GetComponent<BaseAttributeComponent>();
		if (AttributeComp != null)
		{
			AttributeComp.AddListener((EAttributeType)113, OnSpeedRatioChanged, "FishingBoatPerformComponent");
		}
		return true;
	}

	protected override void OnActivate()
	{
		base.OnActivate();
		long valueOrDefault = (ActorComp?.CreatureData?.GetCreatureDataId()).GetValueOrDefault();
		FishingModel.Instance.GetShipData().RefreshShipEntity(valueOrDefault);
	}

	protected override bool OnEnd()
	{
		if (AttributeComp != null)
		{
			AttributeComp.RemoveListener((EAttributeType)113, OnSpeedRatioChanged);
		}
		return base.OnEnd();
	}

	protected override bool InitVehicleConfig()
	{
		BP_VehicleConfig_C bP_VehicleConfig_C = LoadVehicleConfigAsset();
		if (bP_VehicleConfig_C == null || !((UnrealObject)bP_VehicleConfig_C).IsValid())
		{
			return false;
		}
		Config = new FishingBoatConfig(((EntityComponent)this).Entity, bP_VehicleConfig_C as BP_GongduolaConfig_C);
		ConfigInternal = Config.DeepCopy();
		return Config.Init();
	}

	private void OnSpeedRatioChanged(EAttributeType attrId, float newValue, float oldValue)
	{
		if (!IsSprint)
		{
			(Config as FishingBoatConfig).SetBaseStateMoveConfig(((AKuroBaseVehicle)ActorComp.Actor).VehicleMovementComponent);
		}
	}

	public override bool CheckCanPerformHit()
	{
		foreach (VehiclePassengerInfo value in PassengerInfoMap.Values)
		{
			if (value.IsDriver && value.IsRolePassenger())
			{
				return true;
			}
		}
		return false;
	}

	public override void OnBulletHit(HitInformation hitData, BulletInfo bulletInfo)
	{
		if (ActorComp == null)
		{
			return;
		}
		BaseActorComponent attackerActorComp = bulletInfo.AttackerActorComp;
		if (attackerActorComp != null && ((EntityComponent)attackerActorComp).Valid)
		{
			ActorComp.ActorLocationProxy.Subtraction(attackerActorComp.ActorLocationProxy, HitDirect);
			if (!HitDirect.Normalize(9.99999993922529E-09))
			{
				ActorComp.ActorForwardProxy.Multiply(-1.0, HitDirect);
			}
		}
		else
		{
			ActorComp.ActorForwardProxy.Multiply(-1.0, HitDirect);
		}
		CollisionStrength = 1f;
		HitDirect.GetSafeNormal2D(HitDirect, 9.99999993922529E-09);
		float num = (float)(Math.Acos(HitDirect.CosineAngle2D(ActorComp.ActorForwardProxy, 9.999999747378752E-05)) * 57.295780181884766);
		CollisionDirection = num * (float)Math.Sign(HitDirect.DotProduct(ActorComp.ActorRightProxy));
		BeginCollisionPerform();
	}

	public void FishingBoatEnterSprint(float sprintMaxSpeedRatio, float sprintExceedLimitDuration, float sprintDuration)
	{
		(Config as FishingBoatConfig).RefreshSprintConfig(sprintMaxSpeedRatio, sprintExceedLimitDuration, sprintDuration);
		TryEnterSprint();
	}

	public bool CheckCanSprint()
	{
		if (IsInSprintStartAction || ActorComp.InputDirectProxy.X < 0.0)
		{
			return false;
		}
		return true;
	}

	public override bool TryEnterSprint(bool fromEvent = false)
	{
		if (CheckCanSprint())
		{
			IsEnterSprint = true;
			return true;
		}
		return false;
	}

	public override void HandlePendingDestroy()
	{
		CreatureController.Instance.DelayRemoveEntityFinished(((EntityComponent)this).Entity);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		FishingBoatPerformComponent fishingBoatPerformComponent = (FishingBoatPerformComponent)(object)componentTemplate;
		if (fishingBoatPerformComponent.AttributeComp == null)
		{
			AttributeComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AttributeComp), "AttributeComp"))
		{
			return false;
		}
		if (fishingBoatPerformComponent.HitDirect != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HitDirect), "HitDirect"))
		{
			return false;
		}
		return true;
	}
}
