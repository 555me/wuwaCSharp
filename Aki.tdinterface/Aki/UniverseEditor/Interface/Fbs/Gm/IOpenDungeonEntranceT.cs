namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IOpenDungeonEntranceT
{
	public EGmCommand Type { get; set; }

	public int EntranceId { get; set; }

	public IOpenDungeonEntranceT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		EntranceId = 0;
	}
}
