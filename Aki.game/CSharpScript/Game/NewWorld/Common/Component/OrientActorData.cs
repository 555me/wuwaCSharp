using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Common.Component;

internal class OrientActorData
{
	public AActor OriginActor;

	public BaseActorComponent TargetActor;

	public OrientActorData(AActor origin, BaseActorComponent target)
	{
		OriginActor = origin;
		TargetActor = target;
	}
}
