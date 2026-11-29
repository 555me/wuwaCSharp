namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITrackQuestBranchBoardConfigT
{
	public int Id { get; set; }

	public bool EnableAnimation { get; set; }

	public byte NullMask { get; set; }

	public ITrackQuestBranchBoardConfigT()
	{
		Id = 0;
		EnableAnimation = false;
		NullMask = 0;
	}
}
