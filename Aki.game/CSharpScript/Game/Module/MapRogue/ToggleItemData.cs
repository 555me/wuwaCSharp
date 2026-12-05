namespace CSharpScript.Game.Module.MapRogue;

public class ToggleItemData : IToggleItemData
{
	public int Id { get; set; }

	public string Icon { get; set; }

	public string TitleId { get; set; }

	public string DescId { get; set; }

	public string[]? DescParams { get; set; }

	public string? ProgressId { get; set; }

	public string[]? ProgressParams { get; set; }

	public bool IsDisabled { get; set; }
}
