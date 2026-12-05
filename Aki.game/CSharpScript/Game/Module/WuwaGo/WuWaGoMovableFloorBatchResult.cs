using System.Collections.Generic;

namespace CSharpScript.Game.Module.WuwaGo;

public class WuWaGoMovableFloorBatchResult : IWuWaGoMovableFloorBatchResult
{
	public required bool Committed { get; init; }

	public required IReadOnlyList<int> MovedRoleIds { get; init; }
}
