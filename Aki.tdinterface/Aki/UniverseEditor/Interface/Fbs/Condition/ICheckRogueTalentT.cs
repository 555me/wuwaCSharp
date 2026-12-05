namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckRogueTalentT
{
	public ERogueStateType Type { get; set; }

	public int Id { get; set; }

	public ICheckRogueTalentT()
	{
		Type = ERogueStateType.Talent;
		Id = 0;
	}
}
