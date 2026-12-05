namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRollBlockBaseT
{
	public ERollBlockBlockType Type { get; set; }

	public int BlockId { get; set; }

	public IRollBlockBaseT()
	{
		Type = ERollBlockBlockType.Block1;
		BlockId = 0;
	}
}
