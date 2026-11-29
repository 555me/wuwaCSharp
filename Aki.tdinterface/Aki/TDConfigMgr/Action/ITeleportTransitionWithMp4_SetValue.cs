namespace Aki.TDConfigMgr.Action;

public class ITeleportTransitionWithMp4_SetValue
{
	public ETeleportTransitionType Type;

	public string Mp4Path;

	public bool? IsFadeInScreenAfterTeleport;

	public bool? ReplayWhenReLogin;

	public IMp4BackgroundColor? BackgroundColor;

	public EAfterTeleportScreenColor? AfterTeleportScreenColor;
}
