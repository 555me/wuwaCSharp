using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public interface IDangoBrawlBagDropZoneExtra
{
	UUIItem? GetGridContainer();

	void HighlightGrids(PanelPos[] positions, EDangoBrawlGridState state);

	void HighlightGrids(PanelPos[] positions, EDangoBrawlGridState[] states);

	void ClearHighlight();
}
