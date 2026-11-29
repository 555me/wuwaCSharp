namespace CSharpScript.Game.Module.TrapDefense;

public interface ITrapDefenseDifficultyLevelInfo
{
	ETrapDefenseDifficultyLevel DifficultyLevel { get; }

	string NameKey { get; }

	string NameBgKey { get; }

	string BgKey { get; }

	string BgLightKey { get; }

	string BgTitleKey { get; }

	string BgFlowerColor { get; }

	string ArtTextShadowColor { get; }
}
