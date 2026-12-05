namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRollBlock2T
{
	public ERollBlockBlockType Type { get; set; }

	public int BlockId { get; set; }

	public ERollBlockLayType LayType { get; set; }

	public byte NullMask { get; set; }

	public IRollBlock2T()
	{
		Type = ERollBlockBlockType.Block1;
		BlockId = 0;
		LayType = ERollBlockLayType.Left;
		NullMask = 0;
	}
}
