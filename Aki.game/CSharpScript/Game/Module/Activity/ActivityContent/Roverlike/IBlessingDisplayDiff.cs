using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public interface IBlessingDisplayDiff
{
	List<IRoverlikeBlessingSlotItemData> DataList { get; set; }

	List<int> ChangedSlots { get; set; }

	int Count { get; set; }
}
