using System.Collections.Generic;

namespace Aki.Game.NewWorld.Character.Custom.Components.Range;

public interface IRangeShapeDebug
{
	IReadOnlyList<string> GetRangeShapeWorldTransformsDebugString();
}
