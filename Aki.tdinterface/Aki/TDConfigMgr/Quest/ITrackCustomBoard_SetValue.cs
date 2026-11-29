using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Quest;

public class ITrackCustomBoard_SetValue
{
	public IPhoneMessageBoardConfig? TrackPhoneMessageBoard;

	public ITrackQuestBranchBoardConfig? TrackQuestBranchBoard;

	public ISheriffAnomalyProgressBoardConfig? SheriffAnomalyProgressBoard;

	public ISheriffReasoningBoardConfig? SheriffReasoningBoard;

	public ISheriffMainBoardConfig? SheriffMainBoard;

	public ISheriffClueDetailBoardConfig? SheriffClueDetailBoard;

	public ITrackReturnDungeon? TrackReturnDungeon;

	public ITrackHandBookBoardConfig? TrackHandBookBoard;
}
