using UnrealEngine;

namespace CSharpScript.Game.Module.MovieMode;

public interface IUiItemAspectOffsetConfig
{
	UUIItem UiItem { get; set; }

	Vector2D OriginalOffset { get; set; }

	float OffsetWidthDirection { get; set; }

	float OffsetHeightDirection { get; set; }
}
