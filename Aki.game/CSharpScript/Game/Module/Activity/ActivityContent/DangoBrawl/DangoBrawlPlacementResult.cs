using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public sealed class DangoBrawlPlacementResult
{
	public EDangoBrawlPlaceMode Mode;

	public EDangoBrawlPlaceMode PrimaryMode;

	public DangoBrawlFollowerVerdict[] FollowerVerdicts = Array.Empty<DangoBrawlFollowerVerdict>();

	public DangoBrawlPlacedCell[] PlacedCells = Array.Empty<DangoBrawlPlacedCell>();

	public PanelPos PrimaryLeftTop;

	public EDangoBrawlRotate PrimaryRotate;

	public PanelPos[] PrimaryDraggingPos = Array.Empty<PanelPos>();

	public DangoBrawlReplacedItem[] ItemsToReplace = Array.Empty<DangoBrawlReplacedItem>();
}
