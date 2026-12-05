using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents.Vehicle;

public class LevelEventVehicleSetSpeedImmediately : LevelEventBase
{
	public LevelEventVehicleSetSpeedImmediately(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Invalid comparison between Unknown and I4
		ISetVehicleSpeedImmediatelyType setSpeedConfig = ((VehicleSetSpeedImmediately)((inParams is VehicleSetSpeedImmediately) ? inParams : null)).SetSpeedConfig;
		CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid)
		{
			return;
		}
		Entity val = ((EntityComponent)characterActorComponent).Entity.CheckGetComponent<CharacterDriveVehicleComponent>()?.VehicleEntity;
		if (val == null || !((ObjectBase)val).Valid)
		{
			return;
		}
		VehicleMoveComponent vehicleMoveComponent = val.CheckGetComponent<VehicleMoveComponent>();
		VehicleActorComponent vehicleActorComponent = val.CheckGetComponent<VehicleActorComponent>();
		if (vehicleMoveComponent == null || !((EntityComponent)vehicleMoveComponent).Valid || vehicleActorComponent == null || !((EntityComponent)vehicleActorComponent).Valid)
		{
			return;
		}
		ESetVehicleSpeedImmediatelyType type = setSpeedConfig.Type;
		if ((int)type != 0)
		{
			if ((int)type == 1)
			{
				ISetHorizontalVerticalSpeedImmediately val2 = (ISetHorizontalVerticalSpeedImmediately)(object)((setSpeedConfig is ISetHorizontalVerticalSpeedImmediately) ? setSpeedConfig : null);
				MathUtils.Instance.CommonTempVector2.DeepCopy(vehicleActorComponent.ActorVelocityProxy);
				double num = GravityUtils.Instance.GetZnInGravityForActor(vehicleActorComponent, vehicleActorComponent.ActorVelocityProxy);
				if (val2.VerticalSpeed != null)
				{
					num = LevelGamePlayController.Instance.ConstraintProcessedValue(val2.VerticalSpeed, num);
				}
				if (val2.HorizontalSpeed != null)
				{
					MathUtils.Instance.CommonTempVector.DeepCopy(vehicleActorComponent.ActorVelocityProxy);
					GravityUtils.Instance.ConvertToPlanarVectorForActor(vehicleActorComponent, MathUtils.Instance.CommonTempVector);
					double num2 = LevelGamePlayController.Instance.ConstraintProcessedValue(val2.HorizontalSpeed, MathUtils.Instance.CommonTempVector.Size());
					MathUtils.Instance.CommonTempVector.GetSafeNormal(MathUtils.Instance.CommonTempVector2, 9.99999993922529E-09);
					MathUtils.Instance.CommonTempVector2.MultiplyEqual(num2);
				}
				GravityUtils.Instance.SetZnInGravityForActor(vehicleActorComponent, MathUtils.Instance.CommonTempVector2, num);
				vehicleMoveComponent.SetForceSpeed((IVector)(object)MathUtils.Instance.CommonTempVector2);
			}
		}
		else
		{
			double num3 = LevelGamePlayController.Instance.ConstraintProcessedValue(((ISetTotalVehicleSpeedImmediately)((setSpeedConfig is ISetTotalVehicleSpeedImmediately) ? setSpeedConfig : null)).Speed, vehicleActorComponent.ActorVelocityProxy.Size());
			vehicleActorComponent.ActorVelocityProxy.GetSafeNormal(MathUtils.Instance.CommonTempVector, 9.99999993922529E-09);
			vehicleMoveComponent.SetForceSpeed((IVector)(object)MathUtils.Instance.CommonTempVector.MultiplyEqual(num3));
		}
	}
}
