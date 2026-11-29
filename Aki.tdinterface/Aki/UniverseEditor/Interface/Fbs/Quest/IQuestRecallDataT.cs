namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestRecallDataT
{
	public ERecallDataType Type { get; set; }

	public int Id { get; set; }

	public IQuestRecallConfigT RecallConfig { get; set; }

	public IQuestRecallDataT()
	{
		Type = ERecallDataType.LevelPlay;
		Id = 0;
		RecallConfig = null;
	}
}
