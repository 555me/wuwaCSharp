namespace CSharpScript.Game.Module.TrapDefense;

public interface ITrapDefenseDevelopOpenParam
{
	bool IsInDungeon { get; set; }

	int SelectedIndex { get; set; }

	TrapDefenseLevelData? LevelData { get; set; }
}
