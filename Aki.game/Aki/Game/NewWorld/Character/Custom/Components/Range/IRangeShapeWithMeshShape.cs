using UnrealEngine;

namespace Aki.Game.NewWorld.Character.Custom.Components.Range;

public interface IRangeShapeWithMeshShape
{
	UStaticMeshComponent? GetMeshComp();

	UStaticMeshComponent? GetExitMeshComp();
}
