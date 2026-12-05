using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Operation;

public class ReplacePlan
{
	public List<DangoBrawlBackpackItemData> AllItemsToMove;

	public PanelPos[] DraggingPos;

	public PanelPos LeftTopPos;

	public int PrimaryExclude;
}
