namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRollBlockItemQuantumObstacleT
{
	public ERollBlockItemType Type { get; set; }

	public bool InitActive { get; set; }

	public IRollBlockItemQuantumObstacleT()
	{
		Type = ERollBlockItemType.BreakableObstacle;
		InitActive = false;
	}
}
