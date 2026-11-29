using Aki.Protocol;
using AkiClient.Game.Aki.Data.Level.Vehicle;
using UnrealEngine;

public class FishingBoatConfig : GongduolaConfig
{
	private float RealMaxSpeed;

	public FishingBoatConfig(Entity entity, BP_GongduolaConfig_C? asset)
		: base(entity, asset)
	{
	}

	public override VehicleConfig DeepCopy()
	{
		FishingBoatConfig fishingBoatConfig = new FishingBoatConfig(VehicleEntity, null);
		DeepCopyInternal(fishingBoatConfig);
		return fishingBoatConfig;
	}

	public override void SetBaseStateMoveConfig(UKuroVehicleMovementComponent movement)
	{
		Entity? vehicleEntity = VehicleEntity;
		GongduolaInputComponent gongduolaInputComponent = ((vehicleEntity != null) ? vehicleEntity.GetComponent<GongduolaInputComponent>() : null);
		if (gongduolaInputComponent != null)
		{
			gongduolaInputComponent.TurningForceInputFactor = BaseTurningForceForwardFactor;
			gongduolaInputComponent.MaxForwardThreshold = BaseMaxForwardThreshold;
			gongduolaInputComponent.MaxRightThreshold = BaseMaxRightThreshold;
		}
		float num = 1f;
		Entity? vehicleEntity2 = VehicleEntity;
		BaseAttributeComponent baseAttributeComponent = ((vehicleEntity2 != null) ? vehicleEntity2.GetComponent<BaseAttributeComponent>() : null);
		if (baseAttributeComponent != null)
		{
			num = baseAttributeComponent.GetCurrentValue((EAttributeType)113);
			num /= 10000f;
		}
		RealMaxSpeed = BaseMaxSpeed * num;
		movement.MaxSpeed = RealMaxSpeed;
		movement.MaxAcceleration = BaseMaxAcceleration;
		movement.MinAcceleration = BaseMinAcceleration;
		movement.MaxBackwardSpeed = BaseMaxBackwardSpeed * num;
		movement.MaxBackwardAcceleration = BaseBackwardAcceleration;
		movement.MaxBrakeAcceleration = BaseBrakeAcceleration;
		movement.MaxRotationYawAcceleration = BaseMaxRotYawAcc;
		movement.MinRotationYawAcceleration = BaseMinRotYawAcc;
		movement.RotAngleCoef = BaseRotAngleCoef;
		movement.RotSpeedCoef = BaseRotSpeedCoef;
		movement.RotConstCoef = BaseRotConstCoef;
		movement.MinFriction = BaseMinFriction;
		movement.MaxFriction = BaseMaxFriction;
		movement.MaxRotationSpeed = BaseMaxRotationSpeed;
		movement.RotFrictionFactor = BaseRotFrictionFactor;
		movement.StaticRotFriction = BaseStaticRotFriction;
	}

	public void RefreshSprintConfig(float sprintMaxSpeedRatio, float sprintExceedLimitDuration, float sprintDuration)
	{
		float num = RealMaxSpeed * sprintMaxSpeedRatio;
		SprintMaxSpeed = ((num <= SprintExceedLimitSpeed) ? num : SprintExceedLimitSpeed);
		SprintExceedLimitDuration = ((sprintExceedLimitDuration <= sprintDuration) ? sprintExceedLimitDuration : sprintDuration);
		SprintDuration = sprintDuration;
		SprintBrakeAcceleration = 3000f;
	}

	protected override void DeepCopyInternal(VehicleConfig inOut)
	{
		base.DeepCopyInternal(inOut);
		((FishingBoatConfig)inOut).RealMaxSpeed = RealMaxSpeed;
	}
}
