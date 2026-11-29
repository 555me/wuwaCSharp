using System.Collections.Generic;
using UnrealEngine;

namespace Aki.Game.NewWorld.Character.Custom.Components.Range;

public interface IRangeShapeWithSimpleShape
{
	IReadOnlyList<UShapeComponent> GetShapeComps();

	IReadOnlyList<UShapeComponent> GetExitShapeComps();
}
