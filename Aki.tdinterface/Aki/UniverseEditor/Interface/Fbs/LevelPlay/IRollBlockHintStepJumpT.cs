namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRollBlockHintStepJumpT
{
	public ERollBlockHintStepType Type { get; set; }

	public int BlockId { get; set; }

	public ERollBlockLayType Direction { get; set; }

	public IRollBlockHintStepJumpT()
	{
		Type = ERollBlockHintStepType.Roll;
		BlockId = 0;
		Direction = ERollBlockLayType.Left;
	}
}
