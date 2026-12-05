namespace CSharpScript.Game.Module.RogueBattle;

public interface IFetterData
{
	int Id { get; set; }

	int Lv { get; set; }

	int Star { get; set; }

	bool IsLevelUp { get; set; }
}
