namespace CSharpScript.Game.Module.Menu;

public interface IChangeKeyModeRow
{
	string RowSpriteResourceId { get; set; }

	string DescriptionA { get; set; }

	object[]? DescriptionParametersA { get; set; }

	string DescriptionB { get; set; }

	object[]? DescriptionParametersB { get; set; }
}
