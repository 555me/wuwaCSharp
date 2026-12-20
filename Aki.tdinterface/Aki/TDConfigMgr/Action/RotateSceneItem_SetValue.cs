namespace Aki.TDConfigMgr.Action;

public class RotateSceneItem_SetValue
{
	public int EntityId;

	public bool? StopBeforeRotate;

	public IRotateLimitedByAxis RotateConfig;

	public bool? BypassClientResponse;
}
