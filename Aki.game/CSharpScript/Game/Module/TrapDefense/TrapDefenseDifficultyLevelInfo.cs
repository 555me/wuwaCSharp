namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseDifficultyLevelInfo : ITrapDefenseDifficultyLevelInfo
{
	public ETrapDefenseDifficultyLevel DifficultyLevel { get; set; }

	public string NameKey { get; set; } = "";

	public string NameBgKey { get; set; } = "";

	public string BgKey { get; set; } = "";

	public string BgLightKey { get; set; } = "";

	public string BgTitleKey { get; set; } = "";

	public string BgFlowerColor { get; set; } = "";

	public string ArtTextShadowColor { get; set; } = "";
}
