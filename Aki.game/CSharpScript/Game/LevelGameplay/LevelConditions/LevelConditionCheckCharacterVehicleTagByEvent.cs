using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckCharacterVehicleTagByEvent : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor inTrigger, params object[] eventArgs)
	{
		if (eventArgs == null || eventArgs.Length < 4)
		{
			return false;
		}
		if ((int)eventArgs[2] >= (int)eventArgs[3])
		{
			return false;
		}
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null)
		{
			return false;
		}
		int num = (int)eventArgs[0];
		if (num == getCurrentEntity.Id)
		{
			return true;
		}
		CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		if (characterActorComponent == null)
		{
			return false;
		}
		CharacterDriveVehicleComponent characterDriveVehicleComponent = ((EntityComponent)characterActorComponent).Entity.CheckGetComponent<CharacterDriveVehicleComponent>();
		if (characterDriveVehicleComponent == null)
		{
			return false;
		}
		if (num == ((ObjectBase)(characterDriveVehicleComponent.VehicleEntity?)).Id)
		{
			return true;
		}
		return false;
	}
}
