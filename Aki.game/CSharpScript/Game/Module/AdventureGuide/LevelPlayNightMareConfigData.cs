namespace CSharpScript.Game.Module.AdventureGuide;

public class LevelPlayNightMareConfigData : ILevelPlayNightMareConfigData
{
	public int LevelPlayId { get; set; }

	public string[] Vars { get; set; }

	public int[] DefaultValues { get; set; }
}
