namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public interface IMowingBuffIntroduceData
{
	string BackgroundPath { get; set; }

	string LevelTextId { get; set; }

	string[] LevelTextArgs { get; set; }

	string NameTextId { get; set; }

	string TipsTextId { get; set; }

	string[] TipsArgs { get; set; }

	string IconPath { get; set; }

	string HexColor { get; set; }

	bool IsUnlock { get; set; }
}
