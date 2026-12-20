using CSharpScript.Core.Common;
using CSharpScript.Game;
using CSharpScript.Game.NewWorld.Character.Common.Component;

public sealed class GameBudgetMotorcycleHighSpeedMode : GameBudgetHighSpeedMode
{
	public GameBudgetMotorcycleHighSpeedMode(bool useOnceBuckets)
		: base("EGameBudgetMode.Motorcycle", (EGameBudgetMode)4, useOnceBuckets)
	{
		if (useOnceBuckets || !Info.Instance.IsPcOrGamepadPlatform())
		{
			return;
		}
		Active("legacyOnceMin", () =>
		{
			if (GameBudgetInterfaceController.Instance.MinUpdateFifoBudgetTime.GetValueOrDefault() == 3f)
			{
				GameBudgetInterfaceController.UpdateMinUpdateFifoBudgetTime(6f);
			}
		}, () =>
		{
			if (GameBudgetInterfaceController.Instance.MinUpdateFifoBudgetTime.GetValueOrDefault() == 6f)
			{
				GameBudgetInterfaceController.UpdateMinUpdateFifoBudgetTime(3f);
			}
		});
	}

	protected override BaseMovementSyncComponent? GetMovementSync()
	{
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null)
		{
			return null;
		}
		CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
		if (characterActorComponent == null)
		{
			return null;
		}
		Entity entity = ((EntityComponent)characterActorComponent).Entity;
		if (entity == null)
		{
			return null;
		}
		CharacterDriveVehicleComponent component = entity.GetComponent<CharacterDriveVehicleComponent>();
		if (component == null)
		{
			return null;
		}
		Entity? vehicleEntity = component.VehicleEntity;
		if (vehicleEntity == null)
		{
			return null;
		}
		return vehicleEntity.GetComponent<VehicleMovementSyncComponent>();
	}
}
