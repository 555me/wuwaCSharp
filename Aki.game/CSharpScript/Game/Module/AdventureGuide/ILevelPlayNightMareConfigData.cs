namespace CSharpScript.Game.Module.AdventureGuide;

public interface ILevelPlayNightMareConfigData
{
	int LevelPlayId { get; set; }

	string[] Vars { get; set; }

	int[] DefaultValues { get; set; }
}
