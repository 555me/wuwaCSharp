namespace CSharpScript.Game.Module.WorldMap.SubViews.Common.TipList;

public interface IWorldMapFishingCageSecondaryTipItemParam : IWorldMapSecondaryTipItemParam
{
	int RelativeId { get; set; }

	EFishingCageSecondaryTipItemType TipItemType { get; set; }
}
