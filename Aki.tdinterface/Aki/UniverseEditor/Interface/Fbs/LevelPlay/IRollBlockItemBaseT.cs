namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRollBlockItemBaseT
{
	public ERollBlockItemType Type { get; set; }

	public IRollBlockItemBaseT()
	{
		Type = ERollBlockItemType.BreakableObstacle;
	}
}
