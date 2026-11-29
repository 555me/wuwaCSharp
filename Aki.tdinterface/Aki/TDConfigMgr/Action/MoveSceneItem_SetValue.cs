namespace Aki.TDConfigMgr.Action;

public class MoveSceneItem_SetValue
{
	public int EntityId;

	public bool? StopBeforeMove;

	public IMoveSceneItemType MoveConfig;

	public bool? BypassClientResponse;
}
