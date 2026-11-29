using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Quest;

public class ITrackReturnDungeon_SetValue
{
	public int DungeonId;

	public bool? IsRegroup;

	public ITeleportTransitionType? TransitionOption;

	public string? TidTip;

	public string? EdTidTip;
}
