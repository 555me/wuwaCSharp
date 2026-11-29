namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRollBlock1T
{
	public ERollBlockBlockType Type { get; set; }

	public int BlockId { get; set; }

	public IRollBlock1T()
	{
		Type = ERollBlockBlockType.Block1;
		BlockId = 0;
	}
}
