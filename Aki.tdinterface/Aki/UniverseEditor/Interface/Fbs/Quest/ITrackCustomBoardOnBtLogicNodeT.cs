namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITrackCustomBoardOnBtLogicNodeT
{
	public IFastReturnMapPosT FastReturnMapPos { get; set; }

	public ISheriffAnomalyProgressBoardConfigT SheriffAnomalyProgressBoard { get; set; }

	public ISheriffMainBoardConfigT SheriffMainBoard { get; set; }

	public ISheriffClueDetailBoardConfigT SheriffClueDetailBoard { get; set; }

	public ITrackCustomBoardOnBtLogicNodeT()
	{
		FastReturnMapPos = null;
		SheriffAnomalyProgressBoard = null;
		SheriffMainBoard = null;
		SheriffClueDetailBoard = null;
	}
}
