namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ILevelPlayRecallDataT
{
	public ERecallDataType Type { get; set; }

	public int Id { get; set; }

	public ILevelPlayRecallConfigT RecallConfig { get; set; }

	public ILevelPlayRecallDataT()
	{
		Type = ERecallDataType.LevelPlay;
		Id = 0;
		RecallConfig = null;
	}
}
