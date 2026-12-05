using System.Collections.Generic;

namespace CSharpScript.Game.Module.Manufacture.Compose.QuicklyPopup;

public class IComposePopupGridItemData
{
	public ISelectedData Item { get; set; }

	public EGridState State { get; set; }

	public List<ISelectedData>? ComposeList { get; set; }

	public int? UsedCount { get; set; }
}
