using System.Collections.Generic;

public class ItemInteractionPanelData : IItemInteractionPanel
{
	public List<IItemInteractionPanelItemInfo> ItemInfoList { get; set; } = new List<IItemInteractionPanelItemInfo>();
}
