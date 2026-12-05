namespace CSharpScript.Game.Module.MapRogue;

public interface IToggleItemData
{
	int Id { get; set; }

	string Icon { get; set; }

	string TitleId { get; set; }

	string DescId { get; set; }

	string[]? DescParams { get; set; }

	string? ProgressId { get; set; }

	string[]? ProgressParams { get; set; }

	bool IsDisabled { get; set; }
}
