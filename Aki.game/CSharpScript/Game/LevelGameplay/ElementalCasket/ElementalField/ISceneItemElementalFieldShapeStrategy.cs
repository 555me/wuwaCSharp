using System;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField;

public interface ISceneItemElementalFieldShapeStrategy
{
	ESceneItemElementalFieldShapeType ShapeType { get; }

	Action<UKuroFastCollisionShapeComponent> ApplyStaticConfig { get; }

	Action<UKuroFastCollisionShapeComponent?>? SyncRuntime { get; }

	Func<ISceneItemElementalFieldSnapshot<ESceneItemElementalFieldShapeType>, ISceneItemElementalFieldSnapshot<ESceneItemElementalFieldShapeType>> FillSnapshot { get; }
}
