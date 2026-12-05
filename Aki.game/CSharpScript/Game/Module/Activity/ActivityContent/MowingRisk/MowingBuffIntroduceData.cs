namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public class MowingBuffIntroduceData : IMowingBuffIntroduceData
{
	public string BackgroundPath { get; set; }

	public string LevelTextId { get; set; }

	public string[] LevelTextArgs { get; set; }

	public string NameTextId { get; set; }

	public string TipsTextId { get; set; }

	public string[] TipsArgs { get; set; }

	public string IconPath { get; set; }

	public string HexColor { get; set; }

	public bool IsUnlock { get; set; }
}
