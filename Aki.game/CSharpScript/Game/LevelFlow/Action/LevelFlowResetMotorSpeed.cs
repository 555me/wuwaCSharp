using UnrealEngine;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowResetMotorSpeed : LevelFlowActionBase
{
	private float Speed;

	public LevelFlowResetMotorSpeed Init(float speed)
	{
		Speed = speed;
		return this;
	}

	protected override void OnExecute()
	{
		CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		if (characterActorComponent == null)
		{
			FinishExecute(isSuccess: false);
			return;
		}
		Entity entity = ((EntityComponent)characterActorComponent).Entity;
		CharacterDriveVehicleComponent characterDriveVehicleComponent = ((entity != null) ? entity.CheckGetComponent<CharacterDriveVehicleComponent>() : null);
		if (characterDriveVehicleComponent != null)
		{
			Entity? vehicleEntity = characterDriveVehicleComponent.VehicleEntity;
			if (vehicleEntity != null && ((ObjectBase)vehicleEntity).Valid)
			{
				VehicleActorComponent vehicleActorComponent = characterDriveVehicleComponent.VehicleEntity.CheckGetComponent<VehicleActorComponent>();
				if (vehicleActorComponent == null)
				{
					FinishExecute(isSuccess: false);
					return;
				}
				Vector val = Vector.Create((IVector)(object)vehicleActorComponent.ActorForwardProxy);
				val.Multiply((double)Speed, val);
				vehicleActorComponent.SetActorVelocity(val);
				FinishExecute(isSuccess: true);
				return;
			}
		}
		FinishExecute(isSuccess: false);
	}
}
