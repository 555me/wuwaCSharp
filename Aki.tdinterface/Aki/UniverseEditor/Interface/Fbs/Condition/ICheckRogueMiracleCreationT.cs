namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckRogueMiracleCreationT
{
	public ERogueStateType Type { get; set; }

	public int Id { get; set; }

	public ICheckRogueMiracleCreationT()
	{
		Type = ERogueStateType.Talent;
		Id = 0;
	}
}
