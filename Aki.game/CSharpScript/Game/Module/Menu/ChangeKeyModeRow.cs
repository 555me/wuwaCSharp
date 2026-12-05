namespace CSharpScript.Game.Module.Menu;

public class ChangeKeyModeRow : IChangeKeyModeRow
{
	public string RowSpriteResourceId { get; set; } = "";

	public string DescriptionA { get; set; } = "";

	public object[]? DescriptionParametersA { get; set; }

	public string DescriptionB { get; set; } = "";

	public object[]? DescriptionParametersB { get; set; }
}
