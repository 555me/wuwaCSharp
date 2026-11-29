using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Interface;

public interface IDynamicDetectableActorSource
{
	List<AActor> GetDetectableActors();

	void OnActorsEnterField(IReadOnlyList<AActor> actors);

	void OnActorsLeaveField(IReadOnlyList<AActor> actors);
}
