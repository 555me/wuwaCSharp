using AkiClient.Game.Aki.Data.Level.Vehicle;
using UnrealEngine;

public class GongduolaConfig : VehicleConfig
{
	public float RotaryIntertia;

	public float SpeedImpactFactor;

	public float RotationImpactFactor;

	public float TurnForwardInputMinX;

	public float TurnBackwardInputMaxX;

	public float MaxFloatingSpeed;

	public float FloatingFrictionFactor;

	public float BuoyancyBalanceRatio;

	public float StrandedWaterDepthThreshold;

	public float BaseMaxSpeed;

	public float BaseMaxAcceleration;

	public float BaseMinAcceleration;

	public float BaseBrakeAcceleration;

	public float BaseMaxBackwardSpeed;

	public float BaseBackwardAcceleration;

	public float BaseMaxRotYawAcc;

	public float BaseMinRotYawAcc;

	public float BaseRotAngleCoef;

	public float BaseRotSpeedCoef;

	public float BaseRotConstCoef;

	public float BaseMinFriction;

	public float BaseMaxFriction;

	public float BaseMaxRotationSpeed;

	public float BaseRotFrictionFactor;

	public float BaseStaticRotFriction;

	public float BaseTurningForceForwardFactor;

	public float BaseMaxForwardThreshold;

	public float BaseMaxRightThreshold;

	public float SprintExceedLimitSpeed;

	public float SprintExceedLimitDuration;

	public float SprintMaxSpeed;

	public float SprintMaxAcceleration;

	public float SprintMinAcceleration;

	public float SprintBrakeAcceleration;

	public float SprintMaxBackwardSpeed;

	public float SprintBackwardAcceleration;

	public float SprintMaxRotYawAcc;

	public float SprintMinRotYawAcc;

	public float SprintDuration;

	public float SprintStopSpeed;

	public float SprintExtraFriction;

	public float SprintRotAngleCoef;

	public float SprintRotSpeedCoef;

	public float SprintRotConstCoef;

	public float SprintMinFriction;

	public float SprintMaxFriction;

	public float SprintMaxRotationSpeed;

	public float SprintRotFrictionFactor;

	public float SprintStaticRotFriction;

	public float SprintForceInputDuration;

	public float SprintTurningForceForwardFactor;

	public float SprintMaxForwardThreshold;

	public float SprintMaxRightThreshold;

	public float SprintCoolDown;

	public int SprintMaxUsableCount;

	public GongduolaConfig(Entity entity, BP_GongduolaConfig_C? asset)
		: base(entity, asset)
	{
		if (asset != null && ((UnrealObject)asset).IsValid())
		{
			RotaryIntertia = asset.转动惯量;
			SpeedImpactFactor = asset.速度冲击力系数;
			RotationImpactFactor = asset.旋转冲击力系数;
			TurnForwardInputMinX = asset.前向转弯最小X输入;
			TurnBackwardInputMaxX = asset.后向转向最大X输入;
			MaxFloatingSpeed = asset.最大上浮速度;
			FloatingFrictionFactor = asset.漂浮阻力系数;
			BuoyancyBalanceRatio = asset.浮力平衡位置;
			StrandedWaterDepthThreshold = asset.搁浅位置;
			BaseMaxSpeed = asset.前进最大移动速度;
			BaseMaxAcceleration = asset.常态前进加速度;
			BaseMinAcceleration = asset.常态最小加速度;
			BaseMaxRotYawAcc = asset.常态最大转向加速度;
			BaseMinRotYawAcc = asset.常态最小转向加速度;
			BaseMaxBackwardSpeed = asset.常态后退最大移动速度;
			BaseBackwardAcceleration = asset.常态后退加速度;
			BaseBrakeAcceleration = asset.常态刹车加速度;
			BaseTurningForceForwardFactor = asset.常态转向强制前向输入系数;
			BaseMaxForwardThreshold = asset.常态最大前后输入阈值;
			BaseMaxRightThreshold = asset.常态最大左右输入阈值;
			BaseRotAngleCoef = asset.常态转向公式角度修正系数;
			BaseRotSpeedCoef = asset.常态转向公式速度修正系数;
			BaseRotConstCoef = asset.常态转向公式最终修正系数;
			BaseMinFriction = asset.常态径向运动摩擦力;
			BaseMaxFriction = asset.常态横向运动摩擦力;
			BaseMaxRotationSpeed = asset.常态最大转向速度;
			BaseRotFrictionFactor = asset.常态转向摩擦力系数;
			BaseStaticRotFriction = asset.常态转向静止摩擦力;
			SprintExceedLimitSpeed = asset.冲刺超限移动速度;
			SprintExceedLimitDuration = asset.冲刺超限持续时间;
			SprintMaxSpeed = asset.冲刺最大移动速度;
			SprintMaxAcceleration = asset.冲刺前进加速度;
			SprintMinAcceleration = asset.冲刺最小加速度;
			SprintMaxRotYawAcc = asset.冲刺最大转向加速度;
			SprintMinRotYawAcc = asset.冲刺最小转向加速度;
			SprintMaxBackwardSpeed = asset.冲刺后退最大移动速度;
			SprintBackwardAcceleration = asset.冲刺后退加速度;
			SprintBrakeAcceleration = asset.冲刺刹车加速度;
			SprintDuration = asset.冲刺持续时间;
			SprintExtraFriction = asset.超出最大速度时的额外摩擦力;
			SprintTurningForceForwardFactor = asset.冲刺转向强制前向输入系数;
			SprintMaxForwardThreshold = asset.冲刺最大前后输入阈值;
			SprintMaxRightThreshold = asset.冲刺最大左右输入阈值;
			SprintStopSpeed = asset.冲刺停止速度;
			SprintCoolDown = asset.冲刺冷却时间;
			SprintMaxUsableCount = asset.冲刺最大使用次数;
			SprintRotAngleCoef = asset.冲刺转向公式角度修正系数;
			SprintRotSpeedCoef = asset.冲刺转向公式速度修正系数;
			SprintRotConstCoef = asset.冲刺转向公式最终修正系数;
			SprintMinFriction = asset.冲刺径向运动摩擦力;
			SprintMaxFriction = asset.冲刺横向运动摩擦力;
			SprintMaxRotationSpeed = asset.冲刺最大转向速度;
			SprintRotFrictionFactor = asset.冲刺转向摩擦力系数;
			SprintStaticRotFriction = asset.冲刺转向静止摩擦力;
			SprintForceInputDuration = asset.冲刺固定前向输入时间;
		}
	}

	public override VehicleConfig DeepCopy()
	{
		GongduolaConfig gongduolaConfig = new GongduolaConfig(VehicleEntity, null);
		DeepCopyInternal(gongduolaConfig);
		return gongduolaConfig;
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		Entity? vehicleEntity = VehicleEntity;
		VehicleActorComponent vehicleActorComponent = ((vehicleEntity != null) ? vehicleEntity.GetComponent<VehicleActorComponent>() : null);
		if (vehicleActorComponent == null)
		{
			return false;
		}
		InitGongduolaMovement(((AKuroBaseVehicle)vehicleActorComponent.Actor).VehicleMovementComponent);
		InitGongduolaBaseInfo();
		return true;
	}

	protected void InitGongduolaBaseInfo()
	{
		Entity? vehicleEntity = VehicleEntity;
		GongduolaPerformComponent gongduolaPerformComponent = ((vehicleEntity != null) ? vehicleEntity.GetComponent<GongduolaPerformComponent>() : null);
		if (gongduolaPerformComponent != null)
		{
			gongduolaPerformComponent.SprintStopSpeedSquared = SprintStopSpeed * SprintStopSpeed;
			gongduolaPerformComponent.SprintCd = SprintCoolDown;
			gongduolaPerformComponent.SprintUsableCount = SprintMaxUsableCount;
		}
	}

	protected void InitGongduolaMovement(UKuroVehicleMovementComponent movement)
	{
		movement.RotaryInertia = RotaryIntertia;
		movement.SpeedImpactFactor = SpeedImpactFactor;
		movement.RotationImpactFactor = RotationImpactFactor;
		movement.ExtraFrictionWhenExceedMaxSpeed = SprintExtraFriction;
		SetBaseStateMoveConfig(movement);
		SetBuoyancyRelatedConfig(movement);
		Entity? vehicleEntity = VehicleEntity;
		GongduolaInputComponent gongduolaInputComponent = ((vehicleEntity != null) ? vehicleEntity.GetComponent<GongduolaInputComponent>() : null);
		if (gongduolaInputComponent != null)
		{
			gongduolaInputComponent.TurnForwardInputMinX = TurnForwardInputMinX;
			gongduolaInputComponent.TurnBackwardInputMaxX = TurnBackwardInputMaxX;
		}
	}

	public virtual void SetBaseStateMoveConfig(UKuroVehicleMovementComponent movement)
	{
		Entity? vehicleEntity = VehicleEntity;
		GongduolaInputComponent gongduolaInputComponent = ((vehicleEntity != null) ? vehicleEntity.GetComponent<GongduolaInputComponent>() : null);
		if (gongduolaInputComponent != null)
		{
			gongduolaInputComponent.TurningForceInputFactor = BaseTurningForceForwardFactor;
			gongduolaInputComponent.MaxForwardThreshold = BaseMaxForwardThreshold;
			gongduolaInputComponent.MaxRightThreshold = BaseMaxRightThreshold;
		}
		movement.MaxSpeed = BaseMaxSpeed;
		movement.MaxAcceleration = BaseMaxAcceleration;
		movement.MinAcceleration = BaseMinAcceleration;
		movement.MaxBackwardSpeed = BaseMaxBackwardSpeed;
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

	public void SetSprintStateMoveConfig(UKuroVehicleMovementComponent movement)
	{
		Entity? vehicleEntity = VehicleEntity;
		GongduolaInputComponent gongduolaInputComponent = ((vehicleEntity != null) ? vehicleEntity.GetComponent<GongduolaInputComponent>() : null);
		if (gongduolaInputComponent != null)
		{
			gongduolaInputComponent.TurningForceInputFactor = SprintTurningForceForwardFactor;
			gongduolaInputComponent.MaxForwardThreshold = SprintMaxForwardThreshold;
			gongduolaInputComponent.MaxRightThreshold = SprintMaxRightThreshold;
		}
		movement.MaxSpeed = SprintMaxSpeed;
		movement.MaxAcceleration = SprintMaxAcceleration;
		movement.MinAcceleration = SprintMinAcceleration;
		movement.MaxBackwardSpeed = SprintMaxBackwardSpeed;
		movement.MaxBackwardAcceleration = SprintBackwardAcceleration;
		movement.MaxBrakeAcceleration = SprintBrakeAcceleration;
		movement.MaxRotationYawAcceleration = SprintMaxRotYawAcc;
		movement.MinRotationYawAcceleration = SprintMinRotYawAcc;
		movement.RotAngleCoef = SprintRotAngleCoef;
		movement.RotSpeedCoef = SprintRotSpeedCoef;
		movement.RotConstCoef = SprintRotConstCoef;
		movement.MinFriction = SprintMinFriction;
		movement.MaxFriction = SprintMaxFriction;
		movement.MaxRotationSpeed = SprintMaxRotationSpeed;
		movement.RotFrictionFactor = SprintRotFrictionFactor;
		movement.StaticRotFriction = SprintStaticRotFriction;
	}

	public void SetBuoyancyRelatedConfig(UKuroVehicleMovementComponent movement)
	{
		movement.MaxFloatingSpeed = MaxFloatingSpeed;
		movement.FloatingFrictionFactor = FloatingFrictionFactor;
		movement.BuoyancyBalanceRatio = BuoyancyBalanceRatio;
		movement.StrandedWaterDepthThreshold = StrandedWaterDepthThreshold;
	}

	protected override void DeepCopyInternal(VehicleConfig inOut)
	{
		base.DeepCopyInternal(inOut);
		GongduolaConfig gongduolaConfig = (GongduolaConfig)inOut;
		gongduolaConfig.RotaryIntertia = RotaryIntertia;
		gongduolaConfig.SpeedImpactFactor = SpeedImpactFactor;
		gongduolaConfig.RotationImpactFactor = RotationImpactFactor;
		gongduolaConfig.TurnForwardInputMinX = TurnForwardInputMinX;
		gongduolaConfig.TurnBackwardInputMaxX = TurnBackwardInputMaxX;
		gongduolaConfig.MaxFloatingSpeed = MaxFloatingSpeed;
		gongduolaConfig.FloatingFrictionFactor = FloatingFrictionFactor;
		gongduolaConfig.BuoyancyBalanceRatio = BuoyancyBalanceRatio;
		gongduolaConfig.StrandedWaterDepthThreshold = StrandedWaterDepthThreshold;
		gongduolaConfig.BaseMaxSpeed = BaseMaxSpeed;
		gongduolaConfig.BaseMaxAcceleration = BaseMaxAcceleration;
		gongduolaConfig.BaseMinAcceleration = BaseMinAcceleration;
		gongduolaConfig.BaseMaxRotYawAcc = BaseMaxRotYawAcc;
		gongduolaConfig.BaseMinRotYawAcc = BaseMinRotYawAcc;
		gongduolaConfig.BaseMaxBackwardSpeed = BaseMaxBackwardSpeed;
		gongduolaConfig.BaseBackwardAcceleration = BaseBackwardAcceleration;
		gongduolaConfig.BaseBrakeAcceleration = BaseBrakeAcceleration;
		gongduolaConfig.BaseTurningForceForwardFactor = BaseTurningForceForwardFactor;
		gongduolaConfig.BaseMaxForwardThreshold = BaseMaxForwardThreshold;
		gongduolaConfig.BaseMaxRightThreshold = BaseMaxRightThreshold;
		gongduolaConfig.BaseRotAngleCoef = BaseRotAngleCoef;
		gongduolaConfig.BaseRotSpeedCoef = BaseRotSpeedCoef;
		gongduolaConfig.BaseRotConstCoef = BaseRotConstCoef;
		gongduolaConfig.BaseMinFriction = BaseMinFriction;
		gongduolaConfig.BaseMaxFriction = BaseMaxFriction;
		gongduolaConfig.BaseMaxRotationSpeed = BaseMaxRotationSpeed;
		gongduolaConfig.BaseRotFrictionFactor = BaseRotFrictionFactor;
		gongduolaConfig.BaseStaticRotFriction = BaseStaticRotFriction;
		gongduolaConfig.SprintExceedLimitSpeed = SprintExceedLimitSpeed;
		gongduolaConfig.SprintMaxSpeed = SprintMaxSpeed;
		gongduolaConfig.SprintMaxAcceleration = SprintMaxAcceleration;
		gongduolaConfig.SprintMinAcceleration = SprintMinAcceleration;
		gongduolaConfig.SprintMaxRotYawAcc = SprintMaxRotYawAcc;
		gongduolaConfig.SprintMinRotYawAcc = SprintMinRotYawAcc;
		gongduolaConfig.SprintMaxBackwardSpeed = SprintMaxBackwardSpeed;
		gongduolaConfig.SprintBackwardAcceleration = SprintBackwardAcceleration;
		gongduolaConfig.SprintBrakeAcceleration = SprintBrakeAcceleration;
		gongduolaConfig.SprintDuration = SprintDuration;
		gongduolaConfig.SprintExtraFriction = SprintExtraFriction;
		gongduolaConfig.SprintTurningForceForwardFactor = SprintTurningForceForwardFactor;
		gongduolaConfig.SprintMaxForwardThreshold = SprintMaxForwardThreshold;
		gongduolaConfig.SprintMaxRightThreshold = SprintMaxRightThreshold;
		gongduolaConfig.SprintStopSpeed = SprintStopSpeed;
		gongduolaConfig.SprintCoolDown = SprintCoolDown;
		gongduolaConfig.SprintMaxUsableCount = SprintMaxUsableCount;
		gongduolaConfig.SprintRotAngleCoef = SprintRotAngleCoef;
		gongduolaConfig.SprintRotSpeedCoef = SprintRotSpeedCoef;
		gongduolaConfig.SprintRotConstCoef = SprintRotConstCoef;
		gongduolaConfig.SprintMinFriction = SprintMinFriction;
		gongduolaConfig.SprintMaxFriction = SprintMaxFriction;
		gongduolaConfig.SprintMaxRotationSpeed = SprintMaxRotationSpeed;
		gongduolaConfig.SprintRotFrictionFactor = SprintRotFrictionFactor;
		gongduolaConfig.SprintStaticRotFriction = SprintStaticRotFriction;
		gongduolaConfig.SprintForceInputDuration = SprintForceInputDuration;
	}
}
