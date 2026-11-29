namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRecallDataT
{
	public ERecallDataType Type { get; set; }

	public int Id { get; set; }

	public IRecallDataT()
	{
		Type = ERecallDataType.LevelPlay;
		Id = 0;
	}
}
