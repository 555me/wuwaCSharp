namespace CSharpScript.Game.Module.Menu.KeySettingsView;

public class ChangeKeyModeRowData
{
	public readonly int Index;

	public readonly string? SpriteResourceId;

	public readonly string? DescriptionA;

	public readonly string? DescriptionB;

	public readonly object[]? DescriptionParametersA;

	public readonly object[]? DescriptionParametersB;

	public ChangeKeyModeRowData(int index, IChangeKeyModeRow changeKeyModeRow)
	{
		Index = index;
		SpriteResourceId = changeKeyModeRow.RowSpriteResourceId;
		DescriptionA = changeKeyModeRow.DescriptionA;
		DescriptionB = changeKeyModeRow.DescriptionB;
		DescriptionParametersA = changeKeyModeRow.DescriptionParametersA;
		DescriptionParametersB = changeKeyModeRow.DescriptionParametersB;
	}
}
