using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITrackCustomBoardT
{
	public IPhoneMessageBoardConfigT TrackPhoneMessageBoard { get; set; }

	public ITrackQuestBranchBoardConfigT TrackQuestBranchBoard { get; set; }

	public ISheriffAnomalyProgressBoardConfigT SheriffAnomalyProgressBoard { get; set; }

	public ISheriffReasoningBoardConfigT SheriffReasoningBoard { get; set; }

	public ISheriffMainBoardConfigT SheriffMainBoard { get; set; }

	public ISheriffClueDetailBoardConfigT SheriffClueDetailBoard { get; set; }

	public ITrackReturnDungeonT TrackReturnDungeon { get; set; }

	public ITrackHandBookBoardConfigT TrackHandBookBoard { get; set; }

	public ITrackCustomBoardT()
	{
		TrackPhoneMessageBoard = null;
		TrackQuestBranchBoard = null;
		SheriffAnomalyProgressBoard = null;
		SheriffReasoningBoard = null;
		SheriffMainBoard = null;
		SheriffClueDetailBoard = null;
		TrackReturnDungeon = null;
		TrackHandBookBoard = null;
	}
}
