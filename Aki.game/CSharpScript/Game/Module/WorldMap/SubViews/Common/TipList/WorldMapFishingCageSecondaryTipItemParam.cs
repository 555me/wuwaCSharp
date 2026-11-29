namespace CSharpScript.Game.Module.WorldMap.SubViews.Common.TipList;

public class WorldMapFishingCageSecondaryTipItemParam : IWorldMapFishingCageSecondaryTipItemParam, IWorldMapSecondaryTipItemParam
{
	public string Name { get; set; }

	public string Desc { get; set; }

	public int RelativeId { get; set; }

	public EFishingCageSecondaryTipItemType TipItemType { get; set; }
}
