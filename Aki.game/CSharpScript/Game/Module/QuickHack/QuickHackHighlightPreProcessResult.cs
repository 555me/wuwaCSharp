using System.Collections.Generic;

namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackHighlightPreProcessResult : IQuickHackHighlightPreProcessResult
{
	public required HashSet<EntityHandle> NewOnScreenTargetSet { get; set; }

	public required HashSet<EntityHandle> NewLockTargetSet { get; set; }
}
