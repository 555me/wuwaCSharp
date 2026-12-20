namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Gameplay;

internal sealed class DartsSkillShowData
{
	public EDartsSide Side { get; }

	public string IconPath { get; private set; } = string.Empty;

	public string Title { get; private set; } = string.Empty;

	public string SkillNameTextId { get; private set; } = string.Empty;

	public string SkillDescriptionTextId { get; private set; } = string.Empty;

	public DartsSkillShowData(EDartsSide side)
	{
		Side = side;
	}

	public void SetContent(string iconPath, string title, string? skillNameTextId, string? skillDescriptionTextId)
	{
		IconPath = iconPath;
		Title = title;
		SkillNameTextId = skillNameTextId ?? string.Empty;
		SkillDescriptionTextId = skillDescriptionTextId ?? string.Empty;
	}
}
