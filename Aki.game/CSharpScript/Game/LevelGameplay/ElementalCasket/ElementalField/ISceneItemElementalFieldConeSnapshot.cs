using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField;

public interface ISceneItemElementalFieldConeSnapshot : ISceneItemElementalFieldSnapshot<ESceneItemElementalFieldShapeType>
{
	FVector ConeAxis { get; set; }

	double ConeHalfAngle { get; set; }

	double ConeHeight { get; set; }
}
