using System.Collections.Generic;

namespace CSharpScript.Game.Module.WuwaGo;

public interface IWuWaGoMovableFloorBatchResult
{
	bool Committed { get; }

	IReadOnlyList<int> MovedRoleIds { get; }
}
