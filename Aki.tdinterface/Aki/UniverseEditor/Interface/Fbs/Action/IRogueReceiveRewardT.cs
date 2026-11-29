namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRogueReceiveRewardT
{
	public ERogueRewardReceiveType RogueRewardReceiveType { get; set; }

	public byte NullMask { get; set; }

	public IRogueReceiveRewardT()
	{
		RogueRewardReceiveType = ERogueRewardReceiveType.ReceiveByCount;
		NullMask = 0;
	}
}
