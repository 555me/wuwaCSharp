namespace Aki.TDConfigMgr.Action;

public class TeleportDungeon_SetValue
{
	public int DungeonId;

	public bool IsRegroup;

	public int? LocationEntityId;

	public ITeleportTransitionType? TransitionOption;

	public bool? IsNeedSecondaryConfirmation;

	public bool? UseLocationEntityGravity;

	public bool? ContinueSave;

	public bool? IsBanMapSound;
}
