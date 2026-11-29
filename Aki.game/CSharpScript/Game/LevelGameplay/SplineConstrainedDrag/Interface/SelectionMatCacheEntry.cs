using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.Interface;

public class SelectionMatCacheEntry : ISelectionMatCacheEntry
{
	public ItemMaterialControllerActorData? Asset { get; set; }

	public required HashSet<int> RefHolders { get; set; }
}
