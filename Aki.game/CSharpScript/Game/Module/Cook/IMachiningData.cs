using System.Collections.Generic;

namespace CSharpScript.Game.Module.Cook;

public interface IMachiningData : ICookItemData
{
	List<int> InteractiveList { get; set; }

	List<int> UnlockList { get; set; }

	int IsMachining { get; set; }
}
