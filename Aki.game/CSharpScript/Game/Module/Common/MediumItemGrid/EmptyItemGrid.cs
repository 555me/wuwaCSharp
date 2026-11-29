namespace CSharpScript.Game.Module.Common.MediumItemGrid;

public class EmptyItemGrid : IMediumItemGridBase
{
	public object? Data;

	public string? BottomTextId;

	public object[]? BottomTextParameter;

	public string? BottomText;

	public EMediumItemGridType Type => EMediumItemGridType.Empty;
}
