using System;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField;

public interface ISceneItemElementalFieldBoxSnapshot : ISceneItemElementalFieldSnapshot<ESceneItemElementalFieldShapeType>
{
	FVectorDouble BoxSize { get; set; }

	Nullable BoxRotation { get; set; }
}
