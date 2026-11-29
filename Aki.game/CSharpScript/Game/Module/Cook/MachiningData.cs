using System.Collections.Generic;

namespace CSharpScript.Game.Module.Cook;

public class MachiningData : IMachiningData, ICookItemData
{
	public ECookListType MainType { get; set; }

	public int ItemId { get; set; }

	public bool IsNew { get; set; }

	public int Quality { get; set; }

	public bool IsUnLock { get; set; }

	public List<int> InteractiveList { get; set; }

	public List<int> UnlockList { get; set; }

	public int IsMachining { get; set; }
}
