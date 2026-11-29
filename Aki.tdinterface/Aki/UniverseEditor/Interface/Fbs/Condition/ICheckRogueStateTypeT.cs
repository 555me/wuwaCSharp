namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckRogueStateTypeT
{
	public ERogueStateType Type { get; set; }

	public ICheckRogueStateTypeT()
	{
		Type = ERogueStateType.Talent;
	}
}
