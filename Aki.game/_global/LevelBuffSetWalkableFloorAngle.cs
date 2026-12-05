using System;
using UnrealEngine;

public class LevelBuffSetWalkableFloorAngle : LevelBuffBase
{
	private float OriginalWalkableFloorAngle;

	public LevelBuffSetWalkableFloorAngle(Entity entity, long buffId, string[] @params, float param1, float param2)
		: base(entity, buffId, @params, param1, param2)
	{
	}

	public override void OnCreated()
	{
		UCharacterMovementComponent characterMovement = Entity.GetComponent<CharacterMoveComponent>().CharacterMovement;
		OriginalWalkableFloorAngle = characterMovement.WalkableFloorAngle;
		if (!float.TryParse(Params[0], out var result))
		{
			Log.Instance.Error((ELogModule)33, (ELogAuthor)29, "LevelBuffSetWalkableFloorAngle玩法效果缺少参数", new ReadOnlySpan<(string, object)>(("Buff", (object)BuffId)));
		}
		else
		{
			characterMovement.SetWalkableFloorAngle(result);
		}
	}

	public override void OnRemoved(bool bPremature)
	{
		Entity.GetComponent<CharacterMoveComponent>().CharacterMovement.SetWalkableFloorAngle(OriginalWalkableFloorAngle);
	}
}
