namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseDevelopOpenParam : ITrapDefenseDevelopOpenParam
{
	public bool IsInDungeon { get; set; }

	public int SelectedIndex { get; set; }

	public TrapDefenseLevelData? LevelData { get; set; }
}
