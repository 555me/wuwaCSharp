using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class BlessingDisplayDiff : IBlessingDisplayDiff
{
	public List<IRoverlikeBlessingSlotItemData> DataList { get; set; }

	public List<int> ChangedSlots { get; set; }

	public int Count { get; set; }
}
