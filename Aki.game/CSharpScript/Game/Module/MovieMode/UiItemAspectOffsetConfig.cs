using UnrealEngine;

namespace CSharpScript.Game.Module.MovieMode;

public class UiItemAspectOffsetConfig : IUiItemAspectOffsetConfig
{
	public required UUIItem UiItem { get; set; }

	public required Vector2D OriginalOffset { get; set; }

	public required float OffsetWidthDirection { get; set; }

	public required float OffsetHeightDirection { get; set; }
}
