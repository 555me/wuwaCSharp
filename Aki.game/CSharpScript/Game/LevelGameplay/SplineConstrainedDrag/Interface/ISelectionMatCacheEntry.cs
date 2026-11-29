using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.Interface;

public interface ISelectionMatCacheEntry
{
	ItemMaterialControllerActorData? Asset { get; set; }

	HashSet<int> RefHolders { get; set; }
}
