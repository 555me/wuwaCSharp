using System;

namespace CSharpScript.Game.Module.Common.MediumItemGrid;

public class OnlyEmptyItemGrid : IMediumItemGridBase
{
	public Action? OnClickedCallback;

	public bool? IsClickable;

	public object? Data;

	public EMediumItemGridType Type => EMediumItemGridType.OnlyEmpty;
}
