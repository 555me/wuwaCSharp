using System.Collections.Generic;

namespace CSharpScript.Game.Module.QuickHack;

public interface IQuickHackHighlightPreProcessResult
{
	HashSet<EntityHandle> NewOnScreenTargetSet { get; set; }

	HashSet<EntityHandle> NewLockTargetSet { get; set; }
}
