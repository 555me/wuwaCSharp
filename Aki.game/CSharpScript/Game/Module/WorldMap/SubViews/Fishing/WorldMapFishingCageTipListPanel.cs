using CSharpScript.Game.Module.WorldMap.SubViews.Common.TipList;

namespace CSharpScript.Game.Module.WorldMap.SubViews.Fishing;

public class WorldMapFishingCageTipListPanel : WorldMapSecondaryTipListPanel
{
	protected override WorldMapSecondaryTipListItem CreateListItem()
	{
		return new WorldMapFishingCageTipListItem();
	}
}
