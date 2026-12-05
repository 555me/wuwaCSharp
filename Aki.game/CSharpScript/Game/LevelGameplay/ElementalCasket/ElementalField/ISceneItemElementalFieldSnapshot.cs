using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField;

public interface ISceneItemElementalFieldSnapshot<T>
{
	T ShapeType { get; set; }

	bool Enabled { get; set; }

	FVectorDouble Center { get; set; }
}
